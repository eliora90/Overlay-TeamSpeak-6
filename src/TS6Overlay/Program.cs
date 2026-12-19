using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;
using TS6Core;

namespace TS6Overlay;

internal static class Program
{
    private const int HotkeyId = 1;

    private static AppConfig _cfg = null!;
    private static Ts6Client _core = null!;
    private static OverlayForm _overlay = null!;
    private static NotifyIcon? _tray;
    private static readonly UpdateChecker Updates = new();
    private static ToolStripMenuItem? _updateItem;
    private static bool _hotkeyOk;


    [STAThread]
    private static void Main(string[] args)
    {
        using var mutex = new Mutex(true, "Global\\TS6Overlay.Single");
        if (!mutex.WaitOne(0, false))
        {
            // уже запущена одна копия — просто выходим
            return;
        }

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        _cfg = ConfigStore.Load();
        Lang.Apply(_cfg.Language);
        _core = new Ts6Client(_cfg.Port, ConfigStore.CreateKeyStore(_cfg.Port));

        _overlay = new OverlayForm(_cfg, _core, new AvatarCache(_overlayRedraw));
        _overlay.DragFinished += () => ConfigStore.Save(_cfg);
        _overlay.FormClosed += (_, _) => Application.Exit();
        // The window handle does not exist yet at startup; register only after creation.
        _overlay.HandleCreated += (_, _) => ApplyHotkey();

        BuildTray();
        if (_cfg.CheckUpdatesOnStartup)
            _overlay.Shown += async (_, _) => await Updates.CheckAsync();
        ApplyHotkey();
        ApplyAutostart();

        // The overlay timer owns all Show/Hide calls on the UI thread. Remote Apps
        // callbacks are on a worker and must never manipulate WinForms windows.

        _core.Start();

        if (args.Contains("--settings")) _overlay.Shown += (_, _) => OpenSettings();

        Application.Run(_overlay);

        Cleanup();
    }

    private static void _overlayRedraw() { if (_overlay.IsHandleCreated) _overlay.Redraw(); }


    private static SettingsForm? _settingsForm;

    private static void OpenSettings(bool applicationPage = false)
    {
        // Не открываем второе окно настроек, если уже открыто.
        if (_settingsForm is not null && !_settingsForm.IsDisposed)
        {
            if (!_settingsForm.Visible) _settingsForm.Show();
            if (applicationPage) _settingsForm.ShowApplicationPage();
            _settingsForm.Activate();
            _settingsForm.BringToFront();
            return;
        }
        // A modal dialog disables the layered window, including its drag target.
        var settings = new SettingsForm(_cfg, ApplySettings, Updates, () => _core.State);
        settings.PreviewChanged += _overlay.PreviewSettings;
        _settingsForm = settings;
        if (applicationPage) settings.ShowApplicationPage();
        settings.FormClosed += (_, _) =>
        {
            _settingsForm = null;
            if (!_overlay.IsDisposed) _overlay.SetSettingsOpen(false);
            RefreshMoveItem();
        };
        settings.Show();
        _overlay.SetSettingsOpen(true);
        RefreshMoveItem();
    }

    // Пересборка после сохранения настроек (порт, горячая клавиша, автостарт и т.д.)
    private static bool ApplySettings(AppConfig next)
    {
        if (!ConfigStore.Save(next)) return false;
        _cfg = next;
        _overlay.CommitSettings(next);
        Lang.Apply(_cfg.Language);
        if (_tray?.ContextMenuStrip is { } menu)
        {
            menu.Items[0].Text = Lang.T("tray.settings");
            RefreshMoveItem();
            menu.Items[2].Text = Lang.T("tray.show");
            menu.Items[^1].Text = Lang.T("tray.exit");
            UpdateTrayStatus();
            _tray.Text = Lang.T("tray.tooltip");
        }
        _overlay.ReapplyFlags();
        _overlay.Redraw();
        ApplyHotkey();
        ApplyAutostart();
        // если сменили порт — переподключаемся
        if (_core.Port != _cfg.Port) RestartClient();
        return true;
    }

    private static void RestartClient()
    {
        _core.DisposeAsync().AsTask().GetAwaiter().GetResult();
        _core = new Ts6Client(_cfg.Port, ConfigStore.CreateKeyStore(_cfg.Port));
        _overlay.Reattach(_core);
        _core.Start();
    }

    private static void BuildTray()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add(Lang.T("tray.settings"), null, (_, _) => OpenSettings());
        menu.Items.Add(Lang.T(_overlay.IsMoveMode ? "tray.lock" : "tray.move"), null, (_, _) => ToggleMove());
        menu.Items.Add(Lang.T("tray.show"), null, (_, _) => _overlay.ToggleVisible());
        _updateItem = new ToolStripMenuItem { Visible = false };
        _updateItem.Click += (_, _) => OpenSettings(applicationPage: true);
        menu.Items.Add(_updateItem);
        Updates.Changed += UpdateTrayStatus;
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Lang.T("tray.exit"), null, (_, _) => Application.Exit());

        _tray = new NotifyIcon
        {
            Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath!),
            ContextMenuStrip = menu,
            Text = Lang.T("tray.tooltip"),
            Visible = true
        };
        _tray.DoubleClick += (_, _) => _overlay.ToggleVisible();
    }

    private static void UpdateTrayStatus()
    {
        if (_updateItem == null) return;
        _updateItem.Visible = Updates.Status == UpdateStatus.Available;
        _updateItem.Text = string.Format(Lang.T("updates.available"), Updates.Latest);
    }

    private static void ToggleMove()
    {
        _overlay.SetMoveMode(!_overlay.IsMoveMode);
        RefreshMoveItem();
    }

    private static void RefreshMoveItem()
    {
        if (_tray?.ContextMenuStrip is { } menu)
        {
            menu.Items[1].Enabled = _settingsForm == null;
            menu.Items[1].Text = Lang.T(_overlay.IsMoveMode ? "tray.lock" : "tray.move");
        }
    }


    private static void ApplyHotkey()
    {
        if (_overlay.IsHandleCreated && _hotkeyOk)
            NativeMethods.UnregisterHotKey(_overlay.Handle, HotkeyId);
        _hotkeyOk = false;

        var parts = _cfg.Hotkey.Split('+', StringSplitOptions.TrimEntries);
        if (parts.Length == 0) return;
        uint mods = 0;
        uint vk = 0;
        foreach (var p in parts)
        {
            var pc = p.ToLowerInvariant();
            if (pc == "ctrl") mods |= 0x0002;
            else if (pc == "alt") mods |= 0x0001;
            else if (pc == "shift") mods |= 0x0004;
            else if (pc == "win") mods |= 0x0008;
            else if (pc.Length == 1) vk = (uint)char.ToUpperInvariant(pc[0]);
        }
        if (vk == 0 || !_overlay.IsHandleCreated) return;
        _hotkeyOk = NativeMethods.RegisterHotKey(_overlay.Handle, HotkeyId, mods, vk);
    }

    private static void ApplyAutostart()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true);
            string exe = Environment.ProcessPath ?? Path.Combine(AppContext.BaseDirectory, "TS6Overlay.exe");
            if (_cfg.AutoStartWindows && key is not null) key.SetValue("TS6Overlay", $"\"{exe}\"");
            else if (key is not null) key.DeleteValue("TS6Overlay", false);
        }
        catch { }
    }

    private static void Cleanup()
    {
        if (_overlay.IsHandleCreated && _hotkeyOk)
            NativeMethods.UnregisterHotKey(_overlay.Handle, HotkeyId);
        Updates.Changed -= UpdateTrayStatus;
        _tray?.Dispose();
        _core.DisposeAsync().AsTask().GetAwaiter().GetResult();
    }
}
