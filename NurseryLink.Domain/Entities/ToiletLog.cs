using NurseryLink.Domain.Enums;

namespace NurseryLink.Domain.Entities;

public class ToiletLog
{
    public int ToiletLogId { get; set; }
    public ToiletVisitType VisitType { get; set; }
    public string? Note { get; set; }
    public int ActivityLogId { get; set; }
    public int StudentId { get; set; }

    public ActivityLog ActivityLog { get; set; } = null!;
    public Student Student { get; set; } = null!;
}