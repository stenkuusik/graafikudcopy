using System.ComponentModel.DataAnnotations.Schema;

namespace Graafikud.Api.Models;

public class RefreshToken
{
    public int Id { get; set; }
    public string AppUserId { get; set; } = string.Empty;
    public AppUser? AppUser { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? ReplacedByTokenHash { get; set; }
    public string? UserAgent { get; set; }
    public string? IpAddress { get; set; }
    [NotMapped]
    public string RawToken { get; set; } = string.Empty;
}
