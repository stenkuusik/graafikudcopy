using System.ComponentModel.DataAnnotations;

namespace Graafikud.Api.Models.Dtos.Establishment
{
    public class UpdateEstablishmentAddressDto
    {
        [Required(ErrorMessage = "Country is required")]
        [MaxLength(100)]
        public string Country { get; set; } = string.Empty;
        [Required(ErrorMessage = "County is required")]
        [MaxLength(100)]
        public string County { get; set; } = string.Empty;
        [Required(ErrorMessage = "City is required")]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;
        [MaxLength(100)]
        public string? State { get; set; } = string.Empty;
        [Required(ErrorMessage = "Street is required")]
        [MaxLength(250)]
        public string Street { get; set; } = string.Empty;
        [MaxLength(20)]
        [Required(ErrorMessage = "House number is required")]
        public string HouseNr { get; set; } = string.Empty;
        [MaxLength(20)]
        public string? ApartmentNr{ get; set; }
        [Required(ErrorMessage = "Postal code is required")]
        [MaxLength(20)]
        public string PostalCode { get; set; } = string.Empty;
    }
}