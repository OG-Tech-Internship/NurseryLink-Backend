using NurseryLink.Domain.Enums;

namespace NurseryLink.Application.Interfaces;

public interface INotificationService
{
    Task NotifyAccountsAsync(
        string title,string message,NotificationType type,IEnumerable<int> receiverAccountIds,int? createdByAccountId);

    Task NotifyStudentParentsAsync(
        int studentId,string title,string message,NotificationType type,int? createdByAccountId);
}