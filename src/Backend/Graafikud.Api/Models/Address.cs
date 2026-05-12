namespace Graafikud.Api.Models
{
    public class Address
    {
        public int Id { get; set; }
        public int EstablishmentId { get; set; }
        public Establishment? Establishment { get; set; }
        public string Country { get; set; } = string.Empty;
        public string? State { get; set; }
        public string County { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string HouseNr { get; set; } = string.Empty;
        public string? ApartmentNr { get; set; }
        public string PostalCode { get; set; } = string.Empty;
    }
}