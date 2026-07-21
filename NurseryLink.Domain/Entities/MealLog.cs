using NurseryLink.Domain.Enums;

namespace NurseryLink.Domain.Entities;

public class MealLog
{
    public int MealLogId { get; set; }
    public MealType MealType { get; set; }
    public EatingStatus EatingStatus { get; set; }
    public int ActivityLogId { get; set; }
    public int StudentId { get; set; }

    public ActivityLog ActivityLog { get; set; } = null!;
    public Student Student { get; set; } = null!;
}