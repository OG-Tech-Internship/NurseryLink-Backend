using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NurseryLink.Application.DTOs.Activity.TemperatureCheck;
using NurseryLink.Application.Interfaces.Activity;

namespace NurseryLink.API.Controllers;

[ApiController]
[Route("api/students/{studentId}/temperature-checks")]
[Authorize]
public class TemperatureChecksController : ControllerBase
{
    private readonly ITemperatureCheckService _temperatureCheckService;

    public TemperatureChecksController(ITemperatureCheckService temperatureCheckService)
    {
        _temperatureCheckService = temperatureCheckService;
    }

    private int CurrentAccountId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private IList<string> CurrentRoles =>
        User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

    [HttpPost]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Create(int studentId, [FromBody] CreateTemperatureCheckDto dto)
    {
        var (isSuccess, message, data) = await _temperatureCheckService.CreateAsync(studentId, CurrentAccountId, dto);

        if (!isSuccess)
            return BadRequest(new { message });

        return Ok(data);
    }

    [HttpGet]
    public async Task<IActionResult> GetForStudent(int studentId)
    {
        var (isSuccess, message, data) = await _temperatureCheckService.GetByStudentIdAsync(
            studentId, CurrentAccountId, CurrentRoles);

        if (!isSuccess)
            return Forbid();

        return Ok(data);
    }
}