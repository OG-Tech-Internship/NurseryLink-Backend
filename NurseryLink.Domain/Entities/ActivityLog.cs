using NurseryLink.Domain.Enums;

namespace NurseryLink.Domain.Entities;

public class ActivityLog
{
    public int ActivityLogId { get; set; }
    public ActivityLogType Type { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CreatedByAccountId { get; set; }

    public Account CreatedByAccount { get; set; } = null!;
    public MealLog? MealLog { get; set; }
    public ToiletLog? ToiletLog { get; set; }
    public TemperatureCheck? TemperatureCheck { get; set; }
}