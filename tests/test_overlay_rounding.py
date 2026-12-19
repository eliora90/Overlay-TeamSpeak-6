"""Regression checks for anti-aliased, per-pixel alpha overlay capsules."""
from pathlib import Path
import unittest

SOURCE = (Path(__file__).resolve().parents[1] / "src/TS6Overlay/OverlayForm.cs").read_text(encoding="utf-8")
NATIVE = (Path(__file__).resolve().parents[1] / "src/TS6Overlay/NativeMethods.cs").read_text(encoding="utf-8")
STYLE = (Path(__file__).resolve().parents[1] / "src/TS6Overlay/OverlayStyle.cs").read_text(encoding="utf-8")
LAYOUT = (Path(__file__).resolve().parents[1] / "src/TS6Overlay/CapsuleLayout.cs").read_text(encoding="utf-8")


class OverlayRoundingTests(unittest.TestCase):
    def test_capsules_use_per_pixel_alpha(self):
        self.assertNotIn("TransparencyKey", SOURCE)
        self.assertNotIn("SetLayeredWindowAttributes", NATIVE)
        self.assertIn("Format32bppPArgb", NATIVE)
        self.assertIn("AlphaFormat = AC_SRC_ALPHA", NATIVE)
        self.assertIn("ref blend, ULW_ALPHA", NATIVE)
        self.assertIn("g.Clear(Color.Transparent)", SOURCE)

    def test_concentric_smooth_speaker_border(self):
        self.assertIn("g.SmoothingMode = SmoothingMode.AntiAlias", SOURCE)
        self.assertNotIn("SmoothingMode.None", SOURCE)
        self.assertIn("g.FillRoundRect(fill, x, y, w, h, h)", STYLE)
        self.assertIn("g.DrawRoundRect(border, x, y, w, h, h)", STYLE)
        self.assertIn("new Pen(Ink(true), stroke)", STYLE)

    def test_transparency_applies_only_to_the_fill(self):
        editor = (Path(__file__).resolve().parents[1] / "src/TS6Overlay/AppearanceEditor.cs").read_text(encoding="utf-8")
        self.assertIn("SourceConstantAlpha = 255", NATIVE)
        self.assertNotIn("Opacity =", SOURCE)
        self.assertIn("100 - Math.Clamp(Transparency, 0, 100)", STYLE)
        self.assertIn("Color.FromArgb(alpha,", STYLE)
        self.assertIn("Color.FromArgb(255, Color.FromArgb(rgb))", STYLE)
        self.assertIn("style.DrawCapsule(g,", LAYOUT)
        self.assertIn("LayoutMetrics.Draw(g, View.Style", SOURCE)
        self.assertIn("layout.Draw(canvas, Style", editor)
        self.assertIn("View.Style.Ink(true)", SOURCE)
        self.assertIn("View.Style.Ink(false)", SOURCE)
        self.assertIn("Style.Ink(true)", editor)
        self.assertIn("Style.Ink(false)", editor)

    def test_text_uses_visible_glyph_bounds(self):
        caption = (Path(__file__).resolve().parents[1] / "src/TS6Overlay/Caption.cs").read_text(encoding="utf-8")
        self.assertIn("InkBounds(canvas)", caption)
        self.assertIn("Center(row.Label.Height)", LAYOUT)
        self.assertIn("leftPad + rightPad + avatarWidth + iconWidth", LAYOUT)

    def test_speaking_keeps_avatar_and_icons_stationary(self):
        self.assertIn("Math.Max(regular.Width, bold.Width)", SOURCE)
        self.assertIn("cursor += slot;", LAYOUT)
        self.assertIn("work.Right - size.Width", SOURCE)
        self.assertIn("work.Bottom - size.Height", SOURCE)
        self.assertIn("FitPosition(bounds, size", SOURCE)

    def test_muted_icons_share_the_same_center_and_scale(self):
        self.assertIn("Center(SymbolSize), false", LAYOUT)
        self.assertIn("Center(SymbolSize), true", LAYOUT)
        self.assertIn("SymbolGap + SymbolSize", LAYOUT)
        self.assertIn("g.ScaleTransform(SymbolSize / 24f, SymbolSize / 24f)", LAYOUT)


if __name__ == '__main__':
    unittest.main()
