using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NurseryLink.Application.Interfaces;
using NurseryLink.Application.Interfaces.Dashboard;
using NurseryLink.Domain.Constants;

namespace NurseryLink.API.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = "Admin")]
[Authorize(Policy = PrivilegeNames.ViewReports)]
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