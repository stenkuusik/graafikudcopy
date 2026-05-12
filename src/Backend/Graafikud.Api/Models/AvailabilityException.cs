using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models
{
    public class AvailabilityException
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public int EstablishmentId { get; set; }
        public Establishment? Establishment { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsAllDay { get; set; }
        public TimeOnly? StartTime { get; set; } 
        public TimeOnly? EndTime { get; set; }
        public RecurringException Recurring { get; set; }
        public ExceptionStatus Status { get; set; }
        public string? Reason { get; set; }
        public string? ManagerComment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}