namespace NurseryLink.Domain.Entities;

public class Student
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime JoinedAt { get; set; } 
    public DateTime? LeftAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int ClassId { get; set; }

    public Class Class { get; set; } = null!;
    public ICollection<StudentParent> StudentParents { get; set; } = new List<StudentParent>();
    public ICollection<MealLog> MealLogs { get; set; } = new List<MealLog>();
    public ICollection<ToiletLog> ToiletLogs { get; set; } = new List<ToiletLog>();
    public ICollection<TemperatureCheck> TemperatureChecks { get; set; } = new List<TemperatureCheck>();
}