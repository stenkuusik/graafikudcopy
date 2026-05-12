using System.ComponentModel.DataAnnotations;
using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models.Dtos.AttendanceRecord
{
    public class UpdateAttendanceRecordDto
    {
        [Required]
        public DateTime ClockInTime { get; set; }
        [Required]
        public DateTime ClockOutTime { get; set; }
        public int BreakTimeMinutes { get; set; }
        [Required]
        public ArrivalTime ArrivalTime { get; set; }
    }
}
