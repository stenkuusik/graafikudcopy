using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models
{
    public class PayrollPeriod
    {
        public int Id { get; set; }
        public int EstablishmentId { get; set; }
        public List<PayrollItems> PayrollItems { get; set; } = [];
        public int PeriodStart { get; set; }
        public int PeriodEnd { get; set; }
        public PayrollPeriodStatus Status { get; set; }
        public DateTime ClosedAt { get; set; }
    }
}