namespace Graafikud.Api.Models
{
    public class AppUserNotification
    {
        public string AppUserId { get; set; } = string.Empty;
        public AppUser? AppUser { get; set; }
        public int NotificationId { get; set; }
        public Notification? Notification { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
    }
}