using Microsoft.EntityFrameworkCore;
using NurseryLink.Application.DTOs.MealLog;
using NurseryLink.Application.Interfaces.Activity;
using NurseryLink.Domain.Entities;
using NurseryLink.Domain.Enums;
using NurseryLink.Infrastructure.Data;

namespace NurseryLink.Infrastructure.Services;

public class MealLogService : IMealLogService
{
    private readonly NurseryLinkDbContext _context;

    public MealLogService(NurseryLinkDbContext context)
    {
        _context = context;
    }

    public async Task<(bool IsSuccess, string Message, MealLogResponseDto? Data)> CreateAsync(
        int studentId, int currentAccountId, CreateMealLogDto dto)
    {
        var student = await _context.Students
            .Include(s => s.Class)
            .FirstOrDefaultAsync(s => s.StudentId == studentId);

        if (student == null)
            return (false, "Student not found", null);

        var teacher = await _context.Teachers
            .FirstOrDefaultAsync(t => t.AccountId == currentAccountId);

        if (teacher == null || student.Class.TeacherId != teacher.TeacherId)
            return (false, "You are not authorized to log meals for this student", null);

        var today = DateTime.UtcNow.Date;
        var alreadyLogged = await _context.MealLogs
            .AnyAsync(m => m.StudentId == studentId
                        && m.MealType == dto.MealType
                        && m.ActivityLog.CreatedAt.Date == today);

        if (alreadyLogged)
            return (false, $"{dto.MealType} already logged for this student today", null);

        var activityLog = new ActivityLog
        {
            Type = ActivityLogType.Meal,
            CreatedAt = DateTime.UtcNow,
            CreatedByAccountId = currentAccountId
        };

        _context.ActivityLogs.Add(activityLog);
        await _context.SaveChangesAsync();

        var mealLog = new MealLog
        {
            MealType = dto.MealType,
            EatingStatus = dto.EatingStatus,
            ActivityLogId = activityLog.ActivityLogId,
            StudentId = studentId
        };

        _context.MealLogs.Add(mealLog);
        await _context.SaveChangesAsync();

        var responseDto = new MealLogResponseDto
        {
            MealLogId = mealLog.MealLogId,
            MealType = mealLog.MealType.ToString(),
            EatingStatus = mealLog.EatingStatus.ToString(),
            CreatedAt = activityLog.CreatedAt,
            StudentId = mealLog.StudentId
        };

        return (true, "Meal logged successfully", responseDto);
    }

    public async Task<(bool IsSuccess, string Message, List<MealLogResponseDto>? Data)> GetByStudentIdAsync(
        int studentId, int currentAccountId, IList<string> currentRoles, DateTime? from, DateTime? to)
    {
        var student = await _context.Students
            .Include(s => s.Class)
            .FirstOrDefaultAsync(s => s.StudentId == studentId);

        if (student == null)
            return (false, "Student not found", null);

        var isAuthorized = false;

        if (currentRoles.Contains("Admin"))
        {
            isAuthorized = true;
        }
        else if (currentRoles.Contains("Teacher"))
        {
            var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.AccountId == currentAccountId);
            isAuthorized = teacher != null && student.Class.TeacherId == teacher.TeacherId;
        }
        else if (currentRoles.Contains("Parent"))
        {
            var parent = await _context.Parents.FirstOrDefaultAsync(p => p.AccountId == currentAccountId);
            if (parent != null)
            {
                isAuthorized = await _context.StudentParents
                    .AnyAsync(sp => sp.StudentId == studentId && sp.ParentId == parent.ParentId);
            }
        }

        if (!isAuthorized)
            return (false, "You are not authorized to view this student's meal logs", null);

        var query = _context.MealLogs
            .Include(m => m.ActivityLog)
            .Where(m => m.StudentId == studentId);

        if (from.HasValue)
            query = query.Where(m => m.ActivityLog.CreatedAt >= from.Value);

        if (to.HasValue)
            query = query.Where(m => m.ActivityLog.CreatedAt <= to.Value);

        var logs = await query
            .OrderByDescending(m => m.ActivityLog.CreatedAt)
            .Select(m => new MealLogResponseDto
            {
                MealLogId = m.MealLogId,
                MealType = m.MealType.ToString(),
                EatingStatus = m.EatingStatus.ToString(),
                CreatedAt = m.ActivityLog.CreatedAt,
                StudentId = m.StudentId
            })
            .ToListAsync();

        return (true, "Success", logs);
    }
}