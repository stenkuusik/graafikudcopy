using Frontend.Web.Models;

namespace Frontend.Web.Services.Api;

public interface IAdminScheduleClient
{
    Task<AdminScheduleData> GetScheduleAsync(int year, int month, CancellationToken ct = default);
    Task<AdminScheduleData> GenerateScheduleAsync(int year, int month, CancellationToken ct = default);
    Task<AdminScheduleData> PublishScheduleAsync(int scheduleId, CancellationToken ct = default);
    Task<AdminScheduleData> DiscardDraftAsync(int scheduleId, CancellationToken ct = default);
    Task<AdminScheduleData> SaveShiftAsync(int scheduleId, AdminShiftEdit edit, CancellationToken ct = default);
    Task<AdminScheduleData> DeleteShiftAsync(int scheduleId, int shiftId, CancellationToken ct = default);
}
