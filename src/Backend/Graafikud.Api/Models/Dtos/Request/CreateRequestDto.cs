using System.ComponentModel.DataAnnotations;
using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models.Dtos.Request
{
    public class CreateRequestDto
    {
        [Required]
        public int EstablishmentId { get; set; }
        [Required]
        public int RequesterId { get; set; }
        [Required]
        public RequestType Type { get; set; }
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public int? ShiftId { get; set; }
        public List<int>? TargetEmployeeIds { get; set; }
        [MaxLength(500)]
        public string? Reason { get; set; }
    }
}
