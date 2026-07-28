using NurseryLink.Application.Common;
using NurseryLink.Application.DTOs.Student;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NurseryLink.Application.Interfaces.Student
{
    public interface IStudentService
    {
        Task<ServiceResult<StudentDto>> CreateAsync(CreateStudentDto request);
        Task<ServiceResult<StudentDto>> UpdateAsync(int studentId, UpdateStudentDto request);
        Task<ServiceResult<StudentDto>> TransferAsync(int studentId, TransferStudentDto request);
        Task<ServiceResult<StudentDto>> GetByIdAsync(int studentId);
        Task<List<StudentDto>> GetAllAsync(int? classId);
    }
}
