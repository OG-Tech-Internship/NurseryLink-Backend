using NurseryLink.Domain.Entities;

namespace NurseryLink.Application.Interfaces;

public interface ITokenService
{
    Task<(string Token, DateTime ExpiresAt)> GenerateTokenAsync(Account account, IList<string> roles, IList<string> privileges);

}