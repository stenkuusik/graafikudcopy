namespace Graafikud.Api.Models.Dtos.Establishment;

public sealed class UserEstablishmentDto
{
    public int Id { get; init; }
    public int EmployeeId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string JobTitle { get; init; } = string.Empty;
    public string? City { get; init; }
    public string Status { get; init; } = string.Empty;
}
