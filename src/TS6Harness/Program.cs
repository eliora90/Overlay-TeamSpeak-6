using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using TS6Core;

// Тестовый прогон ядра TS6Core на Linux: поднимаем двойник сервера TeamSpeak 6
// (как mock_ts6_server.py) и проверяем разбор auth, участников канала, события речи, перемещения.

public static class Program
{
    private static int _failures;

    public static async Task<int> Main()
    {
        Check("английский при первом запуске", Lang.Current, "en");
        var defaults = Lang.Find("en").Strings;
        foreach (var code in new[] { "en", "ru", "de", "fr", "pl", "zh-CN", "es", "it", "pt-BR", "tr" })
        {
            Lang.Apply(code);
            var strings = Lang.Find(code).Strings;
            Check($"язык {code}: полный набор строк", Lang.Current == code &&
                defaults.Keys.All(k => strings.TryGetValue(k, out var s) && !string.IsNullOrWhiteSpace(s) && Lang.T(k) == s), true);
        }
        Lang.Apply("unknown");
        Check("неизвестный язык", Lang.Current, "en");
        await CheckUpdates();

        const int port = 25899;
        using var mock = new MockTsServer(port);
        var started = mock.Start();
        if (!started) { Console.WriteLine("FAIL: mock не поднялся"); return 1; }

        var store = new MemoryKeyStore();
        await using var client = new Ts6Client(port, store, "io.github.ts6overlay.test");
        client.ConnectionFailed += (m) => Console.WriteLine($"[diag] Error: {m}");
        client.ConnectedChanged += () => Console.WriteLine($"[diag] Connected={client.State.Connected}");
        var stateChanged = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var updatesDone = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var disconnected = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var speakers = new List<string>();
        int ticks = 0;
        client.StateUpdated += () =>
        {
            ticks++;
            var state = client.State;
            if (!state.Connected && stateChanged.Task.IsCompleted)
                disconnected.TrySetResult(state.Visible.Count == 0 && !state.Authorized);
            if (state.OurChannelId == 0 || !state.All.TryGetValue(35, out var own)) return;
            stateChanged.TrySetResult(true);
            if (updatesDone.Task.IsCompleted) return;
            var ids = string.Join(",", state.Visible.Where(p => p.Talking).Select(p => p.Id).Order());
            if (speakers.LastOrDefault() != ids) speakers.Add(ids);
            if (own.Description == "Александр") updatesDone.TrySetResult(true);
        };
        client.Start();

        var got = await Task.WhenAny(stateChanged.Task, Task.Delay(8000)).ConfigureAwait(false);
        if (got != stateChanged.Task)
        {
            Console.WriteLine($"FAIL: не дождались auth (Connected={client.State.Connected} ticks={ticks} Err='{client.State.Error}')");
            return 1;
        }

        Check("сервер", client.State.ServerName, "Voice Server");
        Check("наш канал", client.State.OurChannelName, "Канал #1");

        var visible = client.State.Visible.Select(p => p.Id).ToHashSet();
        Check("в канале есть PlayerOne", visible.Contains(35), true, "id 35 виден");
        Check("в канале есть PlayerTwo", visible.Contains(20), true);
        Check("НЕ в канале PlayerThree(37)", visible.Contains(37), false);

        var me = client.State.All[35];
        Check("описание PlayerOne = Алексей", me.Description, "Алексей");
        Check("при запуске старые участники не мигают", me.JoinedAtUtc == default, true);
        Check("имя в подписи PlayerOne", me.DisplayName, "PlayerOne (Алексей)");
        Check("аватар распарсен", me.AvatarUrl, "https://ex/av.png");
        Check("myTS тег", me.MyTsTag, "playerone@myteamspeak.com");

        await updatesDone.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Check("два говорящих и поочерёдная остановка",
            speakers.Take(5).SequenceEqual(["", "20", "20,21", "21", ""]), true);
        Check("proto.ClientEvent сообщает о начале и конце речи",
            speakers.Skip(5).Take(2).SequenceEqual(["35", ""]), true);
        Check("речь с другого сервера не видна", speakers.Skip(5).Contains("20"), false);
        Check("flagTalking выключает подсветку второго участника",
            speakers.TakeLast(3).SequenceEqual(["37", "21,37", "37"]), true);
        Check("чужое подключение не меняет ник и канал",
            client.State.Visible.Any(p => p.Id == 20 && p.Nickname == "PlayerTwo"), true);
        Check("изменение описания сохраняет mute", me.InputMuted, true);
        Check("обновление описания без переподключения", me.Description, "Александр");
        // после clientMoved(id37 -> ch25) должно стать видимо
        Check("PlayerThree стал виден после clientMoved", client.State.Visible.Any(p => p.Id == 37), true);
        Check("новый участник появился без перезапуска", client.State.Visible.Any(p => p.Id == 42 && p.Nickname == "Newcomer"), true);
        var flashTime = client.State.All[42].JoinedAtUtc;
        Check("у вошедшего есть время голубого мигания",
            flashTime > DateTime.UtcNow.AddSeconds(-2), true);
        Check("капсула голубая при входе", JoinFlash.Intensity(TimeSpan.Zero) > 0.8, true);
        Check("капсула мигает обратно в голубой", JoinFlash.Intensity(TimeSpan.FromMilliseconds(700)) > 0.7, true);
        Check("после мигания капсула серая", JoinFlash.Intensity(TimeSpan.FromSeconds(2)) == 0, true);
        Check("анимация заканчивается", JoinFlash.IsActive(DateTime.UtcNow.AddSeconds(-2), DateTime.UtcNow), false);
        Check("старые участники не мигают", JoinFlash.IsActive(default, DateTime.UtcNow), false);
        var rkn = client.State.All[37];
        Check("PlayerThree говорит (flag/статус)", rkn.Talking, true);

        Check("сохранён apiKey", store.Saved ?? "", "11111111-2222-3333-4444-555555555555");
        await Task.WhenAny(disconnected.Task, Task.Delay(3500));
        Check("после разрыва подсветка сброшена до повтора подключения",
            disconnected.Task.IsCompletedSuccessfully && disconnected.Task.Result, true);

        // An authorized TS client can be open without joining any voice server.
        // Re-auth should later recover the channel list without another permission prompt.
        using var emptyThenJoined = new MockTsServer(25900, emptyFirst: true);
        if (!emptyThenJoined.Start()) { Console.WriteLine("FAIL: second mock не поднялся"); return 1; }
        var second = new Ts6Client(25900, new MemoryKeyStore(), "io.github.ts6overlay.testempty");
        var noServer = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var joined = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        second.StateUpdated += () => {
            if (second.State.Authorized && !second.State.HasServerConnection) noServer.TrySetResult(true);
            if (second.State.Authorized && second.State.HasServerConnection && second.State.OurChannelId == 25)
                joined.TrySetResult(true);
        };
        second.Start();
        await Task.WhenAny(noServer.Task, Task.Delay(5000));
        Check("авторизован, но нет сервера", noServer.Task.IsCompleted, true);
        await Task.WhenAny(joined.Task, Task.Delay(22000));
        Check("канал получен после входа на сервер", joined.Task.IsCompleted, true);
        await second.DisposeAsync();

        Console.WriteLine(_failures == 0 ? "=== ВСЕ ПРОВЕРКИ ПРОШЛИ ===" : $"=== ПРОВАЛОВ: {_failures} ===");
        return _failures == 0 ? 0 : 1;
    }

    private static async Task CheckUpdates()
    {
        using var handler = new MockReleases();
        using var http = new HttpClient(handler);
        var updates = new UpdateChecker(http);
        Check("проверка не запускается сама", updates.Status == UpdateStatus.Idle && handler.Count == 0, true);
        string Release(string tag) => $$"""{"tag_name":"{{tag}}","draft":false,"prerelease":false}""";
        async Task Test(string name, string json, UpdateStatus expected, HttpStatusCode code = HttpStatusCode.OK)
        {
            handler.Reply = _ => Task.FromResult(new HttpResponseMessage(code) { Content = new StringContent(json) });
            await updates.CheckAsync();
            Check(name, updates.Status == expected, true);
        }

        var current = UpdateChecker.Installed;
        var major = current.Major;
        await Test("старая версия GitHub", Release("v1.0.1"), UpdateStatus.Current);
        await Test("тот же номер без v", Release(current.ToString()), UpdateStatus.Current);
        await Test("тег vX.Y из первого релиза", Release("v1.0"), UpdateStatus.Current);
        await Test("численное сравнение версий", Release($"v{major}.{current.Minor + 10}.0"), UpdateStatus.Available);
        Check("номер новой версии", updates.Latest?.Minor == current.Minor + 10, true);
        await Test("черновик", Release("v99.0").Replace("\"draft\":false", "\"draft\":true"), UpdateStatus.Failed);
        await Test("предварительный релиз", Release("v99.0").Replace("\"prerelease\":false", "\"prerelease\":true"), UpdateStatus.Failed);
        await Test("неверный тег", Release("v99.0.0-beta.1"), UpdateStatus.Failed);
        await Test("неполный ответ", "{}", UpdateStatus.Failed);
        await Test("неверный JSON", "<html>", UpdateStatus.Failed);
        await Test("лимит GitHub", "", UpdateStatus.RateLimited, HttpStatusCode.TooManyRequests);
        await Test("GitHub недоступен", "", UpdateStatus.Failed, HttpStatusCode.BadGateway);
        handler.Reply = _ => throw new HttpRequestException();
        await updates.CheckAsync();
        Check("нет сети", updates.Status == UpdateStatus.Failed && updates.Latest == null, true);
        handler.Reply = _ => throw new TaskCanceledException();
        await updates.CheckAsync();
        Check("истекло время проверки", updates.Status == UpdateStatus.Failed, true);

        var pending = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        handler.Reply = _ => pending.Task;
        var states = new List<UpdateStatus>();
        updates.Changed += () => states.Add(updates.Status);
        int sent = handler.Count;
        var checking = updates.CheckAsync();
        await updates.CheckAsync();
        Check("повторное нажатие во время запроса", handler.Count == sent + 1, true);
        pending.SetResult(new HttpResponseMessage(HttpStatusCode.OK)
            { Content = new StringContent(Release($"v{major + 1}.0.0")) });
        await checking;
        Check("восстановление после ошибки", states.SequenceEqual([UpdateStatus.Checking, UpdateStatus.Available]), true);
    }

    private static void Check(string name, string got, string want) =>
        Report(name, string.Equals(got, want), $"ожидалось «{want}», получено «{got}»");
    private static void Check(string name, bool got, bool want) =>
        Report(name, got == want, $"получено {got}, ожидалось {want}");
    private static void Check(string name, bool got, bool want, string what) =>
        Report(name, got == want, $"{what}: {got}");

    private static void Report(string name, bool ok, string detail)
    {
        if (ok) Console.WriteLine($"  PASS  {name}");
        else { Console.WriteLine($"  FAIL  {name} — {detail}"); _failures++; }
    }
}

internal sealed class MockReleases : HttpMessageHandler
{
    public int Count { get; private set; }
    public Func<CancellationToken, Task<HttpResponseMessage>> Reply { get; set; } = null!;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        if (request.RequestUri?.AbsoluteUri != "https://api.github.com/repos/eliora90/Overlay-TeamSpeak-6/releases/latest" ||
            request.Method != HttpMethod.Get || request.Headers.UserAgent.Count == 0 ||
            request.Headers.Authorization != null || request.Content != null)
            throw new InvalidOperationException("Неверный запрос версии");
        Count++;
        return Reply(token);
    }
}

internal sealed class MemoryKeyStore : IKeyStore
{
    public string? Saved { get; private set; }
    public string? Load() => null;
    public void Save(string key) => Saved = key;
}

/// <summary>Минимальный WebSocket-сервер-двойник TeamSpeak 6 (типа mock_ts6_server.py).</summary>
internal sealed class MockTsServer : IDisposable
{
    private readonly int _port;
    private readonly bool _emptyFirst;
    private int _accepted;
    private readonly TcpListener _listener;
    private CancellationTokenSource _cts = new();

    public MockTsServer(int port, bool emptyFirst = false) { _port = port; _emptyFirst = emptyFirst; _listener = new TcpListener(IPAddress.Loopback, _port); }

    public bool Start()
    {
        try { _listener.Start(); Task.Run(RunAsync); return true; }
        catch { return false; }
    }

    private async Task RunAsync()
    {
        while (!_cts.IsCancellationRequested)
        {
            try
            {
                var tcp = await _listener.AcceptTcpClientAsync().ConfigureAwait(false);
                _ = HandleAsync(tcp, Interlocked.Increment(ref _accepted));
            }
            catch { break; }
        }
    }

    private async Task HandleAsync(TcpClient tcp, int index)
    {
        try
        {
            using (tcp)
            using (var stream = tcp.GetStream())
            {
                // HTTP-рукопожатие
                var header = await ReadUntil(stream, new byte[] { 13, 10, 13, 10 }, 8192).ConfigureAwait(false);
                var keyLine = Encoding.ASCII.GetString(header).Split('\n').First(l => l.StartsWith("Sec-WebSocket-Key:", StringComparison.OrdinalIgnoreCase));
                var key = keyLine[(keyLine.IndexOf(':') + 1)..].Trim();
                var accept = Convert.ToBase64String(System.Security.Cryptography.SHA1.HashData(
                    Encoding.ASCII.GetBytes(key + "258EAFA5-E914-47DA-95CA-C5AB0DC85B11")));
                var resp = "HTTP/1.1 101 Switching Protocols\r\nUpgrade: websocket\r\nConnection: Upgrade\r\n" +
                           $"Sec-WebSocket-Accept: {accept}\r\n\r\n";
                var respBytes = Encoding.ASCII.GetBytes(resp);
                await stream.WriteAsync(respBytes).ConfigureAwait(false);

                // ждём кадр auth от клиента
                await ReadMaskedTextFrame(stream).ConfigureAwait(false);

                await SendTextAsync(stream, _emptyFirst && index == 1
                    ? "{\"type\":\"auth\",\"status\":{\"code\":0},\"payload\":{\"connections\":[]}}"
                    : BuildAuth()).ConfigureAwait(false);
                await Task.Delay(400).ConfigureAwait(false);

                // Говорят двое, затем каждый замолкает отдельно.
                await SendTextAsync(stream, Talk(20, 1)).ConfigureAwait(false);
                await SendTextAsync(stream, Talk(21, 1)).ConfigureAwait(false);
                await SendTextAsync(stream, Talk(20, 0)).ConfigureAwait(false);
                await SendTextAsync(stream, Talk(21, 2)).ConfigureAwait(false);
                await SendTextAsync(stream, """{"type":"proto.ClientEvent","payload":{"connectionId":3,"talkStatusChanged":{"clientId":35,"status":1}}}""");
                await SendTextAsync(stream, """{"type":"proto.ClientEvent","payload":{"talkStatusChanged":{"connectionId":3,"clientId":35,"status":0}}}""");
                // Те же id на другом сервере не должны изменить текущий канал.
                await SendTextAsync(stream, """{"type":"talkStatusChanged","payload":{"connectionId":7,"clientId":20,"status":1}}""");
                await SendTextAsync(stream, """{"type":"clientPropertiesUpdated","payload":{"connectionId":7,"clientId":20,"properties":{"nickname":"Other"}}}""");
                await SendTextAsync(stream, """{"type":"clientMoved","payload":{"connectionId":7,"clientId":20,"newChannelId":"26"}}""");
                await SendTextAsync(stream, """{"type":"clientPropertiesUpdated","payload":{"connectionId":3,"clientId":35,"properties":{"inputMuted":true}}}""");

                // переместить PlayerThree (37) из канала 26 в канал 25 (наш)
                await SendTextAsync(stream, """{"type":"clientMoved","payload":{"connectionId":3,"clientId":37,"newChannelId":"25","oldChannelId":"26"}}""");
                await SendTextAsync(stream, "{\"payload\":{\"clientId\":42,\"connectionId\":3,\"oldChannelId\":\"0\",\"newChannelId\":\"25\",\"properties\":{\"nickname\":\"Newcomer\",\"description\":\"\",\"inputMuted\":false,\"outputMuted\":false}},\"type\":\"clientMoved\"}").ConfigureAwait(false);
                await SendTextAsync(stream, Talk(21, 1));
                await SendTextAsync(stream, """{"type":"clientPropertiesUpdated","payload":{"connectionId":3,"clientId":21,"properties":{"flagTalking":false}}}""");
                await SendTextAsync(stream, """{"type":"clientPropertiesUpdated","payload":{"connectionId":3,"clientId":35,"properties":{"description":"Александр"}}}""");
                await Task.Delay(1500).ConfigureAwait(false);
            }
        }
        catch { }
    }

    private static async Task<byte[]> ReadUntil(NetworkStream s, byte[] term, int max)
    {
        var buf = new List<byte>();
        while (buf.Count < max)
        {
            var b = new byte[1];
            var n = await s.ReadAsync(b).ConfigureAwait(false);
            if (n == 0) break;
            buf.Add(b[0]);
            if (buf.Count >= term.Length)
            {
                bool done = true;
                for (int k = 0; k < term.Length; k++)
                    if (buf[buf.Count - term.Length + k] != term[k]) { done = false; break; }
                if (done) break;
            }
        }
        return buf.ToArray();
    }

    private static async Task<(byte Opcode, byte[] Data)> ReadMaskedTextFrame(NetworkStream s)
    {
        var h = await ReadExact(s, 2).ConfigureAwait(false);
        int opcode = h[0] & 0x0F;
        bool masked = (h[1] & 0x80) != 0;
        long len = h[1] & 0x7F;
        if (len == 126) len = BitConverter.ToUInt16((await ReadExact(s, 2).ConfigureAwait(false)).Reverse().ToArray());
        else if (len == 127) len = (long)BitConverter.ToUInt64((await ReadExact(s, 8).ConfigureAwait(false)).Reverse().ToArray());
        byte[] mask = masked ? await ReadExact(s, 4).ConfigureAwait(false) : new byte[0];
        var data = await ReadExact(s, (int)len).ConfigureAwait(false);
        if (masked) for (int i = 0; i < data.Length; i++) data[i] ^= mask[i % 4];
        return ((byte)opcode, data);
    }

    private static async Task<byte[]> ReadExact(NetworkStream s, int count)
    {
        var buf = new byte[count];
        int off = 0;
        while (off < count)
        {
            int n = await s.ReadAsync(buf, off, count - off).ConfigureAwait(false);
            if (n == 0) break;
            off += n;
        }
        return buf[..off];
    }

    private static async Task SendTextAsync(NetworkStream s, string json)
    {
        var data = Encoding.UTF8.GetBytes(json);
        var header = new List<byte> { 0x81 };
        if (data.Length < 126) header.Add((byte)data.Length);
        else if (data.Length < 65536) { header.Add((byte)126); header.AddRange(BitConverter.GetBytes((ushort)data.Length).Reverse()); }
        else { header.Add((byte)127); header.AddRange(BitConverter.GetBytes((ulong)data.Length).Reverse()); }
        var payload = header.Concat(data).ToArray();
        await s.WriteAsync(payload).ConfigureAwait(false);
    }

    private static string Talk(long id, int status) =>
        $"{{\"payload\":{{\"clientId\":{id},\"connectionId\":3,\"isWhisper\":false,\"status\":{status}}},\"type\":\"talkStatusChanged\"}}";

    // Сборка auth-ответа как строго валидного JSON через JsonSerializer (не руками).
    private static string BuildAuth()
    {
        var root = new { id = "24", parentId = "0", properties = new { name = "VOICE CHANNELS:", uniqueIdentifier = "x1" } };
        var ch25 = new { id = "25", parentId = "24", properties = new { name = "Канал #1" } };
        var ch26 = new { id = "26", parentId = "24", properties = new { name = "Канал #2" } };

        var clients = new object[] {
            new { id = 35L, channelId = "25", properties = new { nickname = "PlayerOne", description = "Алексей", country = "RU", inputMuted = false, outputMuted = false, flagTalking = false, myteamspeakAvatar = "2,https://ex/av.png", myteamspeakId = "sampleMyTsId", uniqueIdentifier = "sampleUid==", userTag = "{\"tag\":\"playerone@myteamspeak.com\"}" } },
            new { id = 20L, channelId = "25", properties = new { nickname = "PlayerTwo", description = "", country = "RU", inputMuted = false, outputMuted = false, flagTalking = false, userTag = "{\"tag\":\"playertwo@myteamspeak.com\"}" } },
            new { id = 21L, channelId = "25", properties = new { nickname = "SquadMate", description = "", country = "RU", inputMuted = false, outputMuted = false, flagTalking = false } },
            new { id = 37L, channelId = "26", properties = new { nickname = "PlayerThree", description = "", country = "RU", inputMuted = false, outputMuted = false, flagTalking = true } }
        };

        var conn = new {
            id = 3,
            channelInfos = new {
                rootChannels = new[] { root },
                subChannels = new Dictionary<string, object> { ["24"] = new[] { ch25, ch26 } }
            },
            clientId = 35L,
            clientInfos = clients,
            properties = new { name = "Voice Server" }
        };

        var auth = new {
            payload = new {
                apiKey = "11111111-2222-3333-4444-555555555555",
                connections = new object[] { conn, new { id = 7, clientId = 20 } }
            },
            status = new { code = 0 },
            type = "auth"
        };
        return System.Text.Json.JsonSerializer.Serialize(auth);
    }

    public void Dispose() { _cts.Cancel(); try { _listener.Stop(); } catch { } }
}
