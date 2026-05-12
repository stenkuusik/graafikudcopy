using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models
{
    public class Request
    {
        public int Id { get; set; }
        public int EstablishmentId { get; set; }
        public Establishment? Establishment { get; set; }
        public int RequesterId { get; set; }
        public Employee? Requester { get; set; }
        public RequestType Type { get; set; }
        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; 

        // Time off/Availability requests
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }

        // Shift swap requests
        public int? ShiftId { get; set; }
        public Shift? Shift { get; set; }
        public List<Employee>? TargetEmployees { get; set; }

        public string? Reason { get; set; }
        public string? ManagerComment { get; set; }
        public int? ProcessedByEmployeeId { get; set; }
        public DateTime? ProcessedAt { get; set; }
    }
}