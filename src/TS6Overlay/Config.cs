using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using TS6Core;

namespace TS6Overlay;

public enum AvatarSide { Left, Right, None }
public enum NameMode { Both, Nick }

/// <summary>Настройки оверлея (json в %LocalAppData%\TS6Overlay\config.json).</summary>
public sealed class AppConfig
{
    public int Port { get; set; } = 5899;
    public bool ShowAll { get; set; } = true;          // true = всех, false = только говорящих
    public string NameMode { get; set; } = "both";      // both | nick
    public string Alignment { get; set; } = "left";      // left | right
    public string AvatarSide { get; set; } = "right";   // left | right | none
    // У старого фона списка были другие настройки. Сохраняем прежний вид капсул при обновлении.
    public OverlayStyle Style { get; set; } = new();
    public bool ClickThrough { get; set; } = true;
    public bool AutoStartWindows { get; set; } = false;
    public bool CheckUpdatesOnStartup { get; set; } = false;
    public bool ShowStatusMessages { get; set; } = true;
    public string Hotkey { get; set; } = "Alt+T";
    public int WindowX { get; set; } = 200;
    public int WindowY { get; set; } = 120;
    public int FontSize { get; set; } = 12;
    public int WindowWidth { get; set; } = 200;
    public string Language { get; set; } = "en";
    public string LanguageBuild { get; set; } = "";
    public int? UiRevision { get; set; } = 3;
    public bool Locked { get; set; } = true;

    public NameMode NameModeEnum => (NameMode)Enum.Parse(typeof(NameMode), NameMode, true);
    public AvatarSide AvatarEnum => (AvatarSide)Enum.Parse(typeof(AvatarSide), AvatarSide, true);

    // Все вложенные значения неизменяемы, в том числе OverlayStyle.
    internal AppConfig Copy() => (AppConfig)MemberwiseClone();
}

public static class ConfigStore
{
    public static readonly string BaseDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TS6Overlay");

    private static string ConfigFile => Path.Combine(BaseDir, "config.json");

    // Идентификатор самой сборки не зависит от имени файла, папки или времени копирования EXE.
    public static AppConfig Load() => LoadFrom(ConfigFile, typeof(AppConfig).Module.ModuleVersionId.ToString("N"));

    internal static AppConfig LoadFrom(string path, string build)
    {
        try
        {
            if (File.Exists(path))
            {
                var json = File.ReadAllText(path);
                var cfg = JsonSerializer.Deserialize<AppConfig>(json) ?? new AppConfig();
                cfg.Style ??= new();
                using var doc = JsonDocument.Parse(json);
                if (!doc.RootElement.TryGetProperty(nameof(AppConfig.UiRevision), out _))
                    cfg.UiRevision = 2;
                bool changed = cfg.LanguageBuild != build;
                if (changed)
                {
                    cfg.Language = "en";
                    cfg.LanguageBuild = build;
                }
                // The earlier nickname-only setting hides TS6 descriptions even when
                // Remote Apps has supplied them. Enable names on this one-time upgrade;
                // users can still select nickname-only again afterwards.
                if (cfg.UiRevision.GetValueOrDefault() < 3)
                {
                    cfg.NameMode = "both";
                    cfg.UiRevision = 3;
                    changed = true;
                }
                if (changed) SaveTo(path, cfg);
                return cfg;
            }
        }
        catch { }
        return new AppConfig { LanguageBuild = build };
    }

    public static bool Save(AppConfig cfg) => SaveTo(ConfigFile, cfg);

    internal static bool SaveTo(string path, AppConfig cfg)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var json = JsonSerializer.Serialize(cfg, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path + ".tmp", json);
            File.Move(path + ".tmp", path, overwrite: true);
            return true;
        }
        catch { return false; }
    }

    // Never reuse a permission on another local port.
    public static IKeyStore CreateKeyStore(int port) =>
        new DiskKeyStore(Path.Combine(BaseDir, $"apikey-{port}.bin"));

    private sealed class DiskKeyStore(string file) : IKeyStore
    {
        public string? Load()
        {
            try
            {
                if (!File.Exists(file)) return null;
                var bytes = ProtectedData.Unprotect(File.ReadAllBytes(file), null, DataProtectionScope.CurrentUser);
                try { return Encoding.UTF8.GetString(bytes); }
                finally { CryptographicOperations.ZeroMemory(bytes); }
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or CryptographicException)
            {
                return null; // Request authorization again if the key cannot be read.
            }
        }

        public void Save(string key)
        {
            var bytes = Encoding.UTF8.GetBytes(key);
            try
            {
                var encrypted = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                File.WriteAllBytes(file + ".tmp", encrypted);
                File.Move(file + ".tmp", file, overwrite: true);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or CryptographicException)
            {
                // Keep the session in memory. Never fall back to plaintext.
            }
            finally { CryptographicOperations.ZeroMemory(bytes); }
        }
    }
}
