using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NurseryLink.Application.Interfaces.Student;
using NurseryLink.Application.DTOs.Student;
using NurseryLink.Domain.Constants;

namespace NurseryLink.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = PrivilegeNames.ManageStudents)]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateStudentDto request)
        {
            var result = await _studentService.CreateAsync(request);
            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors });

            return Ok(result.Data);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? classId)
        {
            return Ok(await _studentService.GetAllAsync(classId));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _studentService.GetByIdAsync(id);
            if (!result.Succeeded)
                return NotFound(new { errors = result.Errors });

            return Ok(result.Data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateStudentDto request)
        {
            var result = await _studentService.UpdateAsync(id, request);
            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors });

            return Ok(result.Data);
        }

        [HttpPatch("{id}/transfer")]
        public async Task<IActionResult> Transfer(int id, TransferStudentDto request)
        {
            var result = await _studentService.TransferAsync(id, request);
            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors });

            return Ok(result.Data);
        }
    }
}
