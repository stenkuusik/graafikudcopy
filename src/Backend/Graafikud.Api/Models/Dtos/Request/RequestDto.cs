using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models.Dtos.Request
{
    public class RequestDto
    {
        public int Id { get; set; }
        public int EstablishmentId { get; set; }
        public int RequesterId { get; set; }
        public RequestType Type { get; set; }
        public RequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public int? ShiftId { get; set; }
        public string? Reason { get; set; }
        public string? ManagerComment { get; set; }
        public DateTime? ProcessedAt { get; set; }
    }
}
