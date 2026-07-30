using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NurseryLink.Application.Common;
using NurseryLink.Application.DTOs.Admin;
using NurseryLink.Application.Interfaces.Admin;
using NurseryLink.Domain.Constants;
using NurseryLink.Domain.Entities;
using NurseryLink.Infrastructure.Data;
using AdminEntity = NurseryLink.Domain.Entities.Admin;

namespace NurseryLink.Infrastructure.Services.Admin
{
    public class AdminService : IAdminService
    {
        private readonly NurseryLinkDbContext _context;
        private readonly UserManager<Account> _userManager;

        public AdminService(NurseryLinkDbContext context, UserManager<Account> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Task<List<string>> GetAllPrivilegesAsync()
        {
            return _context.Privileges
                .OrderBy(p => p.Name)
                .Select(p => p.Name)
                .ToListAsync();
        }

        public async Task<List<AdminDto>> GetAllAdminsAsync()
        {
            var admins = await _context.Admins
                .Include(a => a.Account)
                .ThenInclude(acc => acc.AccountPrivileges)
                .ThenInclude(ap => ap.Privilege)
                .Include(a => a.CreatedByAdmin)
                .ThenInclude(c => c!.Account)
                .ToListAsync();

            return admins.Select(MapToDto).ToList();
        }

        public async Task<ServiceResult<AdminDto>> CreateAdminAsync(int creatorAccountId, CreateAdminDto dto)
        {
            var creatorAdmin = await _context.Admins
                .Include(a => a.Account)
                .ThenInclude(acc => acc.AccountPrivileges)
                .ThenInclude(ap => ap.Privilege)
                .FirstOrDefaultAsync(a => a.AccountId == creatorAccountId);

            if (creatorAdmin == null)
                return ServiceResult<AdminDto>.Failure("Creating account is not a valid admin");

            var creatorPrivileges = creatorAdmin.Account.AccountPrivileges
                .Select(ap => ap.Privilege.Name)
                .ToHashSet();

            if (!creatorPrivileges.Contains(PrivilegeNames.ManageAdmins))
                return ServiceResult<AdminDto>.Failure("You do not have permission to manage admin accounts");

            var requestedPrivileges = (dto.Privileges ?? new List<string>()).Distinct().ToList();

            var invalidPrivileges = requestedPrivileges.Except(PrivilegeNames.All).ToList();
            if (invalidPrivileges.Any())
                return ServiceResult<AdminDto>.Failure($"Unknown privileges: {string.Join(", ", invalidPrivileges)}");

            var notOwnedPrivileges = requestedPrivileges.Except(creatorPrivileges).ToList();
            if (notOwnedPrivileges.Any())
                return ServiceResult<AdminDto>.Failure(
                    $"You cannot grant privileges you do not hold yourself: {string.Join(", ", notOwnedPrivileges)}");

            var existingUser = await _userManager.FindByNameAsync(dto.UserName);
            if (existingUser != null)
                return ServiceResult<AdminDto>.Failure("User_name already exists");

            var account = new Account
            {
                Name = dto.Name,
                UserName = dto.UserName,
                Email = dto.Email,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await _userManager.CreateAsync(account, dto.Password);
            if (!createResult.Succeeded)
                return ServiceResult<AdminDto>.Failure(createResult.Errors.Select(e => e.Description).ToArray());

            await _userManager.AddToRoleAsync(account, "Admin");

            var newAdmin = new AdminEntity
            {
                AccountId = account.Id,
                CreatedByAdminId = creatorAdmin.AdminId
            };
            _context.Admins.Add(newAdmin);

            if (requestedPrivileges.Any())
            {
                var privilegeEntities = await _context.Privileges
                    .Where(p => requestedPrivileges.Contains(p.Name))
                    .ToListAsync();

                foreach (var privilege in privilegeEntities)
                {
                    _context.AccountPrivileges.Add(new AccountPrivilege
                    {
                        AccountId = account.Id,
                        PrivilegeId = privilege.PrivilegeId
                    });
                }
            }

            await _context.SaveChangesAsync();

            return ServiceResult<AdminDto>.Success(new AdminDto
            {
                AdminId = newAdmin.AdminId,
                AccountId = account.Id,
                Name = account.Name,
                UserName = account.UserName!,
                Email = account.Email!,
                IsActive = account.IsActive,
                CreatedByAdminId = creatorAdmin.AdminId,
                CreatedByAdminName = creatorAdmin.Account.Name,
                Privileges = requestedPrivileges
            });
        }

        private static AdminDto MapToDto(AdminEntity admin)
        {
            return new AdminDto
            {
                AdminId = admin.AdminId,
                AccountId = admin.AccountId,
                Name = admin.Account.Name,
                UserName = admin.Account.UserName!,
                Email = admin.Account.Email!,
                IsActive = admin.Account.IsActive,
                CreatedByAdminId = admin.CreatedByAdminId,
                CreatedByAdminName = admin.CreatedByAdmin?.Account.Name,
                Privileges = admin.Account.AccountPrivileges.Select(ap => ap.Privilege.Name).ToList()
            };
        }
    }
}
