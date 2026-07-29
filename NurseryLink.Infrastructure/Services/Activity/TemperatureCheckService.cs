using Microsoft.EntityFrameworkCore;
using NurseryLink.Application.DTOs.Activity.TemperatureCheck;
using NurseryLink.Application.Interfaces.Activity;
using NurseryLink.Domain.Entities;
using NurseryLink.Domain.Enums;
using NurseryLink.Infrastructure.Data;

namespace NurseryLink.Infrastructure.Services;

public class TemperatureCheckService : ITemperatureCheckService
{
    private const decimal MinRealisticTemp = 30.0m;
    private const decimal MaxRealisticTemp = 45.0m;

    private readonly NurseryLinkDbContext _context;

    public TemperatureCheckService(NurseryLinkDbContext context)
    {
        _context = context;
    }

    public async Task<(bool IsSuccess, string Message, TemperatureCheckResponseDto? Data)> CreateAsync(
        int studentId, int currentAccountId, CreateTemperatureCheckDto dto)
    {
        if (dto.Value < MinRealisticTemp || dto.Value > MaxRealisticTemp)
            return (false, $"Temperature value must be between {MinRealisticTemp}°C and {MaxRealisticTemp}°C", null);

        var student = await _context.Students
            .Include(s => s.Class)
            .FirstOrDefaultAsync(s => s.StudentId == studentId);

        if (student == null)
            return (false, "Student not found", null);

        var teacher = await _context.Teachers
            .FirstOrDefaultAsync(t => t.AccountId == currentAccountId);

        if (teacher == null || student.Class.TeacherId != teacher.TeacherId)
            return (false, "You are not authorized to record temperature for this student", null);

        var activityLog = new ActivityLog
        {
            Type = ActivityLogType.Temperature,
            CreatedAt = DateTime.UtcNow,
            CreatedByAccountId = currentAccountId
        };

        _context.ActivityLogs.Add(activityLog);
        await _context.SaveChangesAsync();

        var temperatureCheck = new TemperatureCheck
        {
            Value = dto.Value,
            Note = dto.Note,
            ActivityLogId = activityLog.ActivityLogId,
            StudentId = studentId
        };

        _context.TemperatureChecks.Add(temperatureCheck);
        await _context.SaveChangesAsync();

        var responseDto = new TemperatureCheckResponseDto
        {
            TemperatureCheckId = temperatureCheck.TemperatureCheckId,
            Value = temperatureCheck.Value,
            Note = temperatureCheck.Note,
            CreatedAt = activityLog.CreatedAt,
            StudentId = temperatureCheck.StudentId
        };

        return (true, "Temperature check recorded successfully", responseDto);
    }

    public async Task<(bool IsSuccess, string Message, List<TemperatureCheckResponseDto>? Data)> GetByStudentIdAsync(
        int studentId, int currentAccountId, IList<string> currentRoles)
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
            return (false, "You are not authorized to view this student's temperature checks", null);

        var logs = await _context.TemperatureChecks
            .Include(t => t.ActivityLog)
            .Where(t => t.StudentId == studentId)
            .OrderByDescending(t => t.ActivityLog.CreatedAt)
            .Select(t => new TemperatureCheckResponseDto
            {
                TemperatureCheckId = t.TemperatureCheckId,
                Value = t.Value,
                Note = t.Note,
                CreatedAt = t.ActivityLog.CreatedAt,
                StudentId = t.StudentId
            })
            .ToListAsync();

        return (true, "Success", logs);
    }
}