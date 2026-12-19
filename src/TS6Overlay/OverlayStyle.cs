namespace TS6Overlay;

/// <summary>Цвета в формате RGB. Прозрачность от 0 до 100 относится только к заливке.</summary>
public sealed record OverlayStyle(int Text = 0xE1E1E4, int Highlight = 0x47E289,
    int Background = 0x1E2025, int Transparency = 0)
{
    internal static Color Rgb(int rgb) => Color.FromArgb(255, Color.FromArgb(rgb));

    internal Color Ink(bool talking) => Rgb(talking ? Highlight : Text);

    // Общая отрисовка для предпросмотра в настройках и окна поверх игры.
    internal Color DrawCapsule(Graphics g, Rectangle bounds, bool talking, double flash = 0)
    {
        var bg = Rgb(Background);
        int alpha = (255 * (100 - Math.Clamp(Transparency, 0, 100)) + 50) / 100;
        int Mix(int from, int to) => (int)Math.Round(from + (to - from) * flash);
        var color = Color.FromArgb(alpha, Mix(bg.R, 40), Mix(bg.G, 127), Mix(bg.B, 192));
        float stroke = talking ? 1.5f * g.DpiY / 96f : 0;
        float x = bounds.X - 0.5f + stroke / 2, y = bounds.Y - 0.5f + stroke / 2;
        float w = bounds.Width - stroke, h = bounds.Height - stroke;
        using var fill = new SolidBrush(color);
        g.FillRoundRect(fill, x, y, w, h, h);
        // Рамка должна оставаться непрозрачной даже при полностью прозрачном фоне.
        if (talking)
        {
            using var border = new Pen(Ink(true), stroke);
            g.DrawRoundRect(border, x, y, w, h, h);
        }
        return color;
    }
}
