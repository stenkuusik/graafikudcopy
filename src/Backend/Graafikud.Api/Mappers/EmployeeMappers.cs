using Graafikud.Api.Models;
using Graafikud.Api.Models.Dtos.Employee;
using Graafikud.Api.Models.Dtos.Invites;

namespace Graafikud.Api.Mappers
{
    public static class EmployeeMappers
    {
        public static EmployeeDto ToEmployeeDto(this Employee e)
        {
            return new EmployeeDto
            {
                Id = e.Id,
                AppUserId = e.AppUserId,
                EstablishmentId = e.EstablishmentId,
                FullName = e.FullName,
                FirstName = e.FirstName,
                LastName = e.LastName,
                InviteEmail = e.InviteEmail,
                EmployeeCode = e.EmployeeCode,
                JobTitle = e.JobTitle,
                Iban = e.Iban,
                MinHoursPerWeek = e.MinHoursPerWeek,
                MaxHoursPerWeek = e.MaxHoursPerWeek,
                EmploymentDate = e.EmploymentDate,
                TerminationDate = e.TerminationDate,
                Status = e.Status,
                VacationDaysAllowedPerYear = e.VacationDaysAllowedPerYear,
                VacationDaysCarryOver = e.VacationDaysCarryOver
            };
        }

        public static Employee ToEmployeeFromCreate(this CreateEmployeeDto dto)
        {
            return new Employee
            {
                EstablishmentId = dto.EstablishmentId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                InviteEmail = dto.InviteEmail,
                JobTitle = dto.JobTitle,
                Iban = dto.Iban ?? string.Empty,
                MinHoursPerWeek = dto.MinHoursPerWeek,
                MaxHoursPerWeek = dto.MaxHoursPerWeek,
                EmploymentDate = dto.EmploymentDate,
                TerminationDate = dto.TerminationDate,
                VacationDaysAllowedPerYear = dto.VacationDaysAllowedPerYear,
                VacationDaysCarryOver = dto.VacationDaysCarryOver
            };
        }

        public static void ApplyUpdate(this Employee existing, UpdateEmployeeDto dto)
        {
            existing.JobTitle = dto.JobTitle;
            existing.Iban = dto.Iban ?? string.Empty;
            existing.MinHoursPerWeek = dto.MinHoursPerWeek;
            existing.MaxHoursPerWeek = dto.MaxHoursPerWeek;
            existing.EmploymentDate = dto.EmploymentDate;
            existing.TerminationDate = dto.TerminationDate;
            existing.Status = dto.Status;
            existing.VacationDaysAllowedPerYear = dto.VacationDaysAllowedPerYear;
            existing.VacationDaysCarryOver = dto.VacationDaysCarryOver;
        }
    }
}
