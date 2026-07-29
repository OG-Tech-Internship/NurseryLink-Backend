using NurseryLink.Application.DTOs.MealLog;

namespace NurseryLink.Application.Interfaces.Activity;

public interface IMealLogService
{
    Task<(bool IsSuccess, string Message, MealLogResponseDto? Data)> CreateAsync(int studentId, int currentAccountId, CreateMealLogDto dto);

    Task<(bool IsSuccess, string Message, List<MealLogResponseDto>? Data)> GetByStudentIdAsync(int studentId, int currentAccountId, IList<string> currentRoles, DateTime? from, DateTime? to);
}
