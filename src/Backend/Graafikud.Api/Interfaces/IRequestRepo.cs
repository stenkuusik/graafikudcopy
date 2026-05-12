using Graafikud.Api.Models;

namespace Graafikud.Api.Interfaces
{
    public interface IRequestRepo
    {
        Task<List<Request>> GetByEstablishmentAsync(int establishmentId);
        Task<List<Request>> GetByRequesterAsync(int employeeId);
        Task<Request?> GetByIdAsync(int id);
        Task<Request> CreateAsync(Request request, List<int>? targetEmployeeIds);
        Task<Request?> ApproveAsync(int id, int processedByEmployeeId, string? comment);
        Task<Request?> DeclineAsync(int id, int processedByEmployeeId, string? comment);
        Task<int> CountDaysOffForDateAsync(int establishmentId, DateOnly date);
        Task<List<Request>> GetRequestsByEmployeeAndDateAsync(int employeeId, DateTime from, DateTime to);
    }
}
