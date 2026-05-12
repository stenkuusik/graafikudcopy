using System.ComponentModel.DataAnnotations;

namespace Graafikud.Api.Models.Dtos.Establishment
{
    public class UpdateEstablishmentRolesDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "Please add at least one role.")]
        public List<string> RoleNames { get; set; } = [];
    }
}