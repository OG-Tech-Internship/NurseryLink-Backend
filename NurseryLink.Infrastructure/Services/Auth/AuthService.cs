using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NurseryLink.Application.DTOs.Auth;
using NurseryLink.Application.Interfaces;
using NurseryLink.Domain.Constants;
using NurseryLink.Domain.Entities;
using NurseryLink.Infrastructure.Data;

namespace NurseryLink.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<Account> _userManager;
    private readonly SignInManager<Account> _signInManager;
    private readonly RoleManager<IdentityRole<int>> _roleManager;
    private readonly ITokenService _tokenService;
    private readonly NurseryLinkDbContext _context; 

    public AuthService(
        UserManager<Account> userManager,
        SignInManager<Account> signInManager,
        RoleManager<IdentityRole<int>> roleManager,
        ITokenService tokenService,
        NurseryLinkDbContext context) 
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _tokenService = tokenService;
        _context = context; 
    }

    private static readonly Dictionary<string, string> RequiredPrivilegeByRole = new()
    {
        ["Teacher"] = PrivilegeNames.ManageTeachers,
        ["Parent"] = PrivilegeNames.ManageParents
    };

    public async Task<AuthResponseDto> RegisterAsync(int creatorAccountId, RegisterDto dto)
    {
        var existingUser = await _userManager.FindByNameAsync(dto.UserName);
        if (existingUser != null)
        {
            return new AuthResponseDto { IsSuccess = false, Message = "User_name already exists" };
        }

        if (dto.Role == "Admin")
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "Admin accounts must be created via POST /api/admin so privileges can be assigned"
            };
        }

        var roleExists = await _roleManager.RoleExistsAsync(dto.Role);
        if (!roleExists)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = $"Invalid role: '{dto.Role}' does not exist. Valid roles are: Teacher, Parent"
            };
        }

        if (RequiredPrivilegeByRole.TryGetValue(dto.Role, out var requiredPrivilege))
        {
            var creatorPrivileges = await _context.AccountPrivileges
                .Where(ap => ap.AccountId == creatorAccountId)
                .Select(ap => ap.Privilege.Name)
                .ToListAsync();

            if (!creatorPrivileges.Contains(requiredPrivilege))
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = $"You do not have permission to manage {dto.Role} accounts"
                };
            }
        }

        var account = new Account
        {
            Name = dto.Name,
            UserName = dto.UserName,
            Email = dto.Email,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(account, dto.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return new AuthResponseDto { IsSuccess = false, Message = errors };
        }

        await _userManager.AddToRoleAsync(account, dto.Role);

        switch (dto.Role)
        {
            case "Teacher":
                _context.Teachers.Add(new Teacher { AccountId = account.Id });
                break;

            case "Parent":
                _context.Parents.Add(new Parent { AccountId = account.Id });
                break;
        }

        await _context.SaveChangesAsync();

        var roles = await _userManager.GetRolesAsync(account);
        var (token, expiresAt) = await _tokenService.GenerateTokenAsync(account, roles, Array.Empty<string>());

        return new AuthResponseDto
        {
            IsSuccess = true,
            Message = "Account created successfully",
            Token = token,
            ExpiresAt = expiresAt
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var account = await _userManager.FindByNameAsync(dto.UserName);
        if (account == null)
        {
            return new AuthResponseDto { IsSuccess = false, Message = "invalid username or password" };
        }

        var result = await _signInManager.CheckPasswordSignInAsync(account, dto.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            return new AuthResponseDto { IsSuccess = false, Message = "invalid password" };
        }

        var roles = await _userManager.GetRolesAsync(account);
        var privileges = await _context.AccountPrivileges
            .Where(ap => ap.AccountId == account.Id)
            .Select(ap => ap.Privilege.Name)
            .ToListAsync();
        var (token, expiresAt) = await _tokenService.GenerateTokenAsync(account, roles, privileges);

        return new AuthResponseDto
        {
            IsSuccess = true,
            Message = "login success",
            Token = token,
            ExpiresAt = expiresAt
        };
    }
}