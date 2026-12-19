using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using TS6Core;

namespace TS6Overlay;

/// <summary>Окно-оверлей поверх игры: прозрачное, всегда поверх, рисуется через UpdateLayeredWindow.</summary>
public sealed class OverlayForm : Form
{
    private AppConfig _cfg;
    private AppConfig? _preview;
    private AppConfig View => _preview ?? _cfg;
    private int? _rightEdge;
    private Ts6Client _client;
    private readonly AvatarCache _avatars;
    private readonly System.Windows.Forms.Timer _tick;
    private int _dirty = 1;
    private int _queued;
    private bool _userHidden;
    private bool _animatingJoin;
    private NativeMethods.Layer? _layer;
    private readonly Dictionary<Caption, Bitmap> _captions = new();
    private readonly List<ParticipantRow> _rows = new();
    private int _rowHeight;
    private CapsuleLayout LayoutMetrics => new(_rowHeight - 6);

    public OverlayForm(AppConfig cfg, Ts6Client client, AvatarCache avatars)
    {
        _cfg = cfg;
        _client = client;
        _avatars = avatars;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        DpiChanged += (_, _) => Redraw();

        client.StateUpdated += OnState;

        _tick = new System.Windows.Forms.Timer { Interval = 40 };
        _tick.Tick += (_, _) => Tick();
        _tick.Start();
    }

    private void OnState()
    {
        Redraw();
        // Даже при ожидающем обновлении аватара не откладываем событие речи до таймера.
        if (!IsHandleCreated || IsDisposed || Interlocked.Exchange(ref _queued, 1) != 0) return;
        try
        {
            BeginInvoke((Action)(() =>
            {
                Interlocked.Exchange(ref _queued, 0);
                RenderAndResize();
            }));
        }
        catch (InvalidOperationException) when (!IsHandleCreated || IsDisposed)
        {
            Interlocked.Exchange(ref _queued, 0);
        }
    }

    private void Tick()
    {
        if (_userHidden) return;
        // Display status when TS is unavailable or waiting for authorization.
        if (!Visible) { Show(); ApplyClickPass(); }
        RenderAndResize();
    }

    private void RenderAndResize()
    {
        if (_userHidden || !IsHandleCreated || IsDisposed || !Visible) return;
        bool dirty = Interlocked.Exchange(ref _dirty, 0) != 0;
        if (!dirty && !_animatingJoin) return;
        if (dirty) LayoutRows();
        if (_layer is null || _layer.Image.Size != Size || _layer.Image.VerticalResolution != DeviceDpi)
        {
            _layer?.Dispose();
            _layer = new NativeMethods.Layer(Size, DeviceDpi);
        }
        using (var g = Graphics.FromImage(_layer.Image)) DrawOverlay(g);
        _layer.Present(Handle, Location);
    }

    private string StatusText()
    {
        var language = Lang.Find(View.Language);
        return _client.State.ConnectionMessage(language, _cfg.Port) ?? language.T("overlay.silent");
    }

    private void LayoutRows()
    {
        var visible = _client.State.Visible;
        if (!View.ShowAll) visible.RemoveAll(p => !p.Talking);
        var bounds = Screen.FromPoint(new Point(_cfg.WindowX, _cfg.WindowY)).WorkingArea;
        int maxWidth = Math.Max(180, bounds.Width - 16);
        int width = Math.Clamp(View.WindowWidth, 180, maxWidth);
        _rowHeight = CapsuleLayout.RowHeight(DeviceDpi, View.FontSize);
        var side = View.AvatarEnum;
        _rows.Clear();
        var used = new HashSet<Caption>();

        Bitmap Cached(Caption caption)
        {
            used.Add(caption);
            if (!_captions.TryGetValue(caption, out var label))
                _captions[caption] = label = caption.Render();
            return label;
        }

        void AddRow(Participant? participant)
        {
            bool talking = participant?.Talking == true;
            bool mic = participant?.InputMuted == true, sound = participant?.OutputMuted == true;
            var avatar = side != AvatarSide.None && participant?.AvatarUrl.Length > 0
                ? _avatars.Get(participant.AvatarUrl) : null;
            var (leftPad, extra) = LayoutMetrics.Measure(avatar, side, mic, sound);
            var caption = new Caption(participant == null ? StatusText() : DisplayText(participant),
                participant == null ? 10 : Math.Max(10, View.FontSize), DeviceDpi, false,
                Math.Max(1, maxWidth - extra - 8), View.Style.Ink(false));
            // Обе подписи готовы до первого переключения. Аватар, значки и рамка стоят на месте.
            var regular = Cached(caption);
            var bold = participant == null ? regular : Cached(caption with { Talking = true, Ink = View.Style.Ink(true) });
            var label = talking ? bold : regular;
            int slot = Math.Max(regular.Width, bold.Width);
            int pillWidth = slot + extra;
            _rows.Add(new ParticipantRow(label, pillWidth, leftPad, avatar, side, mic, sound,
                talking, participant?.JoinedAtUtc ?? default, slot));
            width = Math.Max(width, pillWidth + 8);
        }

        // В режиме перемещения нужна область, за которую можно перетащить окно даже в тишине.
        if (visible.Count == 0 && (View.ShowStatusMessages || IsMoveMode)) AddRow(null);
        foreach (var p in visible) AddRow(p);

        // Перерисовываем только изменившиеся надписи. Не храним имена ушедших игроков.
        foreach (var key in _captions.Keys.Where(k => !used.Contains(k)).ToArray())
        {
            _captions[key].Dispose();
            _captions.Remove(key);
        }

        var size = new Size(width, _rows.Count * _rowHeight + 8);
        int x = View.Alignment == "right" && _rightEdge.HasValue ? _rightEdge.Value - width : _cfg.WindowX;
        var origin = FitPosition(bounds, size, new Point(x, _cfg.WindowY));
        Bounds = new Rectangle(origin, size);
        if (!_rightEdge.HasValue || (_preview == null && View.Alignment == "left")) _rightEdge = Right;
    }

    private string DisplayText(Participant p) =>
        View.NameModeEnum == NameMode.Both && !string.IsNullOrWhiteSpace(p.Description)
            ? p.DisplayName : p.Nickname;

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == NativeMethods.WM_HOTKEY)
        {
            ToggleVisible();
            return;
        }
        // Клик по окну не должен активировать оверлей: иначе игра теряет фокус
        // и Windows показывает системный курсор поверх прицела.
        if (m.Msg == NativeMethods.WM_MOUSEACTIVATE)
        {
            m.Result = NativeMethods.MA_NOACTIVATE;
            return;
        }
        base.WndProc(ref m);
    }

    public void ToggleVisible()
    {
        _userHidden = !_userHidden;
        if (_userHidden) Hide();
        else { Show(); ApplyClickPass(); Redraw(); RenderAndResize(); }
    }

    public void ReapplyFlags()
    {
        ApplyClickPass();
    }

    public void Redraw() { Interlocked.Exchange(ref _dirty, 1); }

    public void PreviewSettings(AppConfig? draft)
    {
        _preview = draft;
        Redraw();
        RenderAndResize();
    }

    public void CommitSettings(AppConfig saved)
    {
        _cfg = saved;
        PreviewSettings(null);
    }

    // Перемещение окна: в режиме move окно кликабельно и поверх всех окон (можно схватить).
    private Point? _dragOffset;
    private bool _settingsOpen;
    private bool _restoreHidden;
    public event Action? DragFinished;

    public bool IsMoveMode => _settingsOpen || !_cfg.Locked;

    public void SetSettingsOpen(bool open)
    {
        if (_settingsOpen == open) return;
        _settingsOpen = open;
        if (open)
        {
            _restoreHidden = _userHidden;
            if (_userHidden) ToggleVisible();
        }
        else
        {
            FinishDrag();
            if (_restoreHidden && !_userHidden) ToggleVisible();
            _restoreHidden = false;
        }
        if (_userHidden || !IsHandleCreated) return;
        ApplyClickPass();
        Redraw();
        RenderAndResize();
    }

    /// <summary>Показ окна не активирует его: игра остаётся в фокусе.</summary>
    protected override bool ShowWithoutActivation => true;

    /// <summary>Стили задаём при создании хендла: при смене размера или DPI Windows
    /// пересоздаёт окно, и стили, выставленные через SetWindowLong, теряются.
    /// Из-за этого «клики насквозь» могли тихо отключиться прямо посреди игры.</summary>
    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= NativeMethods.WS_EX_NOACTIVATE | NativeMethods.WS_EX_TOOLWINDOW | NativeMethods.WS_EX_LAYERED;
            bool interactive = _cfg is not null && (IsMoveMode || !_cfg.ClickThrough);
            if (!interactive) cp.ExStyle |= NativeMethods.WS_EX_TRANSPARENT;
            return cp;
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!IsMoveMode || e.Button != MouseButtons.Left) return;
        _dragOffset = e.Location;
        Capture = true;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (_dragOffset is Point offset && IsMoveMode && Capture)
        {
            var p = PointToScreen(e.Location);
            Location = FitPosition(Screen.FromPoint(p).WorkingArea, Size,
                new Point(p.X - offset.X, p.Y - offset.Y));
            _rightEdge = Right;
            _cfg.WindowX = Location.X;
            _cfg.WindowY = Location.Y;
        }
        base.OnMouseMove(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) FinishDrag();
        base.OnMouseUp(e);
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        if (!Capture) FinishDrag();
        base.OnMouseCaptureChanged(e);
    }

    private void FinishDrag()
    {
        if (_dragOffset == null) return;
        _dragOffset = null;
        Capture = false;
        DragFinished?.Invoke();
    }

    /// <summary>Переключение режима перемещения (из трея). unlocked=true — можно двигать.</summary>
    public void SetMoveMode(bool unlocked)
    {
        _cfg.Locked = !unlocked;
        ConfigStore.Save(_cfg);
        ApplyClickPass();
        Redraw();
    }

    /// <summary>Меняем только пропуск кликов. Прозрачность краёв нужна в обоих режимах.</summary>
    public void ApplyClickPass()
    {
        if (!IsMoveMode) FinishDrag();
        Cursor = IsMoveMode ? Cursors.SizeAll : Cursors.Default;
        bool interactive = IsMoveMode || !_cfg.ClickThrough;
        if (interactive)
        {
            NativeMethods.SetPlainWindow(Handle);
        }
        else
        {
            // клики насквозь в игре
            NativeMethods.SetClickThrough(Handle);
        }
    }

    /// <summary>Замена клиента после смены порта.</summary>
    public void Reattach(Ts6Client next)
    {
        _client.StateUpdated -= OnState;
        _client = next;
        next.StateUpdated += OnState;
        OnState();
    }

    private void DrawOverlay(Graphics g)
    {
        _animatingJoin = false;
        g.Clear(Color.Transparent);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int y = 7;
        var now = DateTime.UtcNow;
        foreach (var row in _rows)
        {
            int x = View.Alignment == "right" ? Width - 4 - row.Width : 4;
            // Windows ignores zero-alpha pixels in layered windows. Give just the
            // capsule a hit surface while moving, including spaces between letters.
            if (IsMoveMode && View.Style.Transparency >= 100)
            {
                using var hit = new SolidBrush(Color.FromArgb(1, 0, 0, 0));
                int h = LayoutMetrics.PillHeight;
                g.FillRoundRect(hit, x, y, row.Width, h, h);
            }
            bool flashing = !row.Talking && JoinFlash.IsActive(row.Joined, now);
            _animatingJoin |= flashing;
            double blue = flashing ? JoinFlash.Intensity(now - row.Joined) : 0;
            LayoutMetrics.Draw(g, View.Style, row, x, y, blue);
            y += _rowHeight;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _client.StateUpdated -= OnState;
            _tick.Dispose();
            foreach (var label in _captions.Values) label.Dispose();
            _captions.Clear();
            _layer?.Dispose();
        }
        base.Dispose(disposing);
    }

    protected override void OnShown(EventArgs e)
    {
        ApplyClickPass();
        RenderAndResize();
        base.OnShown(e);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        ApplyClickPass();
        var saved = new Point(_cfg.WindowX, _cfg.WindowY);
        Location = FitPosition(Screen.FromPoint(saved).WorkingArea, Size, saved);
        Redraw();
    }

    internal static Point FitPosition(Rectangle work, Size size, Point desired) => new(
        Math.Clamp(desired.X, work.Left, Math.Max(work.Left, work.Right - size.Width)),
        Math.Clamp(desired.Y, work.Top, Math.Max(work.Top, work.Bottom - size.Height)));
}

internal static class GdiRoundRect
{
    public static void FillRoundRect(this Graphics g, Brush b, float x, float y, float w, float h, float r)
    {
        if (w <= 2 || h <= 2) { g.FillRectangle(b, x, y, w, h); return; }
        using var path = RoundRectPath(x, y, w, h, r);
        g.FillPath(b, path);
    }

    public static void DrawRoundRect(this Graphics g, Pen p, float x, float y, float w, float h, float r)
    {
        using var path = RoundRectPath(x, y, w, h, r);
        g.DrawPath(p, path);
    }

    internal static GraphicsPath RoundRectPath(float x, float y, float w, float h, float r)
    {
        var p = new GraphicsPath();
        float d = Math.Min(r, Math.Min(w, h));
        float right = x + w, bottom = y + h;
        p.AddArc(x, y, d, d, 180, 90);
        p.AddArc(right - d, y, d, d, 270, 90);
        p.AddArc(right - d, bottom - d, d, d, 0, 90);
        p.AddArc(x, bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}
