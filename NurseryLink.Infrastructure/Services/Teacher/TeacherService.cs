using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NurseryLink.Application.Common;
using NurseryLink.Application.DTOs.Teacher;
using NurseryLink.Application.Interfaces.Teacher;
using NurseryLink.Domain.Entities;
using NurseryLink.Infrastructure.Data;
namespace NurseryLink.Infrastructure.Services
{
   
    internal class TeacherService: ITeacherService
    {
        private readonly NurseryLinkDbContext _context;
        private readonly UserManager<Account> _userManager;
        public TeacherService(NurseryLinkDbContext context, UserManager<Account> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<ServiceResult<TeacherDto>> DeActivateAsync(int id)
        {
            var teacher = await _context.Teachers.Include(t => t.Account).FirstOrDefaultAsync(t => t.TeacherId == id);

            if (teacher == null)
                return ServiceResult<TeacherDto>.Failure("Teacher not found");

            teacher.Account.IsActive = false;
            teacher.Account.UpdatedAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(teacher.Account);

            return ServiceResult<TeacherDto>.Success(new TeacherDto {
            FullName = teacher.Account.Name,
            Username = teacher.Account.UserName!,
            IsActive = teacher.Account.IsActive,
            TeacherId = teacher.TeacherId,
            AccountId = teacher.AccountId
            });
        }
        public async Task<List<TeacherDto>> GetAllTeachersAsync()
        {
            return await _context.Teachers
                .Include(t => t.Account)
                .Select(t => new TeacherDto
                {
                    TeacherId = t.TeacherId,
                    AccountId = t.AccountId,
                    FullName = t.Account.Name,
                    Username=t.Account.UserName!,
                    IsActive = t.Account.IsActive
                })
                .ToListAsync();
        }

    }
}
