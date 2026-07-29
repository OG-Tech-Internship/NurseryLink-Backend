using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NurseryLink.Application.DTOs.MealLog;
using NurseryLink.Application.Interfaces.Activity;

namespace NurseryLink.API.Controllers;

[ApiController]
[Route("api/students/{studentId}/meal-logs")]
[Authorize]
public class MealLogsController : ControllerBase
{
    private readonly IMealLogService _mealLogService;

    public MealLogsController(IMealLogService mealLogService)
    {
        _mealLogService = mealLogService;
    }

    private int CurrentAccountId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private IList<string> CurrentRoles =>
        User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

    [HttpPost]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> CreateMealLog(int studentId, [FromBody] CreateMealLogDto dto)
    {
        var (isSuccess, message, data) = await _mealLogService.CreateAsync(studentId, CurrentAccountId, dto);

        if (!isSuccess)
        {
            if (message.Contains("already logged"))
                return Conflict(new { message });

            return BadRequest(new { message });
        }

        return Ok(data);
    }

    [HttpGet]
    public async Task<IActionResult> GetMealLogs(int studentId, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var (isSuccess, message, data) = await _mealLogService.GetByStudentIdAsync(
            studentId, CurrentAccountId, CurrentRoles, from, to);

        if (!isSuccess)
            return Forbid();

        return Ok(data);
    }
}