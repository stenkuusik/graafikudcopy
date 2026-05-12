using Graafikud.Api.Models;
using Graafikud.Api.Models.Dtos.AttendanceRecord;

namespace Graafikud.Api.Mappers
{
    public static class AttendanceRecordMappers
    {
        public static AttendanceRecordDto ToAttendanceRecordDto(this AttendanceRecord ar)
        {
            return new AttendanceRecordDto
            {
                Id = ar.Id,
                ShiftId = ar.ShiftId,
                ClockInTime = ar.ClockInTime,
                ClockOutTime = ar.ClockOutTime,
                BreakTimeMinutes = ar.BreakTimeMinutes,
                ArrivalTime = ar.ArrivalTime,
                HourlyRateSnapshot = ar.HourlyRateSnapshot
            };
        }

        public static AttendanceRecord ToAttendanceRecordFromCreate(this CreateAttendanceRecordDto dto)
        {
            return new AttendanceRecord
            {
                ShiftId = dto.ShiftId,
                ClockInTime = dto.ClockInTime,
                ClockOutTime = dto.ClockOutTime,
                BreakTimeMinutes = dto.BreakTimeMinutes,
                ArrivalTime = dto.ArrivalTime
            };
        }

        public static AttendanceRecord ToAttendanceRecordFromUpdate(this UpdateAttendanceRecordDto dto, decimal existingHourlyRate)
        {
            return new AttendanceRecord
            {
                ClockInTime = dto.ClockInTime,
                ClockOutTime = dto.ClockOutTime,
                BreakTimeMinutes = dto.BreakTimeMinutes,
                ArrivalTime = dto.ArrivalTime,
                HourlyRateSnapshot = existingHourlyRate
            };
        }
    }
}
