using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NurseryLink.Application.Interfaces;
using NurseryLink.Application.Interfaces.Dashboard;

namespace NurseryLink.API.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = "Admin")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAdminDashboard()
    {
        var summary = await _dashboardService.GetAdminDashboardAsync();
        return Ok(summary);
    }
}