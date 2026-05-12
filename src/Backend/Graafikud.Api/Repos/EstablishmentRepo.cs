using Graafikud.Api.Data;
using Graafikud.Api.Helpers;
using Graafikud.Api.Interfaces;
using Graafikud.Api.Models;
using Graafikud.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Graafikud.Api.Repos
{
    public class EstablishmentRepo(GraafikudDbContext context) : IEstablishmentRepo
    {
        private readonly GraafikudDbContext _context = context;

        public async Task<Establishment> CreateAsync(Establishment establishment)
        {
            await _context.Establishments.AddAsync(establishment);
            await _context.SaveChangesAsync();
            return establishment;
        }

        public async Task<Establishment?> DeleteAsync(int id)
        {
            var establishmentModel = await _context.Establishments.FirstOrDefaultAsync(x => x.Id == id);

            if (establishmentModel == null) return null;

            _context.Establishments.Remove(establishmentModel);
            await _context.SaveChangesAsync();
            return establishmentModel;
        }

        public Task<bool> EstablishmentExists(int id)
        {
            return _context.Establishments.AnyAsync(e => e.Id == id);
        }

        public async Task<List<Establishment>> GetAllAsync(QueryObject query)
        {
            var establishments = _context.Establishments.Include(e => e.Employees).Include(e => e.OperatingHours).AsQueryable();

            var skipNumber = (query.PageNumber - 1) * query.PageSize;

            return await establishments.Skip(skipNumber).Take(query.PageSize).ToListAsync();
        }

        public async Task<Establishment?> GetByIdAsync(int id)
        {
            return await _context.Establishments
                        .Include(e => e.Employees)
                            .ThenInclude(emp => emp.PayrollItems)
                        .Include(e => e.OperatingHours)
                        .Include(e => e.Address)
                        .Include(e => e.Roles)
                        .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Employee?> InviteEmployeeAsync(int establishmentId, Employee newEmployee)
        {
            var establishmentExists = await _context.Establishments.AnyAsync(e => e.Id == establishmentId);
            if (!establishmentExists) return null;

            newEmployee.EstablishmentId = establishmentId;

            var currentYear = DateTime.UtcNow.Year;
            var randomNum = new Random().Next(10000, 99999);
            newEmployee.EmployeeCode = $"EMP-{currentYear}-{randomNum}";

            newEmployee.Status = EmployeeStatus.Invited;

            await _context.Employees.AddAsync(newEmployee);
            await _context.SaveChangesAsync();

            return newEmployee;
        }

        public async Task<Address?> UpdateAddressAsync(int establishmentId, Address address)
        {
            var establishmentExists = await _context.Establishments.AnyAsync(e => e.Id == establishmentId);
            if (!establishmentExists) return null;

            var existingAddress = await _context.Addresses.FirstOrDefaultAsync(a => a.EstablishmentId == establishmentId);

            if (existingAddress != null)
            {
                existingAddress.Country = address.Country;
                existingAddress.State = address.State;
                existingAddress.County = address.County;
                existingAddress.City = address.City;
                existingAddress.Street = address.Street;
                existingAddress.HouseNr = address.HouseNr;
                existingAddress.ApartmentNr = address.ApartmentNr;
                existingAddress.PostalCode = address.PostalCode;
            } 
            else
            {
                address.EstablishmentId = establishmentId;
                await _context.Addresses.AddAsync(address);
            }

            await _context.SaveChangesAsync();
            return existingAddress ?? address;
        }

        public async Task<Establishment?> UpdateGeneralInfoAsync(int id, Establishment establishment)
        {
            var existingEstablishment = await _context.Establishments.FirstOrDefaultAsync(x => x.Id == id);
            if (existingEstablishment == null) return null;

            existingEstablishment.Name = establishment.Name;
            existingEstablishment.Type = establishment.Type;
            existingEstablishment.Description = establishment.Description;
            existingEstablishment.ContactEmail = establishment.ContactEmail;
            existingEstablishment.Phone = establishment.Phone;
            existingEstablishment.TimeZone = establishment.TimeZone;
            existingEstablishment.Currency = establishment.Currency;
            existingEstablishment.PayDay = establishment.PayDay;

            await _context.SaveChangesAsync();
            return existingEstablishment;
        }

        public async Task<List<OperatingHours>?> UpdateOperatingHoursAsync(int establishmentId, List<OperatingHours> operatingHours)
        {
            var establishmentExists = await _context.Establishments.AnyAsync(e => e.Id == establishmentId);
            if (!establishmentExists) return null;

            var existingHours = await _context.OperatingHours.Where(oh => oh.EstablishmentId == establishmentId).ToListAsync();

            _context.OperatingHours.RemoveRange(existingHours);

            foreach(var hour in operatingHours)
            {
                hour.EstablishmentId = establishmentId;
                await _context.OperatingHours.AddAsync(hour);
            }

            await _context.SaveChangesAsync();

            return operatingHours;
        }

        public async Task<List<JobRole>?> UpdateRolesAsync(int establishmentId, List<JobRole> roles)
        {
            var establishmentExists = await _context.Establishments.AnyAsync(e => e.Id == establishmentId);
            if (!establishmentExists) return null;

            var existingRoles = await _context.JobRoles.Where(r => r.EstablishmentId == establishmentId).ToListAsync();
            _context.JobRoles.RemoveRange(existingRoles);

            foreach(var role in roles)
            {
                role.EstablishmentId = establishmentId;
                await _context.JobRoles.AddAsync(role);
            }

            await _context.SaveChangesAsync();
            return roles;
        }

        public async Task<Establishment?> UpdateSchedulingSettingsAsync(int id, Establishment settings)
        {
            var existingEstablishment = await _context.Establishments.FindAsync(id);
            if (existingEstablishment == null) return null;

            existingEstablishment.FreeDaysPickPeriodStart = settings.FreeDaysPickPeriodStart;
            existingEstablishment.FreeDaysPickPeriodEnd = settings.FreeDaysPickPeriodEnd;
            existingEstablishment.MaxFreeDaysPerEmployee = settings.MaxFreeDaysPerEmployee;
            existingEstablishment.MaxDaysOffPerDay = settings.MaxDaysOffPerDay;
            existingEstablishment.AllowAutoSchedules = settings.AllowAutoSchedules;
            existingEstablishment.SchedulePublishMode = settings.SchedulePublishMode;
            existingEstablishment.AutoPublishDeadlineDays = settings.AutoPublishDeadlineDays;
            existingEstablishment.NotifyOnScheduleChange = settings.NotifyOnScheduleChange;
            existingEstablishment.RestDayDeadlineDay = settings.RestDayDeadlineDay;
            existingEstablishment.VacationDeadlineDay = settings.VacationDeadlineDay;
            existingEstablishment.SchedulePublicationDeadlineDay = settings.SchedulePublicationDeadlineDay;
            existingEstablishment.MaxShiftHours = settings.MaxShiftHours;
            existingEstablishment.MinRestBetweenShiftsHours = settings.MinRestBetweenShiftsHours;
            existingEstablishment.MinWeeklyRestHours = settings.MinWeeklyRestHours;
            existingEstablishment.MaxVacationsPerMonth = settings.MaxVacationsPerMonth;
            existingEstablishment.FreeShiftAllocationMode = settings.FreeShiftAllocationMode;
            existingEstablishment.FreeShiftAllocationPercent = settings.FreeShiftAllocationPercent;
            existingEstablishment.FreeShiftAllocationDays = settings.FreeShiftAllocationDays;
            existingEstablishment.VacationCarryOver = settings.VacationCarryOver;

            await _context.SaveChangesAsync();
            return existingEstablishment;
        }

        public async Task<bool> UpdateStatusAsync(int id, EstablishmentStatus status)
        {
            var establishment = await _context.Establishments.FindAsync(id);
            if (establishment == null) return false;

            establishment.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Employee> CreateOwnerAsync(int establishmentId, string appUserId, string firstName, string lastName)
        {
            var year = DateTime.UtcNow.Year;
            var code = $"EMP-{year}-{new Random().Next(10000, 99999)}";

            var employee = new Employee
            {
                EstablishmentId = establishmentId,
                AppUserId = appUserId,
                FirstName = firstName,
                LastName = lastName,
                JobTitle = "Owner",
                EmployeeCode = code,
                Status = EmployeeStatus.Active,
                EmploymentDate = DateTime.UtcNow
            };

            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<List<(Establishment Establishment, int EmployeeId, string JobTitle)>> GetByUserIdAsync(string appUserId)
        {
            var rows = await _context.Employees
                .Where(e => e.AppUserId == appUserId && e.DeletedAt == null)
                .Include(e => e.Establishment)
                    .ThenInclude(est => est!.Address)
                .Where(e => e.Establishment != null)
                .Select(e => new { e.Establishment, e.Id, e.JobTitle })
                .ToListAsync();

            return rows.Select(r => (r.Establishment!, r.Id, r.JobTitle)).ToList();
        }
    }
}