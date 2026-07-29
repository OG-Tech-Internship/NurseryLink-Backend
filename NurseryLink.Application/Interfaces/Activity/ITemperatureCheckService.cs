using NurseryLink.Application.DTOs.Activity.TemperatureCheck;

namespace NurseryLink.Application.Interfaces.Activity;

public interface ITemperatureCheckService
{
    Task<(bool IsSuccess, string Message, TemperatureCheckResponseDto? Data)> CreateAsync(
        int studentId, int currentAccountId, CreateTemperatureCheckDto dto);

    Task<(bool IsSuccess, string Message, List<TemperatureCheckResponseDto>? Data)> GetByStudentIdAsync(
        int studentId, int currentAccountId, IList<string> currentRoles);
}