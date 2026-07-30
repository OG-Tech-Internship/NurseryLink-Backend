using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NurseryLink.Application.Interfaces;

namespace NurseryLink.API.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationInboxService _notificationInboxService;

    public NotificationsController(INotificationInboxService notificationInboxService)
    {
        _notificationInboxService = notificationInboxService;
    }

    private int CurrentAccountId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetNotifications()
    {
        var notifications = await _notificationInboxService.GetByAccountIdAsync(CurrentAccountId);
        return Ok(notifications);
    }

    [HttpPatch("{notificationReceiverId}/read")]
    public async Task<IActionResult> MarkAsRead(int notificationReceiverId)
    {
        var (isSuccess, message) = await _notificationInboxService.MarkAsReadAsync(notificationReceiverId, CurrentAccountId);

        if (!isSuccess)
            return BadRequest(new { message });

        return Ok(new { message });
    }

    [HttpPatch("mark-all-handled")]
    public async Task<IActionResult> MarkAllAsHandled()
    {
        await _notificationInboxService.MarkAllAsHandledAsync(CurrentAccountId);
        return Ok(new { message = "All notifications marked as handled" });
    }

    [HttpGet("unhandled-count")]
    public async Task<IActionResult> GetUnhandledCount()
    {
        var count = await _notificationInboxService.GetUnhandledCountAsync(CurrentAccountId);
        return Ok(new { count });
    }
}