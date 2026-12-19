using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TS6Core;

public enum UpdateStatus { Idle, Checking, Current, Available, RateLimited, Failed }

/// <summary>Одна проверка на всё приложение. Состояние меняется в контексте вызывающего UI.</summary>
public sealed class UpdateChecker
{
    private const string Api = "https://api.github.com/repos/eliora90/Overlay-TeamSpeak-6/releases/latest";
    public const string ReleasesPage = "https://github.com/eliora90/Overlay-TeamSpeak-6/releases/latest";
    private static readonly HttpClient Shared = new(new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false
    })
    {
        Timeout = TimeSpan.FromSeconds(8),
        MaxResponseContentBufferSize = 512 * 1024
    };

    private readonly HttpClient client;
    public static Version Installed { get; } = Normalize(typeof(UpdateChecker).Assembly.GetName().Version!);
    public UpdateStatus Status { get; private set; }
    public Version? Latest { get; private set; }
    public event Action? Changed;

    public UpdateChecker(HttpClient? client = null) => this.client = client ?? Shared;

    public async Task CheckAsync()
    {
        if (Status == UpdateStatus.Checking) return;
        Status = UpdateStatus.Checking;
        Latest = null;
        Changed?.Invoke();
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, Api);
            request.Headers.UserAgent.ParseAdd("TS6Overlay");
            request.Headers.Accept.ParseAdd("application/vnd.github+json");
            using var response = await client.SendAsync(request);
            if (response.StatusCode == HttpStatusCode.TooManyRequests ||
                response.StatusCode == HttpStatusCode.Forbidden &&
                (response.Headers.RetryAfter != null ||
                 response.Headers.TryGetValues("X-RateLimit-Remaining", out var left) && left.Contains("0")))
                Status = UpdateStatus.RateLimited;
            else
            {
                response.EnsureSuccessStatusCode();
                var release = JsonSerializer.Deserialize<Release>(await response.Content.ReadAsByteArrayAsync());
                Latest = ReadVersion(release);
                Status = Latest == null ? UpdateStatus.Failed :
                    Latest > Installed ? UpdateStatus.Available : UpdateStatus.Current;
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException or IOException)
        {
            Status = UpdateStatus.Failed;
        }
        Changed?.Invoke();
    }

    private sealed record Release(
        [property: JsonPropertyName("tag_name")] string? Tag,
        [property: JsonPropertyName("draft")] bool? Draft,
        [property: JsonPropertyName("prerelease")] bool? Prerelease);

    private static Version Normalize(Version v) => new(v.Major, v.Minor, Math.Max(0, v.Build));

    private static Version? ReadVersion(Release? release)
    {
        if (release is not { Draft: false, Prerelease: false, Tag: { Length: > 0 and <= 32 } tag }) return null;
        if (tag[0] is 'v' or 'V') tag = tag[1..];
        if (tag.Any(c => c != '.' && !char.IsAsciiDigit(c)) ||
            !Version.TryParse(tag, out var version) || version.Revision >= 0) return null;
        return Normalize(version);
    }
}
