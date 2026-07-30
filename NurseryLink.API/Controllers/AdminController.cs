using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NurseryLink.Application.DTOs.Admin;
using NurseryLink.Application.Interfaces.Admin;
using NurseryLink.Domain.Constants;

namespace NurseryLink.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet]
        [Authorize(Policy = PrivilegeNames.ManageAdmins)]
        public async Task<IActionResult> GetAllAdmins()
        {
            return Ok(await _adminService.GetAllAdminsAsync());
        }

        [HttpGet("privileges")]
        public async Task<IActionResult> GetAllPrivileges()
        {
            return Ok(await _adminService.GetAllPrivilegesAsync());
        }

        [HttpPost]
        [Authorize(Policy = PrivilegeNames.ManageAdmins)]
        public async Task<IActionResult> Create(CreateAdminDto dto)
        {
            var creatorAccountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await _adminService.CreateAdminAsync(creatorAccountId, dto);
            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors });

            return Ok(result.Data);
        }
    }
}
