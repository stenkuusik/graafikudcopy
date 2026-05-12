using Graafikud.Api.Models;

namespace Graafikud.Api.Interfaces
{
    public interface IAttendanceRecordRepo
    {
        Task<AttendanceRecord?> GetByIdAsync(int id);
        Task<AttendanceRecord?> GetByShiftIdAsync(int shiftId);
        Task<AttendanceRecord> CreateAsync(AttendanceRecord record);
        Task<AttendanceRecord?> UpdateAsync(int id, AttendanceRecord record);
        Task<AttendanceRecord?> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
