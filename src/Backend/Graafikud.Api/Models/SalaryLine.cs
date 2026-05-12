namespace Graafikud.Api.Models
{
    public class SalaryLine
    {
        public string Label { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Tone { get; set; } = "default";
    }
}