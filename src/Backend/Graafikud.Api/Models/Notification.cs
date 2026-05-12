using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Message { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public NotificationType Type { get; set; }
        public int SourceEntityId { get; set; }
        public List<AppUserNotification> AppUserNotifications { get; set; } = [];
    }
}