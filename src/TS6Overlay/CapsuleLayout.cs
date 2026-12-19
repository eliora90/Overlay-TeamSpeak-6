using System.Drawing.Drawing2D;

namespace TS6Overlay;

internal sealed record ParticipantRow(Bitmap Label, int Width, int LeftPad, Image? Avatar,
    AvatarSide Side, bool Mic, bool Sound, bool Talking, DateTime Joined, int LabelSpace = 0);

/// <summary>Общая геометрия строки для окна поверх игры и предпросмотра в настройках.</summary>
internal readonly record struct CapsuleLayout(int PillHeight)
{
    private int SymbolSize => Math.Clamp((int)Math.Round(PillHeight * 0.56), 18, 40);
    private int Gap => Math.Max(6, (int)Math.Round(PillHeight * 0.21));
    private int SymbolGap => Math.Max(2, Gap / 3);
    private int AvatarSize => Math.Min(PillHeight - 8, 48);

    internal static int RowHeight(float dpi, int fontSize)
    {
        int pointSize = Math.Max(10, fontSize);
        using var item = new Font("Segoe UI", pointSize);
        // FontSize is in POINTS, while a WinForms window is in PIXELS. For 26 pt,
        // fontSize + 18 was too short and clipped both header and participant rows.
        return Math.Max(38, (int)Math.Ceiling(item.GetHeight(dpi)) + 16);
    }

    public (int LeftPad, int Extra) Measure(Image? avatar, AvatarSide side, bool mic, bool sound)
    {
        int pad = Math.Max(12, (int)Math.Round(PillHeight * 0.4));
        int avatarPad = (PillHeight - AvatarSize) / 2;
        int leftPad = avatar != null && side == AvatarSide.Left ? avatarPad : pad;
        int rightPad = avatar != null && side == AvatarSide.Right ? avatarPad : pad;
        int avatarWidth = avatar == null ? 0 : AvatarSize + Gap;
        int iconWidth = mic || sound ? Gap + SymbolSize : 0;
        if (mic && sound) iconWidth += SymbolGap + SymbolSize;
        int extra = leftPad + rightPad + avatarWidth + iconWidth;
        return (leftPad, extra);
    }

    public void Draw(Graphics g, OverlayStyle style, ParticipantRow row, int x, int y, double flash = 0)
    {
        int h = PillHeight;
        var background = style.DrawCapsule(g, new Rectangle(x, y, row.Width, h), row.Talking, flash);

        int cursor = x + row.LeftPad;
        int Center(int height) => y + (h - height) / 2;
        if (row.Avatar != null && row.Side == AvatarSide.Left)
        {
            DrawAvatar(g, new RectangleF(cursor, Center(AvatarSize), AvatarSize, AvatarSize), row.Avatar);
            cursor += AvatarSize + Gap;
        }
        int slot = Math.Max(row.Label.Width, row.LabelSpace);
        g.DrawImageUnscaled(row.Label, cursor + (slot - row.Label.Width) / 2, Center(row.Label.Height));
        cursor += slot;
        if (row.Mic || row.Sound) cursor += Gap;
        if (row.Mic)
        {
            DrawMutedIcon(g, cursor, Center(SymbolSize), false, background);
            cursor += SymbolSize;
        }
        if (row.Sound)
        {
            if (row.Mic) cursor += SymbolGap;
            DrawMutedIcon(g, cursor, Center(SymbolSize), true, background);
            cursor += SymbolSize;
        }
        if (row.Avatar != null && row.Side == AvatarSide.Right)
            DrawAvatar(g, new RectangleF(cursor + Gap, Center(AvatarSize), AvatarSize, AvatarSize), row.Avatar);
    }

    private void DrawMutedIcon(Graphics g, int x, int y, bool headphones, Color background)
    {
        var saved = g.Save();
        try
        {
            // Единая сетка 24 × 24. Зазор вдоль черты сохраняет силуэт на малом размере.
            g.TranslateTransform(x - 0.5f, y - 0.5f);
            g.ScaleTransform(SymbolSize / 24f, SymbolSize / 24f);
            using var pen = new Pen(Color.FromArgb(255, 115, 119), 2.1f)
                { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            if (headphones)
            {
                g.DrawArc(pen, 3, 3, 18, 18, 180, 180);
                g.DrawRoundRect(pen, 3, 12, 5, 8, 3.5f);
                g.DrawRoundRect(pen, 16, 12, 5, 8, 3.5f);
            }
            else
            {
                g.DrawRoundRect(pen, 9, 2.5f, 6, 11, 6);
                g.DrawArc(pen, 5, 3, 14, 14, 0, 180);
                g.DrawLine(pen, 12, 17, 12, 21.5f);
                g.DrawLine(pen, 9, 21.5f, 15, 21.5f);
            }
            using var gap = new Pen(background, 5f);
            g.CompositingMode = CompositingMode.SourceCopy;
            g.DrawLine(gap, 3, 3, 21, 21);
            g.CompositingMode = CompositingMode.SourceOver;
            g.DrawLine(pen, 3, 3, 21, 21);
        }
        finally { g.Restore(saved); }
    }


    private static void DrawAvatar(Graphics g, RectangleF r, Image img)
    {
        using var texture = new TextureBrush(img, WrapMode.Clamp);
        texture.TranslateTransform(r.X, r.Y);
        texture.ScaleTransform(r.Width / img.Width, r.Height / img.Height);
        g.FillEllipse(texture, r);
        using var pen = new Pen(Color.FromArgb(120, 255, 255, 255), 1.4f);
        g.DrawEllipse(pen, r);
    }
}
