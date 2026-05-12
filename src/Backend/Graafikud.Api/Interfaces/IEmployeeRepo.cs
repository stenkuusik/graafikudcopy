using Graafikud.Api.Helpers;
using Graafikud.Api.Models;

namespace Graafikud.Api.Interfaces
{
    public interface IEmployeeRepo
    {
        Task<List<Employee>> GetAllAsync(QueryObject query);
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee?> GetByAppUserIdAsync(string appUserId, int establishmentId);
        Task<Employee> CreateAsync(Employee employee);
        Task<Employee?> UpdateAsync(int id, Employee employee);
        Task<Employee?> DeleteAsync(int id);
        Task<bool> EmployeeExists(int id);
    }
}