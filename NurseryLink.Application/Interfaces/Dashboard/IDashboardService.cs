using NurseryLink.Application.DTOs.Dashboard;

namespace NurseryLink.Application.Interfaces.Dashboard;

public interface IDashboardService
{
    Task<AdminDashboardDto> GetAdminDashboardAsync();

}   