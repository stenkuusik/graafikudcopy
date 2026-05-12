using System.ComponentModel.DataAnnotations;

namespace Graafikud.Api.Models.Dtos.Calendar
{
    public class ConnectCalendarDto
    {
        [Required]
        public string Code { get; set; } = string.Empty;
    }
}
