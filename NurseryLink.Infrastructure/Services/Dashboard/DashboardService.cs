using Microsoft.EntityFrameworkCore;
using NurseryLink.Application.DTOs.Dashboard;
using NurseryLink.Application.Interfaces;
using NurseryLink.Application.Interfaces.Dashboard;
using NurseryLink.Domain.Enums;
using NurseryLink.Infrastructure.Data;

namespace NurseryLink.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private const decimal FeverThreshold = 38.0m;

    private readonly NurseryLinkDbContext _context;

    public DashboardService(NurseryLinkDbContext context)
    {
        _context = context;
    }

    public async Task<AdminDashboardDto> GetAdminDashboardAsync()
    {
        var today = DateTime.UtcNow.Date;

        var totalStudents = await _context.Students.CountAsync(s => s.IsActive);

        var totalTeachers = await _context.Teachers.CountAsync();

        var mealStudentIds = await _context.MealLogs
            .Include(m => m.ActivityLog)
            .Where(m => m.ActivityLog.CreatedAt.Date == today)
            .Select(m => m.StudentId)
            .ToListAsync();

        var toiletStudentIds = await _context.ToiletLogs
            .Include(t => t.ActivityLog)
            .Where(t => t.ActivityLog.CreatedAt.Date == today)
            .Select(t => t.StudentId)
            .ToListAsync();

        var temperatureStudentIds = await _context.TemperatureChecks
            .Include(t => t.ActivityLog)
            .Where(t => t.ActivityLog.CreatedAt.Date == today)
            .Select(t => t.StudentId)
            .ToListAsync();

        var presentToday = mealStudentIds
            .Concat(toiletStudentIds)
            .Concat(temperatureStudentIds)
            .Distinct()
            .Count();

        var feverAlertsToday = await _context.TemperatureChecks
            .Include(t => t.ActivityLog)
            .Where(t => t.ActivityLog.CreatedAt.Date == today && t.Value >= FeverThreshold)
            .Select(t => t.StudentId)
            .Distinct()
            .CountAsync();

        var mealRefusalsToday = await _context.MealLogs
            .Include(m => m.ActivityLog)
            .CountAsync(m => m.ActivityLog.CreatedAt.Date == today && m.EatingStatus == EatingStatus.Refused);

        var totalMealLogs = await _context.MealLogs
            .Include(m => m.ActivityLog)
            .CountAsync(m => m.ActivityLog.CreatedAt.Date == today);
        
        var notificationsSentToday = await _context.Notifications
            .CountAsync(n => n.CreatedAt.Date == today);

        return new AdminDashboardDto
        {
            Date = today,
            TotalStudents = totalStudents,
            TotalTeachers = totalTeachers,
            PresentToday = presentToday,
            FeverAlertsToday = feverAlertsToday,
            MealRefusalsToday = mealRefusalsToday,
            TotalMealLogs = totalMealLogs,
            NotificationsSentToday = notificationsSentToday
        };
    }
}