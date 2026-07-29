using Microsoft.EntityFrameworkCore;
using NurseryLink.Application.Interfaces;
using NurseryLink.Domain.Entities;
using NurseryLink.Domain.Enums;
using NurseryLink.Infrastructure.Data;

namespace NurseryLink.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly NurseryLinkDbContext _context;

    public NotificationService(NurseryLinkDbContext context)
    {
        _context = context;
    }

    public async Task NotifyAccountsAsync(
        string title, string message, NotificationType type, IEnumerable<int> receiverAccountIds, int? createdByAccountId)
    {
        var accountIds = receiverAccountIds.Distinct().ToList();
        if (!accountIds.Any())
            return;

        var notification = new Notification
        {
            Title = title,
            Message = message,
            Type = type,
            CreatedAt = DateTime.UtcNow,
            CreatedByAccountId = createdByAccountId
        };

        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();

        foreach (var accountId in accountIds)
        {
            _context.NotificationReceivers.Add(new NotificationReceiver
            {
                NotificationId = notification.NotificationId,
                ReceiverAccountId = accountId,
                IsRead = false,
                IsHandled = false,
                IsSent = true
            });
        }

        await _context.SaveChangesAsync();
    }

    public async Task NotifyStudentParentsAsync(
        int studentId, string title, string message, NotificationType type, int? createdByAccountId)
    {
        var parentAccountIds = await _context.StudentParents
            .Where(sp => sp.StudentId == studentId)
            .Join(_context.Parents,
                sp => sp.ParentId,
                p => p.ParentId,
                (sp, p) => p.AccountId)
            .ToListAsync();

        await NotifyAccountsAsync(title, message, type, parentAccountIds, createdByAccountId);
    }
}