using Graafikud.Api.Models;

namespace Graafikud.Api.Interfaces
{
    public interface IShiftRepo
    {
        Task<List<Shift>> GetByEstablishmentAsync(int establishmentId, DateTime? from, DateTime? to);
        Task<List<Shift>> GetPublishedByEmployeeIdAsync(int employeeId);
        Task<List<Shift>> GetByAppUserAndEstablishmentAsync(string appUserId, int establishmentId, DateTime? from, DateTime? to);
        Task<List<Shift>> GetShiftsByEmployeeAndDateAsync(int employeeId, DateTime monthStart, DateTime monthEnd);
        Task<Shift?> GetByIdAsync(int id);
        Task<Shift> CreateAsync(Shift shift);
        Task<List<Shift>> CreateBatchAsync(List<Shift> shifts);
        Task<Shift?> UpdateAsync(int id, Shift shift);
        Task<Shift?> PublishAsync(int id);
        Task<Shift?> DeleteAsync(int id);
        Task<int> DeleteDraftsByMonthAsync(int establishmentId, int year, int month);
        Task<Shift?> MarkUpForGrabsAsync(int id);
        Task<Shift?> ClaimShiftAsync(int id, int employeeId);
    }
}
