using Frontend.Web.Models;

namespace Frontend.Web.Services.Api;

public interface IAttendanceRecordClient
{
    Task<AttendanceRecordData> CreateAsync(CreateAttendanceRequest request, CancellationToken ct = default);
    Task<AttendanceRecordData> UpdateAsync(int id, UpdateAttendanceRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
