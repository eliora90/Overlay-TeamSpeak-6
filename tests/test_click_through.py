"""Клики не должны активировать окно оверлея: иначе игра теряет фокус и показывает курсор."""
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
NATIVE = (ROOT / "src/TS6Overlay/NativeMethods.cs").read_text(encoding="utf-8")
OVERLAY = (ROOT / "src/TS6Overlay/OverlayForm.cs").read_text(encoding="utf-8")
PROGRAM = (ROOT / "src/TS6Overlay/Program.cs").read_text(encoding="utf-8")


class FocusSafetyTests(unittest.TestCase):
    def test_settings_open_keeps_overlay_interactive(self):
        self.assertIn("settings.Show();", PROGRAM)
        self.assertNotIn(".ShowDialog(", PROGRAM)
        self.assertIn("_overlay.SetSettingsOpen(true)", PROGRAM)
        self.assertIn("_overlay.SetSettingsOpen(false)", PROGRAM)
        self.assertIn("IsMoveMode => _settingsOpen || !_cfg.Locked", OVERLAY)

    def test_drag_captures_mouse_and_persists_on_drop(self):
        self.assertIn("Capture = true", OVERLAY)
        self.assertIn("OnMouseCaptureChanged", OVERLAY)
        self.assertIn("DragFinished?.Invoke()", OVERLAY)
        self.assertIn("_overlay.DragFinished += () => ConfigStore.Save(_cfg)", PROGRAM)
        self.assertIn("IsMoveMode && View.Style.Transparency >= 100", OVERLAY)

    def test_noactivate_flag_is_declared(self):
        self.assertIn("WS_EX_NOACTIVATE = 0x08000000", NATIVE)

    def test_plain_window_never_activates(self):
        plain = NATIVE.split("public static void SetPlainWindow", 1)[1].split("/// <summary>", 1)[0]
        self.assertIn("WS_EX_NOACTIVATE", plain)

    def test_click_through_never_activates(self):
        through = NATIVE.split("public static void SetClickThrough", 1)[1]
        self.assertIn("WS_EX_NOACTIVATE", through)
        self.assertIn("WS_EX_TRANSPARENT", through)

    def test_create_params_survive_handle_recreation(self):
        # Хендл пересоздаётся при смене размера и DPI: стили должны задаваться в CreateParams,
        # иначе режим «клики насквозь» тихо теряется посреди игры.
        self.assertIn("protected override CreateParams CreateParams", OVERLAY)
        params = OVERLAY.split("protected override CreateParams CreateParams", 1)[1].split("protected override", 1)[0]
        self.assertIn("WS_EX_NOACTIVATE", params)
        self.assertIn("WS_EX_TRANSPARENT", params)

    def test_window_shows_without_activation(self):
        self.assertIn("ShowWithoutActivation => true", OVERLAY)

    def test_mouse_activate_is_ignored(self):
        self.assertIn("WM_MOUSEACTIVATE", NATIVE)
        self.assertIn("MA_NOACTIVATE", NATIVE)
        self.assertIn("MA_NOACTIVATE", OVERLAY)


if __name__ == "__main__":
    unittest.main()
