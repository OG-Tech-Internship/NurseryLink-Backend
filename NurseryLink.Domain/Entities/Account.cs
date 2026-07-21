using Microsoft.AspNetCore.Identity;

namespace NurseryLink.Domain.Entities;

public class Account : IdentityUser<int>
{
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Admin? Admin { get; set; }
    public Teacher? Teacher { get; set; }
    public Parent? Parent { get; set; }
    public ICollection<Notification> CreatedNotifications { get; set; } = new List<Notification>();
    public ICollection<NotificationReceiver> ReceivedNotifications { get; set; } = new List<NotificationReceiver>();
    public ICollection<ActivityLog> CreatedActivityLogs { get; set; } = new List<ActivityLog>();
    public ICollection<AccountPrivilege> AccountPrivileges { get; set; } = new List<AccountPrivilege>();
}