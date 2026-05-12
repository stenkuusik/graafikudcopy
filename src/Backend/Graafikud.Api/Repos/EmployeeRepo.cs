using Graafikud.Api.Data;
using Graafikud.Api.Helpers;
using Graafikud.Api.Interfaces;
using Graafikud.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Graafikud.Api.Repos
{
    public class EmployeeRepo(GraafikudDbContext context) : IEmployeeRepo
    {
        private readonly GraafikudDbContext _context = context;

        public async Task<Employee> CreateAsync(Employee employee)
        {
            var currentYear = DateTime.UtcNow.Year;
            var randomNum = new Random().Next(10000, 99999);
            employee.EmployeeCode = $"EMP-{currentYear}-{randomNum}";

            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<Employee?> DeleteAsync(int id)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);
            if (employee == null) return null;

            employee.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return employee;
        }

        public Task<bool> EmployeeExists(int id)
        {
            return _context.Employees.AnyAsync(e => e.Id == id);
        }

        public async Task<List<Employee>> GetAllAsync(QueryObject query)
        {
            var employees = _context.Employees
                .Include(e => e.AppUser)
                .Include(e => e.Establishment)
                .AsQueryable();

            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            return await employees.Skip(skipNumber).Take(query.PageSize).ToListAsync();
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.AppUser)
                .Include(e => e.Establishment)
                .Include(e => e.Roles)
                .Include(e => e.PayrollItems)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Employee?> GetByAppUserIdAsync(string appUserId, int establishmentId)
        {
            return await _context.Employees
                .Include(e => e.PayrollItems)
                .FirstOrDefaultAsync(e => e.AppUserId == appUserId
                                       && e.EstablishmentId == establishmentId
                                       && e.DeletedAt == null);
        }

        public async Task<Employee?> UpdateAsync(int id, Employee employee)
        {
            var existing = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);
            if (existing == null) return null;

            existing.JobTitle = employee.JobTitle;
            existing.Iban = employee.Iban;
            existing.MinHoursPerWeek = employee.MinHoursPerWeek;
            existing.MaxHoursPerWeek = employee.MaxHoursPerWeek;
            existing.EmploymentDate = employee.EmploymentDate;
            existing.TerminationDate = employee.TerminationDate;
            existing.Status = employee.Status;
            existing.VacationDaysAllowedPerYear = employee.VacationDaysAllowedPerYear;
            existing.VacationDaysCarryOver = employee.VacationDaysCarryOver;

            await _context.SaveChangesAsync();
            return existing;
        }
    }
}
