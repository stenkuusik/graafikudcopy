using Graafikud.Api.Helpers;
using Graafikud.Api.Models;
using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Interfaces
{
    public interface IEstablishmentRepo
    {
        Task<List<Establishment>> GetAllAsync(QueryObject query);
        Task<Establishment?> GetByIdAsync(int id);
        Task<Establishment> CreateAsync(Establishment establishment);
        Task<Establishment?> DeleteAsync(int id);
        Task<bool> EstablishmentExists(int id); 
        Task<List<OperatingHours>?> UpdateOperatingHoursAsync(int establishmentId, List<OperatingHours> operatingHours);
        Task<Establishment?> UpdateGeneralInfoAsync(int id, Establishment establishment);
        Task<Address?> UpdateAddressAsync(int establishmentId, Address address);
        Task<List<JobRole>?> UpdateRolesAsync(int establishmentId, List<JobRole> roles);
        Task<bool> UpdateStatusAsync(int id, EstablishmentStatus status);
        Task<Establishment?> UpdateSchedulingSettingsAsync(int id, Establishment settings);
        Task<Employee?> InviteEmployeeAsync(int establishmentId, Employee newEmployee);
        Task<Employee> CreateOwnerAsync(int establishmentId, string appUserId, string firstName, string lastName);
        Task<List<(Establishment Establishment, int EmployeeId, string JobTitle)>> GetByUserIdAsync(string appUserId);
    }
}