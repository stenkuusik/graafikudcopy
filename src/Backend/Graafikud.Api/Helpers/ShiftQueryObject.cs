using System.ComponentModel.DataAnnotations;

namespace Graafikud.Api.Helpers
{
    public class ShiftQueryObject : QueryObject
    {
        [Required]
        public int EstablishmentId { get; set; }
        public int? EmployeeId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
    }
}
