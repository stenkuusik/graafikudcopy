using System.Net.Http.Json;

namespace Frontend.Web.Services.Api;

public sealed class HttpCalendarClient : ICalendarClient
{
    private readonly HttpClient _http;

    public HttpCalendarClient(HttpClient http) => _http = http;

    public async Task<bool> GetStatusAsync(CancellationToken ct = default)
    {
        try
        {
            var resp = await _http.GetFromJsonAsync<StatusDto>("api/calendar/status", ct);
            return resp?.Connected ?? false;
        }
        catch { return false; }
    }

    public async Task<string?> GetAuthUrlAsync(CancellationToken ct = default)
    {
        try
        {
            var resp = await _http.GetFromJsonAsync<AuthUrlDto>("api/calendar/auth-url", ct);
            return resp?.Url;
        }
        catch { return null; }
    }

    public async Task<bool> ConnectAsync(string code, CancellationToken ct = default)
    {
        try
        {
            var resp = await _http.PostAsJsonAsync("api/calendar/connect", new { code }, ct);
            return resp.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> SyncAsync(CancellationToken ct = default)
    {
        try
        {
            var resp = await _http.PostAsync("api/calendar/sync", null, ct);
            return resp.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> DisconnectAsync(CancellationToken ct = default)
    {
        try
        {
            var resp = await _http.DeleteAsync("api/calendar/disconnect", ct);
            return resp.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    private sealed class StatusDto
    {
        public bool Connected { get; set; }
    }

    private sealed class AuthUrlDto
    {
        public string? Url { get; set; }
    }
}
