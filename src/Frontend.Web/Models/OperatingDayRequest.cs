namespace Frontend.Web.Models
{
    public class OperatingDayRequest
    {
        public string Key { get; set; } = string.Empty;
        public bool Enabled { get; set; }
        public string Open { get; set; } = string.Empty;
        public string Close { get; set; } = string.Empty;
    }
}