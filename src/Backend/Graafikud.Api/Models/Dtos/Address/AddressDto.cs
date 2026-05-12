namespace Graafikud.Api.Models.Dtos.Address
{
    public class AddressDto
    {
        public int Id { get; set; }
        public string Country { get; set; } = string.Empty;
        public string? State { get; set; }
        public string County { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string HouseNr { get; set; } = string.Empty;
        public string? ApartmentNr { get; set; }
        public string PostalCode { get; set; } = string.Empty;
        public string FullAddress => FormatFullAddress();

        private string FormatFullAddress()
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(Street))
            {
                var streetPart = Street;
                if (!string.IsNullOrWhiteSpace(HouseNr)) streetPart += $" {HouseNr}";
                if (!string.IsNullOrWhiteSpace(ApartmentNr)) streetPart += $"-{ApartmentNr}";
                parts.Add(streetPart);
            }

            if(!string.IsNullOrWhiteSpace(City)) parts.Add(City);
            if(!string.IsNullOrWhiteSpace(Country)) parts.Add(Country);

            return string.Join(", ", parts);
        }
    }
}