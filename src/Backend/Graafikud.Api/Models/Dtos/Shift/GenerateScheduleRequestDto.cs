using System.ComponentModel.DataAnnotations;

namespace Graafikud.Api.Models.Dtos.Shift;

public sealed class GenerateScheduleRequestDto
{
    [Required]
    public int EstablishmentId { get; init; }

    [Range(2020, 2100)]
    public int Year { get; init; }

    [Range(1, 12)]
    public int Month { get; init; }
}
