using NurseryLink.Application.Common;
using NurseryLink.Application.DTOs.Teacher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NurseryLink.Application.Interfaces.Teacher
{
    public interface ITeacherService
    {
        Task<List<TeacherDto>> GetAllTeachersAsync();
        Task<ServiceResult<TeacherDto>> DeActivateAsync(int id);
    }
}
