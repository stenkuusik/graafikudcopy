using Graafikud.Api.Models;
using Graafikud.Api.Models.Dtos.Address;
using Graafikud.Api.Models.Dtos.Establishment;
using Graafikud.Api.Models.Dtos.OperatingHours;
using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Mappers
{
    public static class EstablishmentMappers
    {
        public static EstablishmentDto ToEstablishmentDto(this Establishment establishmentModel)
        {
            var mainAddress = establishmentModel.Address;
            return new EstablishmentDto
            {
                Id = establishmentModel.Id,
                Name = establishmentModel.Name,
                Type = establishmentModel.Type,
                Description = establishmentModel.Description,
                ContactEmail = establishmentModel.ContactEmail,
                Phone = establishmentModel.Phone,
                TimeZone = establishmentModel.TimeZone,
                Currency = establishmentModel.Currency,
                PayDay = establishmentModel.PayDay,
                MaxFreeDaysPerEmployee = establishmentModel.MaxFreeDaysPerEmployee,
                MaxDaysOffPerDay = establishmentModel.MaxDaysOffPerDay,
                FreeDaysPickPeriodStart = establishmentModel.FreeDaysPickPeriodStart,
                FreeDaysPickPeriodEnd = establishmentModel.FreeDaysPickPeriodEnd,
                AllowAutoSchedules = establishmentModel.AllowAutoSchedules,
                SchedulePublishMode = establishmentModel.SchedulePublishMode,
                AutoPublishDeadlineDays = establishmentModel.AutoPublishDeadlineDays,
                NotifyOnScheduleChange = establishmentModel.NotifyOnScheduleChange,
                RestDayDeadlineDay = establishmentModel.RestDayDeadlineDay,
                VacationDeadlineDay = establishmentModel.VacationDeadlineDay,
                SchedulePublicationDeadlineDay = establishmentModel.SchedulePublicationDeadlineDay,
                MaxShiftHours = establishmentModel.MaxShiftHours,
                MinRestBetweenShiftsHours = establishmentModel.MinRestBetweenShiftsHours,
                MinWeeklyRestHours = establishmentModel.MinWeeklyRestHours,
                MaxVacationsPerMonth = establishmentModel.MaxVacationsPerMonth,
                FreeShiftAllocationMode = establishmentModel.FreeShiftAllocationMode,
                FreeShiftAllocationPercent = establishmentModel.FreeShiftAllocationPercent,
                FreeShiftAllocationDays = establishmentModel.FreeShiftAllocationDays,
                VacationCarryOver = establishmentModel.VacationCarryOver,

                Status = establishmentModel.Status.ToString(),

                Address = establishmentModel.Address != null ? new AddressDto
                {
                    Id = establishmentModel.Address.Id,
                    Country = establishmentModel.Address.Country,
                    County = establishmentModel.Address.County,
                    City = establishmentModel.Address.City,
                    State = establishmentModel.Address.State,
                    Street = establishmentModel.Address.Street,
                    HouseNr = establishmentModel.Address.HouseNr,
                    ApartmentNr = establishmentModel.Address.ApartmentNr,
                    PostalCode = establishmentModel.Address.PostalCode
                } : null,

                Roles = establishmentModel.Roles?.Select(r => r.Name).ToList() ?? new List<string>(),

                OperatingHours = establishmentModel.OperatingHours?.Select(oh => oh.ToOperatingHoursDto()).ToList() ?? new List<OperatingHoursDto>(),
            };
        }

        public static Establishment ToEstablishmentFromCreate(this CreateEstablishmentGeneralDto dto)
        {
            return new Establishment
            {
                Name = dto.Name,
                Type = dto.Type,
                Description = dto.Description,
                ContactEmail = dto.ContactEmail,
                Phone = dto.Phone,
                TimeZone = dto.TimeZone,
                Currency = dto.Currency,
                PayDay = dto.PayDay,
                Status = EstablishmentStatus.Draft
            };
        }

        public static Address ToAddressFromUpdate(this UpdateEstablishmentAddressDto dto, int establishmentId)
        {
            return new Address
            {
                EstablishmentId = establishmentId,
                Country = dto.Country,
                County = dto.County,
                City = dto.City,
                State = dto.State,
                Street = dto.Street,
                HouseNr = dto.HouseNr,
                ApartmentNr = dto.ApartmentNr,
                PostalCode = dto.PostalCode
            };
        }

        public static List<OperatingHours> ToOperatingHoursFromUpdate(this UpdateEstablishmentOpeningHoursDto dto, int establishmentId)
        {
            return dto.Hours.Select(h => new OperatingHours
            {
                EstablishmentId = establishmentId,
                DayOfWeek = h.DayOfWeek,
                OpeningTime = h.OpeningTime ?? new TimeOnly(0, 0),
                ClosingTime = h.ClosingTime ?? new TimeOnly(0, 0),
                IsClosed = h.IsClosed
            }).ToList();
        }
        
        public static Establishment ToSchedulingSettingsFromUpdate(this UpdateEstablishmentSchecudlingSettingsDto dto, int establishmentId)
        {
            return new Establishment
            {
                Id = establishmentId,
                FreeDaysPickPeriodStart = dto.FreeDaysPickPeriodStart,
                FreeDaysPickPeriodEnd = dto.FreeDaysPickPeriodEnd,
                MaxFreeDaysPerEmployee = dto.MaxFreeDaysPerEmployee,
                MaxDaysOffPerDay = dto.MaxDaysOffPerDay,
                AllowAutoSchedules = dto.AllowAutoSchedules,
                SchedulePublishMode = dto.SchedulePublishMode,
                AutoPublishDeadlineDays = dto.AutoPublishDeadlineDays,
                NotifyOnScheduleChange = dto.NotifyOnScheduleChange,
                RestDayDeadlineDay = dto.RestDayDeadlineDay,
                VacationDeadlineDay = dto.VacationDeadlineDay,
                SchedulePublicationDeadlineDay = dto.SchedulePublicationDeadlineDay,
                MaxShiftHours = dto.MaxShiftHours,
                MinRestBetweenShiftsHours = dto.MinRestBetweenShiftsHours,
                MinWeeklyRestHours = dto.MinWeeklyRestHours,
                MaxVacationsPerMonth = dto.MaxVacationsPerMonth,
                FreeShiftAllocationMode = dto.FreeShiftAllocationMode,
                FreeShiftAllocationPercent = dto.FreeShiftAllocationPercent,
                FreeShiftAllocationDays = dto.FreeShiftAllocationDays,
                VacationCarryOver = dto.VacationCarryOver
            };
        }
    }
}