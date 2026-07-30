using NurseryLink.Application.DTOs.Auth;

namespace NurseryLink.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(int creatorAccountId, RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}