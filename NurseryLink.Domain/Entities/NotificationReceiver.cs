namespace NurseryLink.Domain.Entities;

public class NotificationReceiver
{
    public int NotificationReceiverId { get; set; }
    public bool IsRead { get; set; }
    public bool IsHandled { get; set; }
    public bool IsSent { get; set; }
    public int NotificationId { get; set; }
    public int ReceiverAccountId { get; set; }

    public Notification Notification { get; set; } = null!;
    public Account ReceiverAccount { get; set; } = null!;
}