using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace TS6Overlay;

/// <summary>Размер подписи по видимым пикселям, без служебных полей шрифта.</summary>
internal readonly record struct Caption(string Text, int FontSize, int Dpi, bool Talking, int MaxWidth, Color Ink)
{
    public Bitmap Render()
    {
        using var font = new Font("Segoe UI", FontSize, Talking ? FontStyle.Bold : FontStyle.Regular);
        using var format = new StringFormat(StringFormat.GenericTypographic)
        {
            FormatFlags = StringFormatFlags.NoWrap,
            Trimming = StringTrimming.EllipsisCharacter
        };
        int height = (int)Math.Ceiling(font.GetHeight(Dpi)) + 8;
        using var canvas = new Bitmap(MaxWidth + 8, height, PixelFormat.Format32bppPArgb);
        canvas.SetResolution(Dpi, Dpi);
        using (var g = Graphics.FromImage(canvas))
        {
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using var brush = new SolidBrush(Ink);
            g.DrawString(Text, font, brush, new RectangleF(4, 4, MaxWidth, height - 4), format);
        }
        return canvas.Clone(InkBounds(canvas), canvas.PixelFormat);
    }

    private static Rectangle InkBounds(Bitmap image)
    {
        var rect = new Rectangle(Point.Empty, image.Size);
        var data = image.LockBits(rect, ImageLockMode.ReadOnly, image.PixelFormat);
        try
        {
            int left = rect.Width, right = -1, top = rect.Height, bottom = -1;
            var row = new int[rect.Width];
            for (int y = 0; y < rect.Height; y++)
            {
                Marshal.Copy(data.Scan0 + y * data.Stride, row, 0, row.Length);
                for (int x = 0; x < row.Length; x++)
                {
                    if ((uint)row[x] >> 24 < 16) continue;
                    left = Math.Min(left, x);
                    right = Math.Max(right, x);
                    top = Math.Min(top, y);
                    bottom = y;
                }
            }
            return right < left ? new Rectangle(0, 0, 1, 1) : Rectangle.FromLTRB(left, top, right + 1, bottom + 1);
        }
        finally { image.UnlockBits(data); }
    }
}
