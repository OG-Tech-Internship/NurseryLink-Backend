using Microsoft.EntityFrameworkCore;
using NurseryLink.Application.Common;
using NurseryLink.Application.DTOs.Classes;
using NurseryLink.Application.Interfaces.Classes;
using NurseryLink.Domain.Entities;
using NurseryLink.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NurseryLink.Infrastructure.Services.Classes
{
    public class ClassService : IClassService
    {
        private readonly NurseryLinkDbContext _context;
        public ClassService(NurseryLinkDbContext context) { _context = context; }

        private static ClassDto ToDto(Class entity, string teacherName, int studentCount) => new()
        {
            ClassId = entity.ClassId,
            ClassName = entity.ClassName,
            TeacherId = entity.TeacherId,
            TeacherName = teacherName,
            StudentCount = studentCount
        };

        public async Task<ServiceResult<ClassDto>> CreateClassAsync(ClassRequestDto request)
        {
            var teacher = await _context.Teachers.Include(t => t.Account).FirstOrDefaultAsync(t => t.TeacherId == request.TeacherId);
            if (teacher == null)
                return ServiceResult<ClassDto>.Failure("Teacher not found.");

            var newClass = new Class
            {
                ClassName = request.ClassName,
                TeacherId = request.TeacherId
            };
            _context.Classes.Add(newClass);
            await _context.SaveChangesAsync();

            return ServiceResult<ClassDto>.Success(ToDto(newClass, teacher.Account.Name, 0));
        }

        public async Task<List<ClassDto>> GetAllClassesAsync()
        {
            return await _context.Classes
            .Include(c => c.Teacher).ThenInclude(t => t.Account)
            .Select(c => new ClassDto
            {
                ClassId = c.ClassId,
                ClassName = c.ClassName,
                TeacherId = c.TeacherId,
                TeacherName = c.Teacher.Account.Name,
                StudentCount = c.Students.Count
            })
            .ToListAsync();
        }

        public async Task<ServiceResult<ClassDto>> GetClassByIdAsync(int id)
        {
            var result = await _context.Classes
            .Include(c => c.Teacher).ThenInclude(t => t.Account)
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.ClassId == id);

            if (result == null)
                return ServiceResult<ClassDto>.Failure("Class not found.");

            return ServiceResult<ClassDto>.Success(ToDto(result, result.Teacher.Account.Name, result.Students.Count));
        }

        public async Task<ServiceResult<ClassDto>> UpdateClassAsync(int id, ClassRequestDto request)
        {
            var existingClass = await _context.Classes.FirstOrDefaultAsync(c => c.ClassId == id);
            if (existingClass == null)
                return ServiceResult<ClassDto>.Failure("Class not found.");

            var teacher = await _context.Teachers.Include(t => t.Account).FirstOrDefaultAsync(t => t.TeacherId == request.TeacherId);
            if (teacher == null)
                return ServiceResult<ClassDto>.Failure("Teacher not found.");

            existingClass.ClassName = request.ClassName;
            existingClass.TeacherId = request.TeacherId;
            await _context.SaveChangesAsync();

            var studentCount = await _context.Students.CountAsync(s => s.ClassId == id);
            return ServiceResult<ClassDto>.Success(ToDto(existingClass, teacher.Account.Name, studentCount));
        }
    }
}
