using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NurseryLink.Application.Interfaces.Teacher;
using NurseryLink.Domain.Constants;

namespace NurseryLink.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = PrivilegeNames.ManageTeachers)]
    public class TeacherControllor : ControllerBase
    {
        private readonly ITeacherService _teacherService;    
        public TeacherControllor(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTeachers()
        {
            return Ok(await _teacherService.GetAllTeachersAsync());
        }

        [HttpGet("{id:int}/deactivate")]
        public async Task<IActionResult> DeActivate(int id)
        {
            var result = await _teacherService.DeActivateAsync(id);

            return result.Succeeded ? Ok(result.Data) : BadRequest(new {Error = result.Errors});
            
        }
    }
}
