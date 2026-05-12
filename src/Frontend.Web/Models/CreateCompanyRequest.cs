namespace Frontend.Web.Models
{
    public class CreateCompanyRequest
    {
        // Step 1 - General
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string Currency { get; set; } = "EUR";
        public string Timezone { get; set; } = "Europe/Tallinn";
        public int PayDay { get; set; } = 10;

        // Step 2 - Address
        public string Country { get; set; } = string.Empty;
        public string County { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? State { get; set; }
        public string Street { get; set; } = string.Empty;
        public string HouseNo { get; set; } = string.Empty;
        public string? Apartment { get; set; }
        public string PostalCode { get; set; } = string.Empty;

        // Step 3 - Roles
        public List<string> Roles { get; set; } = [];

        // Step 4 - Hours
        public List<OperatingDayRequest> OperatingDays { get; set; } = [];
    }
}