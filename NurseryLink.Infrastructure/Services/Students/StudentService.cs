using Microsoft.EntityFrameworkCore;
using NurseryLink.Application.Common;
using NurseryLink.Application.DTOs.Student;
using NurseryLink.Application.Interfaces.Student;
using NurseryLink.Domain.Entities;
using NurseryLink.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NurseryLink.Infrastructure.Services.Students
{
    public class StudentService : IStudentService
    {
        private readonly NurseryLinkDbContext _context;

        public StudentService(NurseryLinkDbContext Context)
        {
            _context = Context;
        }

        private static StudentDto ToDto(Student entity, string className) => new()
        {
            StudentId = entity.StudentId,
            FullName = entity.FullName,
            DateOfBirth = entity.DateOfBirth,
            StudentCode = entity.StudentCode,
            ClassId = entity.ClassId,
            ClassName = className
        };

        public async Task<ServiceResult<StudentDto>> CreateAsync(CreateStudentDto request)
        {
            var targetClass = await _context.Classes.FirstOrDefaultAsync(c => c.ClassId == request.ClassId);
            if (targetClass == null)
                return ServiceResult<StudentDto>.Failure("Class not found.");

            if (await _context.Students.AnyAsync(s => s.StudentCode == request.StudentCode))
                return ServiceResult<StudentDto>.Failure("Student code is already in use.");

            var student = new Student
            {
                FullName = request.FullName,
                DateOfBirth = request.DateOfBirth,
                StudentCode = request.StudentCode,
                ClassId = request.ClassId,
                JoinedAt = DateTime.UtcNow
            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return ServiceResult<StudentDto>.Success(ToDto(student, targetClass.ClassName));
        }

        public async Task<ServiceResult<StudentDto>> UpdateAsync(int studentId, UpdateStudentDto request)
        {
            var student = await _context.Students.Include(s => s.Class).FirstOrDefaultAsync(s => s.StudentId == studentId);
            if (student == null)
                return ServiceResult<StudentDto>.Failure("Student not found.");

            student.FullName = request.FullName;
            student.DateOfBirth = request.DateOfBirth;
            student.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ServiceResult<StudentDto>.Success(ToDto(student, student.Class.ClassName));
        }

        public async Task<ServiceResult<StudentDto>> TransferAsync(int studentId, TransferStudentDto request)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == studentId);
            if (student == null)
                return ServiceResult<StudentDto>.Failure("Student not found.");

            var targetClass = await _context.Classes.FirstOrDefaultAsync(c => c.ClassId == request.ClassId);
            if (targetClass == null)
                return ServiceResult<StudentDto>.Failure("Class not found.");

            student.ClassId = request.ClassId;
            student.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ServiceResult<StudentDto>.Success(ToDto(student, targetClass.ClassName));
        }

        public async Task<ServiceResult<StudentDto>> GetByIdAsync(int studentId)
        {
            var student = await _context.Students.Include(s => s.Class).FirstOrDefaultAsync(s => s.StudentId == studentId);
            if (student == null)
                return ServiceResult<StudentDto>.Failure("Student not found.");

            return ServiceResult<StudentDto>.Success(ToDto(student, student.Class.ClassName));
        }

        public async Task<List<StudentDto>> GetAllAsync(int? classId)
        {
            var query = _context.Students.Include(s => s.Class).AsQueryable();
            if (classId.HasValue)
                query = query.Where(s => s.ClassId == classId.Value);

            return await query
                .Select(s => new StudentDto
                {
                    StudentId = s.StudentId,
                    FullName = s.FullName,
                    DateOfBirth = s.DateOfBirth,
                    StudentCode = s.StudentCode,
                    ClassId = s.ClassId,
                    ClassName = s.Class.ClassName
                })
                .ToListAsync();
        }
    }
}
