using NurseryLink.Domain.Enums;

namespace NurseryLink.Domain.Entities;

public class Notification
{
    public int NotificationId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? CreatedByAccountId { get; set; }

    public Account? CreatedByAccount { get; set; }
    public ICollection<NotificationReceiver> Receivers { get; set; } = new List<NotificationReceiver>();
}