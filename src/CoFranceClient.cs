namespace Loupedeck.CoFrancePlugin;

using System.Net.Http.Headers;
using System.Text.Json;

/// <summary>Calls the HTTP API that CoFrance exposes on the local machine.</summary>
public sealed class CoFranceClient
{
    public const String DefaultUrl = "http://127.0.0.1:8080/api/";

    private readonly HttpClient _http;

    public CoFranceClient(String url = DefaultUrl)
    {
        this._http = new HttpClient(new SocketsHttpHandler { UseProxy = false, AllowAutoRedirect = false })
        {
            BaseAddress = new Uri(url),
            Timeout = TimeSpan.FromSeconds(5),
        };
    }

    /// <summary>Runs an action. Returns null if it succeeded, otherwise the reason why it failed.</summary>
    public async Task<String?> PostAsync(String path)
    {
        try
        {
            using var content = new ByteArrayContent([]);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            using var response = await this._http.PostAsync(path, content).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                return $"CoFrance returned {(Int32)response.StatusCode}: {body}";
            }

            return IsRefusal(body) ? $"CoFrance refused: {body}" : null;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return $"CoFrance cannot be reached, is EuroScope running? ({ex.Message})";
        }
    }

    // Without an explicit { "success": false } a 200 OK is a success, whatever its body.
    private static Boolean IsRefusal(String body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            return document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("success", out var success)
                && success.ValueKind == JsonValueKind.False;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
