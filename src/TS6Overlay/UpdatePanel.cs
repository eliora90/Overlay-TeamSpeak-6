using System.ComponentModel;
using System.Diagnostics;
using TS6Core;

namespace TS6Overlay;

internal sealed class UpdatePanel : TableLayoutPanel
{
    private readonly UpdateChecker checker;
    private Lang.Language language = Lang.Find(Lang.Current);
    private readonly Label status = new()
    {
        Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false,
        Margin = new Padding(0, 0, 6, 0)
    };
    private readonly RoundedActionButton action = new()
    {
        Dock = DockStyle.Fill, Margin = new Padding(0, 6, 0, 6), Cursor = Cursors.Hand,
        BackColor = Color.White, ForeColor = SettingsForm.Blue
    };
    private readonly SwitchCheckBox startup = new()
    {
        Dock = DockStyle.Fill, Margin = Padding.Empty, ForeColor = SettingsForm.Ink
    };
    private bool browserError;

    public bool CheckOnStartup { get => startup.Checked; set => startup.Checked = value; }
    public event Action? StartupChanged;

    public UpdatePanel(UpdateChecker checker)
    {
        this.checker = checker;
        Height = 96;
        Padding = new Padding(66, 0, 18, 4);
        ColumnCount = RowCount = 2;
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 224));
        RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(status, 0, 0);
        Controls.Add(action, 1, 0);
        Controls.Add(startup, 0, 1);
        SetColumnSpan(startup, 2);
        startup.CheckedChanged += (_, _) => StartupChanged?.Invoke();
        action.Click += async (_, _) =>
        {
            if (checker.Status != UpdateStatus.Available)
            {
                await checker.CheckAsync();
                return;
            }
            try
            {
                // Только по явному нажатию. URL из ответа API не используем.
                Process.Start(new ProcessStartInfo(UpdateChecker.ReleasesPage) { UseShellExecute = true })?.Dispose();
                browserError = false;
            }
            catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
            {
                browserError = true;
            }
            RefreshStatus();
        };
        checker.Changed += RefreshStatus;
    }

    public void Relabel(Lang.Language selected)
    {
        language = selected;
        startup.Text = language.T("updates.startup");
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        var state = checker.Status;
        string T(string key) => language.T("updates." + key);
        status.Text = state switch
        {
            UpdateStatus.Available when browserError => T("browser"),
            UpdateStatus.Available => string.Format(T("available"), checker.Latest),
            UpdateStatus.Current => T("current"),
            UpdateStatus.Failed => T("failed"),
            UpdateStatus.RateLimited => T("limited"),
            _ => T("source")
        };
        status.ForeColor = state switch
        {
            UpdateStatus.Available when !browserError => SettingsForm.Blue,
            UpdateStatus.Current => Color.FromArgb(21, 112, 78),
            UpdateStatus.Checking or UpdateStatus.Idle => SettingsForm.Ink,
            _ => Color.FromArgb(151, 68, 11)
        };
        action.Text = state switch
        {
            UpdateStatus.Available => T("open"),
            UpdateStatus.Checking => T("checking"),
            UpdateStatus.Failed or UpdateStatus.RateLimited => T("retry"),
            _ => T("check")
        };
        action.Enabled = state != UpdateStatus.Checking;
        action.Primary = state == UpdateStatus.Available;
        action.ForeColor = action.Primary ? Color.White : action.Enabled ? SettingsForm.Blue : Color.Gray;
        action.Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) checker.Changed -= RefreshStatus;
        base.Dispose(disposing);
    }
}
