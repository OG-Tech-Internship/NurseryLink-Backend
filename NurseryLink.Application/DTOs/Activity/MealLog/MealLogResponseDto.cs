namespace NurseryLink.Application.DTOs.MealLog;

public class MealLogResponseDto
{
    public int MealLogId { get; set; }
    public string MealType { get; set; } = string.Empty;
    public string EatingStatus { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int StudentId { get; set; }
}