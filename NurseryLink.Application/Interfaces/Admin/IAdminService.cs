using NurseryLink.Application.Common;
using NurseryLink.Application.DTOs.Admin;

namespace NurseryLink.Application.Interfaces.Admin
{
    public interface IAdminService
    {
        Task<List<string>> GetAllPrivilegesAsync();
        Task<List<AdminDto>> GetAllAdminsAsync();
        Task<ServiceResult<AdminDto>> CreateAdminAsync(int creatorAccountId, CreateAdminDto dto);
    }
}
