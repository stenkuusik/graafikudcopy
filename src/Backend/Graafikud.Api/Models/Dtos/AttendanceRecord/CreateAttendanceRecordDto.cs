using System.ComponentModel.DataAnnotations;
using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models.Dtos.AttendanceRecord
{
    public class CreateAttendanceRecordDto
    {
        [Required]
        public int ShiftId { get; set; }
        [Required]
        public DateTime ClockInTime { get; set; }
        [Required]
        public DateTime ClockOutTime { get; set; }
        public int BreakTimeMinutes { get; set; }
        [Required]
        public ArrivalTime ArrivalTime { get; set; }
    }
}
