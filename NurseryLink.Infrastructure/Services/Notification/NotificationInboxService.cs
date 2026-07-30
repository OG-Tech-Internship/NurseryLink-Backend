using Microsoft.EntityFrameworkCore;
using NurseryLink.Application.DTOs.Notification;
using NurseryLink.Application.Interfaces;
using NurseryLink.Infrastructure.Data;

namespace NurseryLink.Infrastructure.Services;

public class NotificationInboxService : INotificationInboxService
{
    private readonly NurseryLinkDbContext _context;

    public NotificationInboxService(NurseryLinkDbContext context)
    {
        _context = context;
    }

    public async Task<List<NotificationResponseDto>> GetByAccountIdAsync(int currentAccountId)
    {
        return await _context.NotificationReceivers
            .Include(nr => nr.Notification)
            .Where(nr => nr.ReceiverAccountId == currentAccountId)
            .OrderByDescending(nr => nr.Notification.CreatedAt)
            .Select(nr => new NotificationResponseDto
            {
                NotificationReceiverId = nr.NotificationReceiverId,
                Title = nr.Notification.Title,
                Message = nr.Notification.Message,
                Type = nr.Notification.Type.ToString(),
                IsRead = nr.IsRead,
                IsHandled = nr.IsHandled, 
                CreatedAt = nr.Notification.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<(bool IsSuccess, string Message)> MarkAsReadAsync(int notificationReceiverId, int currentAccountId)
    {
        var receiver = await _context.NotificationReceivers
            .FirstOrDefaultAsync(nr => nr.NotificationReceiverId == notificationReceiverId);

        if (receiver == null)
            return (false, "Notification not found");

        if (receiver.ReceiverAccountId != currentAccountId)
            return (false, "You are not authorized to update this notification");

        receiver.IsRead = true;
        await _context.SaveChangesAsync();

        return (true, "Notification marked as read");
    }

    public async Task MarkAllAsHandledAsync(int currentAccountId)
    {
        var unhandledReceivers = await _context.NotificationReceivers
            .Where(nr => nr.ReceiverAccountId == currentAccountId && !nr.IsHandled)
            .ToListAsync();

        if (!unhandledReceivers.Any())
            return;

        foreach (var receiver in unhandledReceivers)
        {
            receiver.IsHandled = true;
        }

        await _context.SaveChangesAsync();
    }

    public async Task<int> GetUnhandledCountAsync(int currentAccountId)
    {
        return await _context.NotificationReceivers
            .CountAsync(nr => nr.ReceiverAccountId == currentAccountId && !nr.IsHandled);
    }
}