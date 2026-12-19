"""Preflight checks for the settings-card spacing regression."""
from pathlib import Path
import unittest

SOURCE = (Path(__file__).resolve().parents[1] / "src/TS6Overlay/SettingsForm.cs").read_text(encoding="utf-8")
LANG = (Path(__file__).resolve().parents[1] / "src/TS6Core/Lang.cs").read_text(encoding="utf-8")


class SettingsLayoutTests(unittest.TestCase):
    def test_hotkey_label_does_not_repeat_a_stale_default_binding(self):
        self.assertIn('["settings.hotkey"] = "Показать/скрыть:"', LANG)
        self.assertIn('["settings.hotkey"] = "Show/hide hotkey:"', LANG)
        self.assertNotIn('Показать/скрыть (Alt+T):', LANG)

    def test_approved_brand_blue_replaces_old_accent(self):
        self.assertTrue('internal static readonly Color Blue = Color.FromArgb(12, 74, 160);' in SOURCE,
                        'Settings accent should be #0C4AA0')
        self.assertNotIn('Color.FromArgb(19, 108, 231)', SOURCE)
        self.assertTrue('using var background = new SolidBrush(Checked ? SettingsForm.Blue' in SOURCE,
                        'Switches should use the same blue')
        self.assertTrue('using var fill = new SolidBrush(Blue);' in SOURCE,
                        'Section icon tiles should use the approved blue')
        self.assertTrue('using var pen = new Pen(Color.White, 1.7f)' in SOURCE,
                        'White symbols should remain legible on blue tiles')

    def test_compact_pages_and_short_screen_fallback(self):
        self.assertIn('Size = new Size(760, 720);', SOURCE)
        self.assertIn('cards.GroupBy(applicationCards.Contains)', SOURCE)
        self.assertIn('card.Visible = applicationCards.Contains(card) == application;', SOURCE)
        self.assertIn('body.AutoScrollPosition = Point.Empty;', SOURCE)
        self.assertIn('body.AutoScroll = true;', SOURCE)
        self.assertIn('Math.Min(Height, r.Height - 16)', SOURCE)

    def test_reference_uses_airy_light_blue_cards(self):
        self.assertIn('Canvas = Color.FromArgb(239, 247, 255)', SOURCE)
        self.assertIn('body.Padding = new Padding(26, 2, 26, 0)', SOURCE)
        self.assertIn('Margin = new Padding(0, 0, 0, 10)', SOURCE)

    def test_header_shows_application_logo_instead_of_gear(self):
        self.assertIn('using var logo = Icon.ToBitmap();', SOURCE)
        self.assertIn('e.Graphics.DrawImage(logo, new Rectangle(34, 16, 44, 44));', SOURCE)
        self.assertIn('title.Left = 92', SOURCE)
        self.assertIn('subtitle.Left = 94', SOURCE)
        self.assertIn('subtitle.Top = title.Bottom', SOURCE)
        self.assertIn('subtitle.Text = $"v{UpdateChecker.Installed}";', SOURCE)
        self.assertNotIn('TextRenderer.DrawText(e.Graphics, "⚙"', SOURCE)

    def test_behavior_switches_use_an_inset_block(self):
        self.assertIn('var switches = new TableLayoutPanel', SOURCE)
        self.assertIn('Height = 116,', SOURCE)
        self.assertIn('Padding = new Padding(66, 8, 18, 12)', SOURCE)
        self.assertIn('Add(behavior, switches);', SOURCE)
        self.assertNotIn('Add(behavior, box);', SOURCE)

    def test_language_and_actions_remain_visible_on_both_pages(self):
        self.assertIn('header.Controls.Add(language);', SOURCE)
        self.assertIn('footer.Controls.Add(save); footer.Controls.Add(cancel);', SOURCE)
        self.assertIn('footer.Controls.Add(connectionStatus);', SOURCE)
        self.assertIn('CancelButton = cancel;', SOURCE)

    def test_size_and_hotkey_controls_have_individual_rows(self):
        self.assertIn('Add(display, Row("settings.fontsize", fontSize));', SOURCE)
        self.assertIn('Add(display, Row("settings.width", width));', SOURCE)
        self.assertIn('Add(behavior, Row("settings.hotkey", hotkey));', SOURCE)
        self.assertIn('Card("section.updates", application: true)', SOURCE)

    def test_check_on_startup_is_opt_in(self):
        folder = Path(__file__).resolve().parents[1] / "src/TS6Overlay"
        program = (folder / "Program.cs").read_text(encoding="utf-8")
        config = (folder / "Config.cs").read_text(encoding="utf-8")
        self.assertIn("public bool CheckUpdatesOnStartup { get; set; } = false;", config)
        self.assertIn("if (_cfg.CheckUpdatesOnStartup)", program)
        self.assertIn("next.CheckUpdatesOnStartup = updates.CheckOnStartup;", SOURCE)

    def test_live_preview_and_save_without_closing(self):
        self.assertIn("colors.StyleEdited += UpdatePreview;", SOURCE)
        self.assertIn("PreviewChanged?.Invoke(draft);", SOURCE)
        self.assertIn("FormClosed += (_, _) => PreviewChanged?.Invoke(null);", SOURCE)
        save = SOURCE.split("private void Save()", 1)[1].split("internal sealed class PageButton", 1)[0]
        self.assertIn("cfg = next;", save)
        self.assertNotIn("DialogResult =", save)
        self.assertNotIn("Close();", save)

    def test_section_icons_are_centered_in_their_tiles(self):
        self.assertIn('var center = new Point(r.X + r.Width / 2, r.Y + r.Height / 2);', SOURCE)
        self.assertIn('int x1 = center.X', SOURCE)

    def test_action_buttons_draw_rounded_edges_without_jagged_region(self):
        self.assertIn('internal sealed class RoundedActionButton : Button', SOURCE)
        self.assertIn('SmoothingMode = SmoothingMode.AntiAlias', SOURCE)
        self.assertIn('g.FillPath(fill, path);', SOURCE)
        self.assertNotIn('button.Region = new Region(path)', SOURCE)


if __name__ == '__main__':
    unittest.main()
