using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NurseryLink.Application.DTOs.Classes;
using NurseryLink.Application.Interfaces.Classes;
using NurseryLink.Domain.Constants;

namespace NurseryLink.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = PrivilegeNames.ManageStudents)]
    public class ClassController : ControllerBase
    {
        private readonly IClassService _classService;

        public ClassController(IClassService classService)
        {
            _classService = classService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(ClassRequestDto request)
        {
            var result = await _classService.CreateClassAsync(request);
            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors });

            return Ok(result.Data);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _classService.GetAllClassesAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _classService.GetClassByIdAsync(id);
            if (!result.Succeeded)
                return NotFound(new { errors = result.Errors });

            return Ok(result.Data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ClassRequestDto request)
        {
            var result = await _classService.UpdateClassAsync(id, request);
            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors });

            return Ok(result.Data);
        }
    }
}
