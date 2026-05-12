using Graafikud.Api.Models;
using Graafikud.Api.Models.Dtos.Shift;

namespace Graafikud.Api.Mappers
{
    public static class ShiftMappers
    {
        public static ShiftDto ToShiftDto(this Shift s)
        {
            return new ShiftDto
            {
                Id = s.Id,
                EstablishmentId = s.EstablishmentId,
                EmployeeId = s.EmployeeId,
                EmployeeFullName = s.Employee?.FullName,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                UnpaidBreakMinutes = s.UnpaidBreakMinutes,
                ShiftRole = s.ShiftRole,
                Area = s.Area,
                IsPublished = s.IsPublished,
                Status = s.Status,
                ManagerNote = s.ManagerNote,
                EmployeeNote = s.EmployeeNote,
                PayMultiplier = s.PayMultiplier,
                GoogleCalendarEventId = s.GoogleCalendarEventId,
                AttendanceRecord = s.AttendanceRecord?.ToAttendanceRecordDto()
            };
        }

        public static Shift ToShiftFromCreate(this CreateShiftDto dto)
        {
            return new Shift
            {
                EstablishmentId = dto.EstablishmentId,
                EmployeeId = dto.EmployeeId,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                UnpaidBreakMinutes = dto.UnpaidBreakMinutes,
                ShiftRole = dto.ShiftRole,
                Area = dto.Area,
                ManagerNote = dto.ManagerNote,
                PayMultiplier = dto.PayMultiplier
            };
        }

        public static Shift ToShiftFromUpdate(this UpdateShiftDto dto)
        {
            return new Shift
            {
                EmployeeId = dto.EmployeeId,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                UnpaidBreakMinutes = dto.UnpaidBreakMinutes,
                ShiftRole = dto.ShiftRole,
                Area = dto.Area,
                ManagerNote = dto.ManagerNote,
                EmployeeNote = dto.EmployeeNote,
                PayMultiplier = dto.PayMultiplier
            };
        }
    }
}
