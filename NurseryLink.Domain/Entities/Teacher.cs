namespace NurseryLink.Domain.Entities;

public class Teacher
{
    public int TeacherId { get; set; }
    public int AccountId { get; set; }

    public Account Account { get; set; } = null!;
    public ICollection<Class> Classes { get; set; } = new List<Class>();
}