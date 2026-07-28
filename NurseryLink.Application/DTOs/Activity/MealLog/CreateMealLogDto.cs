using NurseryLink.Domain.Enums;

namespace NurseryLink.Application.DTOs.MealLog;

public class CreateMealLogDto
{
    public MealType MealType { get; set; }
    public EatingStatus EatingStatus { get; set; }
}