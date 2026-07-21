namespace NurseryLink.Domain.Entities;

public class TemperatureCheck
{
    public int TemperatureCheckId { get; set; }
    public decimal Value { get; set; }
    public string? Note { get; set; }
    public int ActivityLogId { get; set; }
    public int StudentId { get; set; }

    public ActivityLog ActivityLog { get; set; } = null!;
    public Student Student { get; set; } = null!;
}