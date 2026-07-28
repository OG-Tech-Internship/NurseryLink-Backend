using NurseryLink.Application.Common;
using NurseryLink.Application.DTOs.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NurseryLink.Application.Interfaces.Classes
{
    public interface IClassService
    {
        Task<ServiceResult<ClassDto>> CreateClassAsync(ClassRequestDto request);
        Task<ServiceResult<ClassDto>> UpdateClassAsync(int id, ClassRequestDto request);
        Task<ServiceResult<ClassDto>> GetClassByIdAsync(int id);
        Task<List<ClassDto>> GetAllClassesAsync();
    }
}
