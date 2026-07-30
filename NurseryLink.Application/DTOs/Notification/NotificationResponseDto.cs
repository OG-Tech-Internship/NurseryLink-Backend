namespace NurseryLink.Application.DTOs.Notification;

public class NotificationResponseDto
{
    public int NotificationReceiverId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public bool IsHandled { get; set; }
    public DateTime CreatedAt { get; set; }
}