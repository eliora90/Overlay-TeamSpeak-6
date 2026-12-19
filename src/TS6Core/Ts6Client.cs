using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace TS6Core;

public interface IKeyStore
{
    string? Load();
    void Save(string key);
}

/// <summary>
/// Клиент Remote Apps TeamSpeak 6: держит WebSocket, шлёт auth, разбирает события
/// (состав каналов/клиентов, talkStatusChanged, clientMoved, clientPropertiesUpdated)
/// и актуализирует TeamState.
/// </summary>
public sealed class Ts6Client : IAsyncDisposable
{
    public event Action? ConnectedChanged;   // вызвать в свободном от UI потоке
    public event Action? StateUpdated;
    public event Action<string>? Error;
    public event Action<string>? ConnectionFailed;

    public int Port => _port;

    public TeamState State { get; } = new();

    private const string Host = "127.0.0.1";
    private readonly int _port;
    private readonly string _identifier;
    private readonly IKeyStore _keyStore;
    private readonly byte[] _buffer = new byte[1_048_576];
    private ClientWebSocket? _ws;
    private CancellationTokenSource? _cts;
    private string _apiKey = "";
    private long _connectionId;
    private bool _multipleConnections;

    public Ts6Client(int port, IKeyStore keyStore, string identifier = "io.github.ts6overlay.client")
    {
        _port = port;
        _identifier = identifier;
        _keyStore = keyStore;
        _apiKey = keyStore.Load() ?? "";
    }

    public void Start()
    {
        _cts = new CancellationTokenSource();
        _ = RunLoopAsync(_cts.Token);
    }

    public async ValueTask DisposeAsync()
    {
        if (_cts is not null)
        {
            _cts.Cancel();
            try { if (_ws is not null) await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None).ConfigureAwait(false); } catch { }
            _cts.Dispose();
        }
    }

    private async Task RunLoopAsync(CancellationToken ct)
    {
        SetConnected(false);
        while (!ct.IsCancellationRequested)
        {
            try
            {
                using var ws = new ClientWebSocket();
                _ws = ws;
                using var linked = CancellationTokenSource.CreateLinkedTokenSource(ct);
                await ws.ConnectAsync(new Uri($"ws://{Host}:{_port}"), linked.Token).ConfigureAwait(false);
                SetConnected(true);
                await SendAuthAsync(ws, linked.Token).ConfigureAwait(false);
                await ReadLoopAsync(ws, linked.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                State.Error = FriendlyError(ex);
                Error?.Invoke(State.Error);
                ConnectionFailed?.Invoke(State.Error);
            }
            finally
            {
                // Убираем говорящих сразу, до паузы перед переподключением.
                if (State.Connected) SetConnected(false);
            }
            try { await Task.Delay(5000, ct).ConfigureAwait(false); }
            catch (OperationCanceledException) { break; }
        }
    }

    private string FriendlyError(Exception ex)
    {
        var inner = ex.GetBaseException();
        if (inner is WebSocketException we)
        {
            if (we.WebSocketErrorCode == WebSocketError.ConnectionClosedPrematurely)
                return $"TeamSpeak закрыл соединение. Клиент запущен и подключён к серверу?";
            if (we.Message.Contains("10061", StringComparison.Ordinal) || inner.Message.Contains("connection refused", StringComparison.OrdinalIgnoreCase))
                return $"Не удалось подключиться к 127.0.0.1:{_port}. Проверьте: в TeamSpeak включён доступ (Настройки → Удаленные приложения) и порт совпадает.";
        }
        if (inner.Message.Contains("connection refused", StringComparison.OrdinalIgnoreCase))
            return $"Не удалось подключиться к 127.0.0.1:{_port}.";
        return inner.Message;
    }

    private void SetConnected(bool on)
    {
        State.Connected = on;
        if (on) State.Error = "";
        if (!on)
        {
            State.Authorized = false;
            ResetServer();
        }
        ConnectedChanged?.Invoke();
        StateUpdated?.Invoke();
    }

    private void ResetServer()
    {
        _connectionId = 0;
        _multipleConnections = false;
        State.HasServerConnection = false;
        State.All.Clear();
        State.ChannelName.Clear();
        State.ChannelParent.Clear();
        State.ServerName = "";
        State.OurChannelName = "";
        State.OurClientId = 0;
        State.OurChannelId = 0;
    }

    private async Task SendAuthAsync(ClientWebSocket ws, CancellationToken ct)
    {
        var auth = new {
            type = "auth",
            payload = new {
                identifier = _identifier,
                version = UpdateChecker.Installed.ToString(),
                name = "TS6 Overlay",
                description = "Оверлей для TeamSpeak 6",
                content = new { apiKey = _apiKey }
            }
        };
        var json = JsonSerializer.Serialize(auth);
        var bytes = Encoding.UTF8.GetBytes(json);
        await ws.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, ct).ConfigureAwait(false);
    }

    private async Task ReadLoopAsync(ClientWebSocket ws, CancellationToken ct)
    {
        var pending = new StringBuilder();
        while (!ct.IsCancellationRequested)
        {
            pending.Clear();
            while (true)
            {
                using var idle = CancellationTokenSource.CreateLinkedTokenSource(ct);
                // The initial auth snapshot may have no server connections. Re-auth on
                // the same saved grant after a delay so joining a server updates the view.
                if (State.Authorized && !State.HasServerConnection)
                    idle.CancelAfter(TimeSpan.FromSeconds(10));
                WebSocketReceiveResult res;
                try { res = await ws.ReceiveAsync(new ArraySegment<byte>(_buffer), idle.Token).ConfigureAwait(false); }
                catch (OperationCanceledException) when (!ct.IsCancellationRequested && State.Authorized && !State.HasServerConnection)
                { return; }
                if (res.MessageType == WebSocketMessageType.Close)
                {
                    throw new WebSocketException(WebSocketError.ConnectionClosedPrematurely);
                }
                pending.Append(Encoding.UTF8.GetString(_buffer, 0, res.Count));
                if (res.EndOfMessage) break;
            }
            HandleMessage(pending.ToString());
        }
    }

    private void HandleMessage(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object) return;
        string type = Get(root, "type");
        if (type == "auth") { HandleAuth(root); return; }
        if (!State.HasServerConnection || !root.TryGetProperty("payload", out var p) ||
            p.ValueKind != JsonValueKind.Object) return;

        // clientId уникален только в пределах одного подключения.
        long connection = LongOf(p, "connectionId");
        if (type == "proto.ClientEvent")
        {
            if (!p.TryGetProperty("talkStatusChanged", out var talk) ||
                talk.ValueKind != JsonValueKind.Object) return;
            if (connection == 0) connection = LongOf(talk, "connectionId");
            p = talk;
            type = "talkStatusChanged";
        }
        if (connection == 0 || _connectionId == 0)
        {
            if (_multipleConnections) return; // неоднозначное событие
        }
        else if (connection != _connectionId) return;

        switch (type)
        {
            case "talkStatusChanged":
                if (!p.TryGetProperty("status", out var s) || s.ValueKind != JsonValueKind.Number ||
                    !s.TryGetInt32(out int status) || status is < 0 or > 2 ||
                    !State.All.TryGetValue(LongOf(p, "clientId"), out var part)) return;
                bool talking = status == 1;
                if (part.Talking == talking) return; // дубликат из второго формата
                part.Talking = talking;
                StateUpdated?.Invoke();
                break;
            case "clientMoved": HandleMoved(p); break;
            case "clientPropertiesUpdated": HandlePropsUpdated(p); break;
            case "connectStatusChanged" when p.TryGetProperty("status", out var value) &&
                value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var code) && code == 0:
                ResetServer();
                StateUpdated?.Invoke();
                break;
        }
    }

    private void HandleAuth(JsonElement root)
    {
        try
        {
            ResetServer();
            State.Authorized = false;
            if (root.TryGetProperty("status", out var status) &&
                status.TryGetProperty("code", out var code) && code.GetInt32() != 0)
            {
                State.Error = "Remote Apps authorization rejected";
                StateUpdated?.Invoke();
                return;
            }
            if (!root.TryGetProperty("payload", out var payload) || payload.ValueKind != JsonValueKind.Object)
            {
                StateUpdated?.Invoke();
                return;
            }
            if (payload.TryGetProperty("apiKey", out var keyEl) && keyEl.GetString() is string key && key.Length > 0 && key != _apiKey)
            {
                _apiKey = key;
                _keyStore.Save(key);
            }
            State.Authorized = true;
            State.HasServerConnection = payload.TryGetProperty("connections", out var conns)
                && conns.ValueKind == JsonValueKind.Array && conns.GetArrayLength() > 0;
            if (!State.HasServerConnection) { StateUpdated?.Invoke(); return; }

            // Сохраняем выбор первого сервера, но не смешиваем события разных серверов.
            JsonElement conn = conns[0];
            _connectionId = LongOf(conn, "id");
            if (_connectionId == 0) _connectionId = LongOf(conn, "connectionId");
            _multipleConnections = conns.GetArrayLength() > 1;
            long ourId = LongOf(conn, "clientId");

            // Карта каналов
            if (conn.TryGetProperty("channelInfos", out var chInfos))
            {
                if (chInfos.TryGetProperty("rootChannels", out var roots))
                    foreach (var r in roots.EnumerateArray()) AddChannel(r, 0);
                if (chInfos.TryGetProperty("subChannels", out var subs))
                    foreach (var kv in subs.EnumerateObject())
                        foreach (var s in kv.Value.EnumerateArray())
                            AddChannel(s, long.TryParse(kv.Name, out var pp) ? pp : 0);
            }

            if (conn.TryGetProperty("clientInfos", out var infos))
            {
                foreach (var info in infos.EnumerateArray())
                {
                    var part = ParseClient(info);
                    if (part is not null) State.All[part.Id] = part;
                }
            }

            State.OurClientId = ourId;
            // Наш канал — канал клиента ourId
            if (State.All.TryGetValue(ourId, out var me))
            {
                State.OurChannelId = me.ChannelId;
                State.OurChannelName = NameOf(me.ChannelId);
            }
            if (conn.TryGetProperty("properties", out var sp) && sp.TryGetProperty("name", out var sn))
                State.ServerName = sn.GetString() ?? "";

            StateUpdated?.Invoke();
        }
        catch { }
    }

    private void AddChannel(JsonElement ch, long parentId)
    {
        try
        {
            long id = LongOf(ch, "id");
            string name = "";
            if (ch.TryGetProperty("properties", out var pr) && pr.TryGetProperty("name", out var n))
                name = n.GetString() ?? "";
            if (id <= 0) return;
            State.ChannelName[id] = name;
            State.ChannelParent[id] = parentId;
        }
        catch { }
    }

    private string NameOf(long channelId) =>
        State.ChannelName.TryGetValue(channelId, out var n) ? n : $"(канал {channelId})";

    private Participant? ParseClient(JsonElement info)
    {
        try
        {
            long id = info.TryGetProperty("id", out var i) ? VarLong(i) : 0;
            long channelId = LongOf(info, "channelId");
            var p = new Participant { Id = id, ChannelId = channelId };
            if (info.TryGetProperty("properties", out var pr))
            {
                ApplyProperties(p, pr);
                p.Country = Get(pr, "country");
                if (pr.TryGetProperty("userTag", out var ut))
                    p.MyTsTag = ParseTag(ut);
            }
            return p;
        }
        catch { return null; }
    }

    private static string ParseAvatar(string raw)
    {
        // формат "2,https://..."
        var idx = raw.IndexOf(',');
        if (idx >= 0 && raw.Length > idx + 1) return raw[(idx + 1)..];
        return raw;
    }

    private static string ParseTag(JsonElement userTagEl)
    {
        try
        {
            if (userTagEl.ValueKind == JsonValueKind.String && userTagEl.GetString() is string s)
            {
                using var doc = JsonDocument.Parse(s);
                if (doc.RootElement.TryGetProperty("tag", out var tag))
                    return tag.GetString() ?? "";
            }
        }
        catch { }
        return "";
    }

    private void HandleMoved(JsonElement p)
    {
        try
        {
            long id = LongOf(p, "clientId");
            if (!p.TryGetProperty("newChannelId", out _)) return;
            long newCh = LongOf(p, "newChannelId");
            if (id <= 0) return;
            if (newCh <= 0)
            {
                if (id == State.OurClientId) ResetServer();
                else State.All.TryRemove(id, out _);
                StateUpdated?.Invoke();
                return;
            }
            if (!State.All.TryGetValue(id, out var part))
            {
                part = new Participant { Id = id };
                State.All[id] = part;
            }
            bool enteredOurChannel = id != State.OurClientId &&
                newCh == State.OurChannelId && part.ChannelId != newCh;
            part.ChannelId = newCh;
            if (enteredOurChannel) part.JoinedAtUtc = DateTime.UtcNow;
            if (p.TryGetProperty("properties", out var properties) && properties.ValueKind == JsonValueKind.Object)
                ApplyProperties(part, properties);
            if (id == State.OurClientId)
            {
                State.OurChannelId = newCh;
                State.OurChannelName = NameOf(newCh);
            }
            StateUpdated?.Invoke();
        }
        catch { }
    }

    private void HandlePropsUpdated(JsonElement p)
    {
        if (!State.All.TryGetValue(LongOf(p, "clientId"), out var part) ||
            !p.TryGetProperty("properties", out var pr) || pr.ValueKind != JsonValueKind.Object) return;
        ApplyProperties(part, pr);
        StateUpdated?.Invoke();
    }

    // Частичное обновление меняет только переданные поля.
    private static void ApplyProperties(Participant part, JsonElement pr)
    {
        var nick = Get(pr, "nickname");
        if (nick.Length > 0) part.Nickname = nick;
        if (pr.TryGetProperty("description", out var desc) && desc.ValueKind == JsonValueKind.String)
            part.Description = desc.GetString() ?? "";
        if (pr.TryGetProperty("myteamspeakAvatar", out var avatar) && avatar.ValueKind == JsonValueKind.String)
            part.AvatarUrl = ParseAvatar(avatar.GetString() ?? "");
        part.InputMuted = GetBool(pr, "inputMuted", part.InputMuted);
        part.OutputMuted = GetBool(pr, "outputMuted", part.OutputMuted);
        part.Away = GetBool(pr, "away", part.Away);
        part.Talking = GetBool(pr, "flagTalking", part.Talking);
    }

    private static string Get(JsonElement obj, string name) =>
        obj.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    // Поле может прийти числом (id клиента) или строкой ("25" — id канала).
    private static long LongOf(JsonElement obj, string name) =>
        obj.TryGetProperty(name, out var v) ? VarLong(v) : 0;

    private static long VarLong(JsonElement v) => v.ValueKind switch
    {
        JsonValueKind.Number => v.TryGetInt64(out var n) ? n : 0,
        JsonValueKind.String => long.TryParse(v.GetString(), out var s) ? s : 0,
        _ => 0
    };

    private static bool GetBool(JsonElement obj, string name, bool fallback) =>
        obj.TryGetProperty(name, out var v) && v.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? v.GetBoolean() : fallback;
}
