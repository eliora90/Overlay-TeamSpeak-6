using System.Drawing.Drawing2D;
using TS6Core;

namespace TS6Overlay;

/// <summary>Редактирует локальный экземпляр оформления до нажатия «Сохранить».</summary>
internal sealed class AppearanceEditor : TableLayoutPanel
{
    private readonly ColorButton text = new(), highlight = new(), background = new();
    private readonly Label textLabel = Field(), highlightLabel = Field(), backgroundLabel = Field();
    private readonly Label transparencyLabel = Field(), percent = Field();
    private readonly TrackBar transparency = new()
    {
        Minimum = 0, Maximum = 100, LargeChange = 10, TickStyle = TickStyle.None,
        AutoSize = false, Dock = DockStyle.Fill, Margin = new Padding(0, 8, 0, 0)
    };
    private readonly Preview preview = new();
    public event Action? StyleEdited;

    public OverlayStyle Value
    {
        get => new(text.Rgb, highlight.Rgb, background.Rgb, transparency.Value);
        set
        {
            text.Rgb = value.Text;
            highlight.Rgb = value.Highlight;
            background.Rgb = value.Background;
            transparency.Value = Math.Clamp(value.Transparency, 0, 100);
            RefreshPreview();
        }
    }

    public AppearanceEditor()
    {
        BackColor = Color.White;
        ForeColor = SettingsForm.Ink;
        Padding = new Padding(66, 3, 18, 0);
        Height = 202;
        ColumnCount = 3;
        RowCount = 4;
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61));
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39));
        ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 142));
        for (int i = 0; i < 3; i++) RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
        RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        preview.Dock = DockStyle.Fill;
        preview.Margin = new Padding(3, 6, 24, 6);
        Controls.Add(preview, 0, 0);
        SetRowSpan(preview, 3);
        Controls.Add(textLabel, 1, 0);
        Controls.Add(highlightLabel, 1, 1);
        Controls.Add(backgroundLabel, 1, 2);
        Controls.Add(text, 2, 0);
        Controls.Add(highlight, 2, 1);
        Controls.Add(background, 2, 2);
        transparencyLabel.Margin = new Padding(3, 0, 0, 0);
        Controls.Add(transparencyLabel, 0, 3);
        var slider = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty,
            ColumnCount = 2, RowCount = 1 };
        slider.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        slider.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 58));
        slider.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        percent.TextAlign = ContentAlignment.MiddleRight;
        slider.Controls.Add(transparency, 0, 0);
        slider.Controls.Add(percent, 1, 0);
        Controls.Add(slider, 1, 3);
        SetColumnSpan(slider, 2);
        foreach (var button in new[] { text, highlight, background })
            button.Click += (_, _) =>
            {
                using var dialog = new ColorDialog { Color = OverlayStyle.Rgb(button.Rgb), FullOpen = true };
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                button.Rgb = dialog.Color.ToArgb() & 0xFFFFFF;
                RefreshPreview();
            };
        transparency.ValueChanged += (_, _) => RefreshPreview();
    }

    private static Label Field() => new()
    {
        Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false,
        Margin = Padding.Empty
    };

    public void Relabel(Lang.Language language)
    {
        text.AccessibleName = textLabel.Text = language.T("settings.textColor");
        highlight.AccessibleName = highlightLabel.Text = language.T("settings.highlight");
        background.AccessibleName = backgroundLabel.Text = language.T("settings.background");
        transparency.AccessibleName = transparencyLabel.Text = language.T("settings.transparency");
    }

    public void SetParticipants(AvatarSide side, bool names, bool speakersOnly, bool right, int fontSize)
    {
        preview.Side = side;
        preview.Names = names;
        preview.SpeakersOnly = speakersOnly;
        preview.RightAligned = right;
        preview.Points = fontSize;
        preview.Invalidate();
    }

    private void RefreshPreview()
    {
        percent.Text = $"{transparency.Value}%";
        preview.Style = Value;
        preview.Invalidate();
        StyleEdited?.Invoke();
    }

    private sealed class Preview : Control
    {
        public OverlayStyle Style { get; set; } = new();
        public AvatarSide Side { get; set; }
        public bool Names { get; set; }
        public bool SpeakersOnly { get; set; }
        public bool RightAligned { get; set; }
        public int Points { get; set; } = 12;

        public Preview() { DoubleBuffered = true; ResizeRedraw = true; }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 48 || Height < 50) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            DrawScene(g);
            int h = CapsuleLayout.RowHeight(DeviceDpi, Points) - 6;
            var layout = new CapsuleLayout(h);
            int count = SpeakersOnly ? 1 : 2;
            int totalHeight = count * (h + 6) - 6;
            using var face = Side == AvatarSide.None ? null : SampleAvatar();
            var firstText = new Caption(Names ? "Astra (Mia)" : "Astra", Points, DeviceDpi,
                true, 600, Style.Ink(true));
            var secondText = new Caption(Names ? "Vega (Leo)" : "Vega", Points, DeviceDpi,
                false, 600, Style.Ink(false));
            using var speaker = firstText.Render();
            using var idle = secondText.Render();
            ParticipantRow Sample(Bitmap label, Caption text)
            {
                bool talking = text.Talking;
                using var alternate = (text with { Talking = !talking }).Render();
                int slot = Math.Max(label.Width, alternate.Width);
                var (pad, extra) = layout.Measure(face, Side, !talking, !talking);
                return new(label, slot + extra, pad, face, Side, !talking, !talking, talking, default, slot);
            }
            var first = Sample(speaker, firstText);
            var second = Sample(idle, secondText);
            int totalWidth = Math.Max(first.Width, SpeakersOnly ? 0 : second.Width);
            // Сначала рендерим как в игре, иначе прорези значков стирают фон примера.
            using var layer = new Bitmap(totalWidth + 4, totalHeight + 4);
            layer.SetResolution(DeviceDpi, DeviceDpi);
            using (var canvas = Graphics.FromImage(layer))
            {
                canvas.SmoothingMode = SmoothingMode.AntiAlias;
                int X(ParticipantRow row) => RightAligned ? totalWidth - row.Width + 2 : 2;
                layout.Draw(canvas, Style, first, X(first), 2);
                if (!SpeakersOnly) layout.Draw(canvas, Style, second, X(second), 2 + h + 6);
            }
            float scale = Math.Min(1, Math.Min((Width - 24f) / layer.Width, (Height - 18f) / layer.Height));
            int w = (int)Math.Round(layer.Width * scale), height = (int)Math.Round(layer.Height * scale);
            int x = RightAligned ? Width - w - 12 : 12;
            if (scale == 1) g.DrawImageUnscaled(layer, x, (Height - height) / 2);
            else
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(layer, x, (Height - height) / 2, w, height);
            }
        }

        private static Bitmap SampleAvatar()
        {
            var face = new Bitmap(72, 72);
            using var g = Graphics.FromImage(face);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(68, 105, 179));
            g.FillEllipse(Brushes.AliceBlue, 23, 12, 26, 26);
            g.FillEllipse(Brushes.AliceBlue, 9, 42, 54, 54);
            return face;
        }

        private void DrawScene(Graphics g)
        {
            // В одном примере есть и светлое небо, и тёмный склон.
            using var sky = new LinearGradientBrush(ClientRectangle,
                Color.FromArgb(69, 108, 159), Color.FromArgb(202, 220, 241), 90f);
            g.FillRoundRect(sky, 0, 0, Width - 1, Height - 1, 18);
            using var clip = GdiRoundRect.RoundRectPath(0, 0, Width - 1, Height - 1, 18);
            var saved = g.Save();
            g.SetClip(clip);
            g.ScaleTransform(Width / 260f, Height / 143f);
            using var haze = new SolidBrush(Color.FromArgb(95, 235, 243, 255));
            using var ridge = new SolidBrush(Color.FromArgb(83, 113, 154));
            using var slope = new SolidBrush(Color.FromArgb(43, 69, 106));
            g.FillEllipse(haze, 202, 17, 35, 35);
            g.FillPolygon(ridge, new Point[] { new(0, 78), new(48, 61), new(94, 85), new(149, 48),
                new(183, 70), new(198, 63), new(260, 98), new(260, 143), new(0, 143) });
            g.FillPolygon(slope, new Point[] { new(0, 69), new(78, 105), new(98, 97), new(139, 113),
                new(203, 86), new(217, 88), new(260, 57), new(260, 143), new(0, 143) });
            g.Restore(saved);
        }
    }

    private sealed class ColorButton : Button
    {
        private int rgb;
        public int Rgb
        {
            get => rgb;
            set { rgb = value & 0xFFFFFF; Text = $"#{rgb:X6}"; Invalidate(); }
        }

        public ColorButton()
        {
            Dock = DockStyle.Fill;
            Cursor = Cursors.Hand;
            Margin = new Padding(0, 6, 0, 6);
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var border = new Pen(Focused ? SettingsForm.Blue : Color.FromArgb(195, 209, 227));
            g.DrawRoundRect(border, 1, 1, Width - 3, Height - 3, 12);
            using var color = new SolidBrush(OverlayStyle.Rgb(Rgb));
            int y = (Height - 18) / 2;
            g.FillRoundRect(color, 10, y, 18, 18, 6);
            using var edge = new Pen(Color.FromArgb(45, 20, 30, 52));
            g.DrawRoundRect(edge, 10, y, 18, 18, 6);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(36, 0, Width - 54, Height),
                SettingsForm.Ink, TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            using var arrow = new Pen(SettingsForm.Blue, 1.5f);
            int x = Width - 15, cy = Height / 2;
            g.DrawLines(arrow, new Point[] { new(x - 4, cy - 2), new(x, cy + 2), new(x + 4, cy - 2) });
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
    }
}
