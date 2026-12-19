using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using TS6Core;

namespace TS6Overlay;

/// <summary>Borderless, draggable settings dialog.</summary>
public sealed class SettingsForm : Form
{
    private AppConfig cfg;
    private readonly Func<AppConfig, bool> apply;
    private bool loading = true;
    public event Action<AppConfig?>? PreviewChanged;
    private Lang.Language SelectedLanguage => language.SelectedItem as Lang.Language ?? Lang.Find(cfg.Language);
    private readonly FlowLayoutPanel body = new();
    private readonly Panel header = new(), footer = new();
    private readonly List<Panel> cards = new();
    private readonly HashSet<Panel> applicationCards = new();
    private readonly PageButton overlayTab = new(), applicationTab = new();
    private readonly Label connectionStatus = new() { AutoSize = true, Left = 46, UseMnemonic = false };
    private readonly System.Windows.Forms.Timer connectionTimer = new() { Interval = 1000 };
    private readonly Func<TeamState> state;
    private readonly UpdateChecker checker;
    private readonly UpdatePanel updates;
    private readonly Dictionary<Label, string> labels = new();
    private readonly Dictionary<SwitchCheckBox, string> toggles = new();
    private readonly Label title = new(), subtitle = new();
    private readonly RoundedActionButton save = new(), cancel = new();
    private readonly ComboBox language = new(), show = new(), names = new(), avatar = new(), alignment = new();
    private readonly NumericUpDown port = new(), fontSize = new(), width = new();

    private readonly SwitchCheckBox autoWindows = new(), showStatus = new(), clickThrough = new();
    private readonly TextBox hotkey = new();
    private readonly AppearanceEditor colors = new();
    private readonly LinkLabel resetColors = new();
    internal static readonly Color Blue = Color.FromArgb(12, 74, 160); // #0C4AA0
    internal static readonly Color Ink = Color.FromArgb(20, 30, 52);
    private static readonly Color Canvas = Color.FromArgb(239, 247, 255);

    public SettingsForm(AppConfig cfg, Func<AppConfig, bool> apply, UpdateChecker checker, Func<TeamState> state)
    {
        this.cfg = cfg;
        this.apply = apply;
        this.checker = checker;
        this.state = state;
        updates = new UpdatePanel(checker);
        SuspendLayout();
        Font = new Font("Segoe UI", 9.5f);
        // Размеры проверены при 125%. Для более крупного текста масштабируем и сетку.
        int designDpi = Math.Min(DeviceDpi, 120);
        AutoScaleDimensions = new SizeF(designDpi, designDpi);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath!);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(540, 480);
        Size = new Size(760, 720);
        BackColor = Canvas;
        Build();
        LoadValues();
        Relabel();
        loading = false;
        UpdatePreview();
        FormClosed += (_, _) => PreviewChanged?.Invoke(null);
        ResumeLayout(true);
        checker.Changed += UpdateTabTitle;
        connectionTimer.Tick += (_, _) => RefreshConnection();
        Shown += (_, _) =>
        {
            FitScreen();
            (applicationTab.Checked ? applicationTab : overlayTab).Select();
            connectionTimer.Start();
        };
    }

    private void Build()
    {
        var frame = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Margin = Padding.Empty, Padding = Padding.Empty };
        frame.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        frame.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        frame.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        frame.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        Controls.Add(frame);
        header.Dock = DockStyle.Top; header.Height = 70; header.BackColor = Canvas;
        header.Cursor = Cursors.SizeAll;
        header.MouseDown += DragWindow;
        header.Paint += (_, e) => {
            if (Icon is null) return;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            using var logo = Icon.ToBitmap();
            e.Graphics.DrawImage(logo, new Rectangle(34, 16, 44, 44));
        };
        title.Font = new Font("Segoe UI", 15, FontStyle.Bold); title.ForeColor = Ink;
        title.Left = 92; title.AutoSize = true;
        subtitle.Font = new Font("Segoe UI", 9); subtitle.ForeColor = Color.FromArgb(100, 112, 135);
        subtitle.Left = 94; subtitle.AutoSize = true;
        header.Controls.Add(title); header.Controls.Add(subtitle);
        void AlignTitle()
        {
            title.Top = Math.Max(0, (header.Height - title.Height - subtitle.Height) / 2);
            subtitle.Top = title.Bottom;
        }
        header.Resize += (_, _) => AlignTitle();
        title.SizeChanged += (_, _) => AlignTitle();
        subtitle.SizeChanged += (_, _) => AlignTitle();
        title.Cursor = Cursors.SizeAll;
        subtitle.Cursor = Cursors.SizeAll;
        title.MouseDown += DragWindow;
        subtitle.MouseDown += DragWindow;
        var close = new Button { Text = "×", FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 16),
            Width = 40, Height = 40, Top = 15, TabStop = false,
            BackColor = Canvas, Anchor = AnchorStyles.Top | AnchorStyles.Right };
        close.FlatAppearance.BorderSize = 0;
        close.Click += (_, _) => Close();
        header.Controls.Add(close);
        SetupCombo(language);
        language.Items.AddRange(Lang.Supported.ToArray());
        language.Width = 194;
        header.Controls.Add(language);
        header.Resize += (_, _) =>
        {
            close.Left = header.Width - close.Width - 16;
            language.Left = close.Left - language.Width - 14;
            language.Top = (header.Height - language.Height) / 2;
        };
        language.SelectedIndexChanged += (_, _) =>
        {
            bool wasLoading = loading;
            loading = true;
            Relabel();
            loading = wasLoading;
            UpdatePreview();
        };
        header.Dock = DockStyle.Fill;
        frame.Controls.Add(header, 0, 0);

        var pages = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, TabIndex = 1,
            Padding = new Padding(29, 0, 31, 8), ColumnCount = 2, RowCount = 1 };
        pages.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        pages.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        pages.Controls.Add(overlayTab, 0, 0);
        pages.Controls.Add(applicationTab, 1, 0);
        frame.Controls.Add(pages, 0, 1);

        footer.TabIndex = 3;
        footer.Dock = DockStyle.Bottom; footer.Height = 55; footer.BackColor = Canvas;
        SetupButton(save, true); SetupButton(cancel, false);
        footer.Controls.Add(save); footer.Controls.Add(cancel);
        footer.Controls.Add(connectionStatus);
        connectionStatus.SizeChanged += (_, _) => connectionStatus.Top = (footer.Height - connectionStatus.Height) / 2;
        footer.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(connectionStatus.ForeColor);
            e.Graphics.FillEllipse(brush, 28, footer.Height / 2 - 5, 10, 10);
        };
        CancelButton = cancel;
        footer.Resize += (_, _) =>
        {
            cancel.Left = footer.Width - cancel.Width - 30;
            save.Left = cancel.Left - save.Width - 12;
            connectionStatus.Top = (footer.Height - connectionStatus.Height) / 2;
        };
        save.Click += (_, _) => Save(); cancel.Click += (_, _) => Close();
        footer.Dock = DockStyle.Fill;
        frame.Controls.Add(footer, 0, 3);

        body.TabIndex = 2;
        body.Dock = DockStyle.Fill; body.FlowDirection = FlowDirection.TopDown;
        body.WrapContents = false; body.AutoScroll = true;
        body.Padding = new Padding(26, 2, 26, 0); body.BackColor = Canvas;
        frame.Controls.Add(body, 0, 2);
        body.Resize += (_, _) => ResizeCards();

        var display = Card("section.display");
        SetupCombo(show); SetupCombo(names); SetupCombo(avatar); SetupCombo(alignment);
        Add(display, Row("settings.show", show));
        Add(display, Row("settings.names", names));
        Add(display, Row("settings.avatar", avatar));
        Add(display, Row("settings.alignment", alignment));
        fontSize.Minimum = 10; fontSize.Maximum = 26;
        width.Minimum = 180; width.Maximum = 700; width.Increment = 10;
        Add(display, Row("settings.fontsize", fontSize));
        Add(display, Row("settings.width", width));

        var colorCard = Card("section.colors");
        var colorHead = ((List<Control>)colorCard.Tag!)[0];
        resetColors.AutoSize = true;
        resetColors.LinkBehavior = LinkBehavior.HoverUnderline;
        resetColors.LinkColor = Blue;
        resetColors.LinkClicked += (_, _) => colors.Value = new OverlayStyle();
        void PositionReset() => resetColors.Location = new Point(
            colorHead.Width - resetColors.Width - 18, (colorHead.Height - resetColors.Height) / 2);
        colorHead.Controls.Add(resetColors);
        colorHead.Resize += (_, _) => PositionReset();
        resetColors.SizeChanged += (_, _) => PositionReset();
        Add(colorCard, colors);
        foreach (var combo in new[] { avatar, names, show, alignment })
            combo.SelectedIndexChanged += (_, _) => UpdatePreview();
        fontSize.ValueChanged += (_, _) => UpdatePreview();
        width.ValueChanged += (_, _) => UpdatePreview();
        colors.StyleEdited += UpdatePreview;
        showStatus.CheckedChanged += (_, _) => UpdatePreview();

        var connection = Card("section.connection", application: true);
        port.Minimum = 1; port.Maximum = 65535;
        Add(connection, Row("settings.port", port, "settings.port.hint"));

        var behavior = Card("section.behavior", application: true);
        Add(behavior, Row("settings.hotkey", hotkey));
        var switches = new TableLayoutPanel { Dock = DockStyle.Top, Height = 116,
            ColumnCount = 1, RowCount = 3, BackColor = Color.White,
            Padding = new Padding(66, 8, 18, 12) };
        for (int i = 0; i < 3; i++) switches.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 3));
        int switchRow = 0;
        foreach (var (box, key) in new[] { (autoWindows, "settings.autostart.win"),
            (showStatus, "settings.showStatus"), (clickThrough, "settings.clickthrough") })
        {
            box.Appearance = Appearance.Normal;
            box.AutoSize = false; box.Dock = DockStyle.Fill;
            box.Margin = new Padding(0, 0, 0, 0);
            box.BackColor = Color.White; box.ForeColor = Ink;
            toggles[box] = key;
            switches.Controls.Add(box, 0, switchRow++);
        }
        Add(behavior, switches);

        Add(Card("section.updates", application: true), updates);
        port.ValueChanged += (_, _) => MarkEdited();
        autoWindows.CheckedChanged += (_, _) => MarkEdited();
        clickThrough.CheckedChanged += (_, _) => MarkEdited();
        hotkey.TextChanged += (_, _) => MarkEdited();
        updates.StartupChanged += MarkEdited;

        // Lay out children explicitly so WinForms Dock/Z-order cannot reverse the sections.
        foreach (var card in cards)
        {
            var children = (List<Control>)card.Tag!;
            var heading = children[0];
            int y = heading.Height;
            foreach (var child in children.Skip(1))
            {
                child.Dock = DockStyle.None;
                child.Location = new Point(0, y);
                child.Width = card.Width;
                child.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                y += child.Height;
            }
            heading.Dock = DockStyle.None;
            heading.Location = Point.Empty;
            heading.Width = card.Width;
            heading.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            card.Height = y + 14;
            body.Controls.Add(card);
        }
        overlayTab.CheckedChanged += (_, _) => { if (overlayTab.Checked) SelectPage(false); };
        applicationTab.CheckedChanged += (_, _) => { if (applicationTab.Checked) SelectPage(true); };
        overlayTab.Checked = true;
        ResizeCards();
    }

    public void ShowApplicationPage() => applicationTab.Checked = true;

    private void SelectPage(bool application)
    {
        if (Visible) (application ? applicationTab : overlayTab).Select();
        body.SuspendLayout();
        body.AutoScrollPosition = Point.Empty;
        foreach (var card in cards) card.Visible = applicationCards.Contains(card) == application;
        body.ResumeLayout(true);
        ResizeCards();
    }

    private void MarkEdited()
    {
        if (loading) return;
        save.Text = SelectedLanguage.T("settings.save");
        cancel.Text = SelectedLanguage.T("settings.cancel");
        save.Enabled = true;
    }

    private void UpdatePreview()
    {
        if (loading) return;
        MarkEdited();
        var draft = ReadDisplay();
        colors.SetParticipants(draft.AvatarEnum, draft.NameMode == "both", !draft.ShowAll,
            draft.Alignment == "right", draft.FontSize);
        PreviewChanged?.Invoke(draft);
    }

    private void RefreshConnection()
    {
        string? message = state().ConnectionMessage(SelectedLanguage, cfg.Port);
        var text = message ?? SelectedLanguage.T("settings.connected");
        if (connectionStatus.Text == text) return;
        connectionStatus.Text = text;
        connectionStatus.ForeColor = message == null ? Color.FromArgb(21, 112, 78) : Color.FromArgb(143, 83, 16);
        footer.Invalidate();
    }

    private void UpdateTabTitle()
    {
        applicationTab.Text = SelectedLanguage.T("tab.app") +
            (checker.Status == UpdateStatus.Available ? $"   ·   ↑ v{checker.Latest}" : "");
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            checker.Changed -= UpdateTabTitle;
            connectionTimer.Dispose();
        }
        base.Dispose(disposing);
    }

    private Panel Card(string key, bool application = false)
    {
        var card = new RoundedCard { BackColor = Color.White, Width = 680,
            Margin = new Padding(0, 0, 0, 10) };
        var head = new Panel { Height = 42, BackColor = Color.White };
        head.Paint += (_, e) => DrawSectionIcon(e.Graphics, key);
        var caption = new Label { AutoSize = true, UseMnemonic = false, Location = new Point(66, 10),
            Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Ink };
        labels[caption] = key; head.Controls.Add(caption); card.Controls.Add(head);
        if (key == "section.display")
        {
            var hint = new Label { AutoSize = true, UseMnemonic = false, ForeColor = Color.FromArgb(78, 99, 126) };
            labels[hint] = "settings.dragHint";
            head.Controls.Add(hint);
            void PlaceHint()
            {
                hint.Location = new Point(head.Width - hint.Width - 18, (head.Height - hint.Height) / 2);
                hint.Visible = hint.Left >= caption.Right + 12;
            }
            head.Resize += (_, _) => PlaceHint();
            hint.SizeChanged += (_, _) => PlaceHint();
            caption.SizeChanged += (_, _) => PlaceHint();
        }
        card.Tag = new List<Control> { head };
        cards.Add(card);
        if (application) applicationCards.Add(card);
        return card;
    }

    private static void Add(Panel card, Control child)
    {
        card.Controls.Add(child);
        ((List<Control>)card.Tag!).Add(child);
    }

    private void DragWindow(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        NativeMethods.ReleaseCapture();
        NativeMethods.SendMessage(Handle, 0x00A1 /* WM_NCLBUTTONDOWN */,
            (IntPtr)2 /* HTCAPTION */, IntPtr.Zero);
    }

    private static void DrawSectionIcon(Graphics g, string key)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new Rectangle(16, 6, 32, 32);
        var center = new Point(r.X + r.Width / 2, r.Y + r.Height / 2);
        using var tile = new GraphicsPath();
        tile.AddArc(r.X, r.Y, 10, 10, 180, 90);
        tile.AddArc(r.Right - 10, r.Y, 10, 10, 270, 90);
        tile.AddArc(r.Right - 10, r.Bottom - 10, 10, 10, 0, 90);
        tile.AddArc(r.X, r.Bottom - 10, 10, 10, 90, 90);
        tile.CloseFigure();
        using var fill = new SolidBrush(Blue);
        using var pen = new Pen(Color.White, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.FillPath(fill, tile);
        switch (key)
        {
            case "section.updates":
                g.DrawEllipse(pen, 22, 12, 20, 20);
                g.DrawLine(pen, 32, 27, 32, 17);
                g.DrawLines(pen, new Point[] { new(28, 21), new(32, 17), new(36, 21) });
                break;
            case "section.connection":
                g.DrawArc(pen, 21, 15, 14, 12, 120, 270);
                g.DrawArc(pen, 29, 19, 14, 12, 300, 270);
                g.DrawLine(pen, 28, 27, 36, 19);
                break;
            case "section.display":
                g.DrawEllipse(pen, 27, 12, 10, 10);
                g.DrawArc(pen, 22, 23, 20, 10, 180, 180);
                g.DrawEllipse(pen, 20, 18, 5, 5);
                g.DrawEllipse(pen, 39, 18, 5, 5);
                break;
            case "section.colors":
                g.DrawEllipse(pen, 22, 12, 20, 20);
                g.FillPie(Brushes.White, 22, 12, 20, 20, 90, 180);
                break;
            case "section.behavior":
                g.DrawEllipse(pen, center.X - 9, center.Y - 9, 18, 18);
                g.DrawEllipse(pen, center.X - 3, center.Y - 3, 6, 6);
                for (int i = 0; i < 8; i++)
                {
                    double a = i * Math.PI / 4;
                    int x1 = center.X + (int)(10 * Math.Cos(a)), y1 = center.Y + (int)(10 * Math.Sin(a));
                    int x2 = center.X + (int)(12 * Math.Cos(a)), y2 = center.Y + (int)(12 * Math.Sin(a));
                    g.DrawLine(pen, x1, y1, x2, y2);
                }
                break;
        }
    }

    private TableLayoutPanel Row(string key, Control control, string? hint = null)
    {
        var row = new TableLayoutPanel { Dock = DockStyle.Top, Height = hint is null ? 36 : 60,
            ColumnCount = 2, RowCount = hint is null ? 1 : 2,
            Padding = new Padding(66, 1, 18, 1), BackColor = Color.White };
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56));
        row.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        if (hint is not null) row.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        row.Controls.Add(Label(key), 0, 0);
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        control.Margin = Padding.Empty;
        row.Controls.Add(control, 1, 0);
        if (hint is not null)
        {
            var note = Label(hint);
            note.Font = new Font("Segoe UI", 8.5f); note.ForeColor = Color.Gray;
            row.Controls.Add(note, 0, 1); row.SetColumnSpan(note, 2);
        }
        return row;
    }

    private Label Label(string key)
    {
        var label = new Label { Dock = DockStyle.Fill, Margin = new Padding(3, 1, 3, 1),
            TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false,
            AutoEllipsis = false, ForeColor = Ink, BackColor = Color.White };
        labels[label] = key; return label;
    }

    private static void SetupCombo(ComboBox combo)
    {
        combo.DropDownStyle = ComboBoxStyle.DropDownList;
        combo.MaxDropDownItems = 12;
    }
    private static void SetupButton(RoundedActionButton button, bool primary)
    {
        button.Width = 108; button.Height = 34; button.Top = 7;
        button.Primary = primary;
        button.BackColor = Canvas;
        button.ForeColor = primary ? Color.White : Ink;
        button.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
    }
    private void ResizeCards()
    {
        int w = Math.Max(470, body.ClientSize.Width - body.Padding.Horizontal - 2);
        foreach (var card in cards) card.Width = w;
    }
    private void FitScreen()
    {
        var r = Screen.FromControl(this).WorkingArea;
        int contentHeight = cards.GroupBy(applicationCards.Contains)
            .Max(page => page.Sum(c => c.Height + c.Margin.Vertical)) + body.Padding.Vertical;
        Height = Math.Max(Height, Height - body.ClientSize.Height + contentHeight + 4);
        Size = new Size(Math.Min(Width, r.Width), Math.Min(Height, r.Height - 16));
        Location = new Point(r.Left + (r.Width - Width) / 2, r.Top + (r.Height - Height) / 2);
        ResizeCards();
    }
    private void Options(ComboBox c, int index, params string[] keys)
    {
        c.BeginUpdate(); c.Items.Clear();
        foreach (var key in keys) c.Items.Add(SelectedLanguage.T(key));
        c.DropDownWidth = Math.Max(c.Width, keys.Max(key =>
            TextRenderer.MeasureText(SelectedLanguage.T(key), c.Font).Width) + SystemInformation.VerticalScrollBarWidth + 8);
        c.SelectedIndex = Math.Clamp(index, 0, keys.Length - 1); c.EndUpdate();
    }
    private void Relabel()
    {
        Text = title.Text = SelectedLanguage.T("settings.title");
        subtitle.Text = $"v{UpdateChecker.Installed}";
        language.AccessibleName = SelectedLanguage.T("settings.language");
        overlayTab.Text = SelectedLanguage.T("tab.overlay");
        UpdateTabTitle();
        RefreshConnection();
        foreach (var pair in labels) pair.Key.Text = SelectedLanguage.T(pair.Value);
        Options(show, show.SelectedIndex, "settings.show.all", "settings.show.talking");
        Options(names, names.SelectedIndex, "settings.names.both", "settings.names.nick");
        Options(alignment, alignment.SelectedIndex, "settings.alignment.left", "settings.alignment.right");
        Options(avatar, avatar.SelectedIndex, "settings.avatar.right", "settings.avatar.left", "settings.avatar.none");
        foreach (var pair in toggles) pair.Key.Text = SelectedLanguage.T(pair.Value);
        colors.Relabel(SelectedLanguage);
        updates.Relabel(SelectedLanguage);
        resetColors.Text = SelectedLanguage.T("settings.resetColors");
        save.Text = SelectedLanguage.T("settings.save"); cancel.Text = SelectedLanguage.T("settings.cancel");
    }
    private void LoadValues()
    {
        language.SelectedItem = Lang.Find(cfg.Language);
        colors.Value = cfg.Style;
        updates.CheckOnStartup = cfg.CheckUpdatesOnStartup;
        port.Value = Math.Clamp(cfg.Port, 1, 65535);
        show.SelectedIndex = cfg.ShowAll ? 0 : 1;
        names.SelectedIndex = cfg.NameMode == "nick" ? 1 : 0;
        alignment.SelectedIndex = cfg.Alignment == "right" ? 1 : 0;
        avatar.SelectedIndex = cfg.AvatarSide switch { "left" => 1, "none" => 2, _ => 0 };

        autoWindows.Checked = cfg.AutoStartWindows; showStatus.Checked = cfg.ShowStatusMessages;
        clickThrough.Checked = cfg.ClickThrough;
        hotkey.Text = cfg.Hotkey;
        fontSize.Value = Math.Clamp(cfg.FontSize, 10, 26);
        width.Value = Math.Clamp(cfg.WindowWidth, 180, 700);
    }
    private AppConfig ReadDisplay()
    {
        var draft = cfg.Copy();
        draft.Language = SelectedLanguage.Code;
        draft.Style = colors.Value;
        draft.ShowAll = show.SelectedIndex != 1;
        draft.NameMode = names.SelectedIndex == 1 ? "nick" : "both";
        draft.Alignment = alignment.SelectedIndex == 1 ? "right" : "left";
        draft.AvatarSide = avatar.SelectedIndex switch { 1 => "left", 2 => "none", _ => "right" };
        draft.ShowStatusMessages = showStatus.Checked;
        draft.FontSize = (int)fontSize.Value;
        draft.WindowWidth = (int)width.Value;
        return draft;
    }

    private void Save()
    {
        var next = ReadDisplay();
        next.CheckUpdatesOnStartup = updates.CheckOnStartup;
        next.Port = (int)port.Value;
        next.AutoStartWindows = autoWindows.Checked;
        next.ClickThrough = clickThrough.Checked;
        if (!string.IsNullOrWhiteSpace(hotkey.Text)) next.Hotkey = hotkey.Text.Trim();
        if (!apply(next))
        {
            MessageBox.Show(this, SelectedLanguage.T("settings.saveError"), Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        cfg = next;
        hotkey.Text = cfg.Hotkey;
        RefreshConnection();
        save.Text = SelectedLanguage.T("settings.saved");
        save.Enabled = false;
        cancel.Text = SelectedLanguage.T("settings.close");
    }
}

/// <summary>Обычная группа переключателей сохраняет управление стрелками и с клавиатуры.</summary>
internal sealed class PageButton : RadioButton
{
    public PageButton()
    {
        Appearance = Appearance.Button;
        AutoSize = false;
        Dock = DockStyle.Fill;
        Margin = Padding.Empty;
        Font = new Font("Segoe UI", 10, FontStyle.Bold);
        Cursor = Cursors.Hand;
        DoubleBuffered = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        bool highlight = (Focused && ShowFocusCues) || ClientRectangle.Contains(PointToClient(MousePosition));
        g.Clear(highlight ? Color.FromArgb(221, 236, 255) : BackColor);
        using var line = new SolidBrush(Checked ? SettingsForm.Blue : Color.FromArgb(205, 222, 243));
        int h = Checked ? 3 : 1;
        g.FillRectangle(line, 0, Height - h, Width, h);
        TextRenderer.DrawText(g, Text, Font, ClientRectangle,
            Checked ? SettingsForm.Blue : Color.FromArgb(73, 91, 117),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); Invalidate(); }
}

internal sealed class RoundedActionButton : Button
{
    private bool hover, pressed;
    public bool Primary { get; set; }

    public RoundedActionButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = new GraphicsPath();
        const int d = 14;
        var r = new RectangleF(1, 1, Width - 2, Height - 2);
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        var color = Primary && !Enabled ? Color.FromArgb(21, 112, 78) :
            Primary ? (pressed ? Color.FromArgb(6, 46, 104) : hover ? Color.FromArgb(8, 56, 120) : SettingsForm.Blue)
            : hover ? Color.FromArgb(230, 238, 250) : Color.White;
        using var fill = new SolidBrush(color);
        g.FillPath(fill, path);
        if (!Primary)
        {
            using var border = new Pen(Color.FromArgb(214, 224, 237));
            g.DrawPath(border, path);
        }
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        if (Focused && ShowFocusCues)
            ControlPaint.DrawFocusRectangle(g, new Rectangle(7, 6, Width - 14, Height - 12), ForeColor, color);
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
}

internal sealed class RoundedCard : Panel
{
    public RoundedCard() => DoubleBuffered = true;
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (Width < 20 || Height < 20) return;
        using var path = Path();
        var old = Region;
        Region = new Region(path);
        old?.Dispose();
    }
    private GraphicsPath Path()
    {
        var path = new GraphicsPath();
        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        const int d = 18;
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(Color.FromArgb(223, 231, 241));
        using var path = Path();
        e.Graphics.DrawPath(pen, path);
    }
}

/// <summary>Keyboard-accessible checkbox styled like a blue/gray switch.</summary>
internal sealed class SwitchCheckBox : CheckBox
{
    public SwitchCheckBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        Cursor = Cursors.Hand;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(BackColor);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new Rectangle(1, (Height - 23) / 2, 46, 23);
        using var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, 23, 23, 90, 180);
        path.AddArc(r.Right - 23, r.Y, 23, 23, 270, 180);
        path.CloseFigure();
        using var background = new SolidBrush(Checked ? SettingsForm.Blue : Color.FromArgb(179, 187, 202));
        e.Graphics.FillPath(background, path);
        using var knob = new SolidBrush(Color.White);
        e.Graphics.FillEllipse(knob, Checked ? r.Right - 21 : r.Left + 2, r.Top + 2, 19, 19);
        TextRenderer.DrawText(e.Graphics, Text, Font,
            new Rectangle(57, 0, Math.Max(0, Width - 59), Height), ForeColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        if (Focused) ControlPaint.DrawFocusRectangle(e.Graphics, new Rectangle(0, 0, Width - 1, Height - 1));
    }
}
