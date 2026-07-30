using NurseryLink.Application.DTOs.Notification;

namespace NurseryLink.Application.Interfaces;

public interface INotificationInboxService
{
    Task<List<NotificationResponseDto>> GetByAccountIdAsync(int currentAccountId);

    Task<(bool IsSuccess, string Message)> MarkAsReadAsync(int notificationReceiverId, int currentAccountId);
    
    Task MarkAllAsHandledAsync(int currentAccountId);
    
    Task<int> GetUnhandledCountAsync(int currentAccountId); 
}