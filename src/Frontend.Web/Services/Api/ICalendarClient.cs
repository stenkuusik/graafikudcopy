namespace Frontend.Web.Services.Api;

public interface ICalendarClient
{
    Task<bool> GetStatusAsync(CancellationToken ct = default);
    Task<string?> GetAuthUrlAsync(CancellationToken ct = default);
    Task<bool> ConnectAsync(string code, CancellationToken ct = default);
    Task<bool> SyncAsync(CancellationToken ct = default);
    Task<bool> DisconnectAsync(CancellationToken ct = default);
}
