using Graafikud.Api.Models;

namespace Graafikud.Api.Interfaces
{
    public interface IGoogleCalendarService
    {
        Task<string> GetAuthUrlAsync(string userId);
        Task ConnectAsync(string userId, string authCode, CancellationToken cancellationToken = default);
        Task SyncShiftsAsync(string userId, List<Shift> shifts, CancellationToken cancellationToken = default);
        Task DeleteEventAsync(string userId, string calendarEventId, CancellationToken cancellationToken = default);
        Task DisconnectAsync(string userId, CancellationToken cancellationToken = default);
    }
}
