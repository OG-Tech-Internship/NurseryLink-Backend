namespace NurseryLink.Domain.Entities;

public class Class
{
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public int TeacherId { get; set; }

    public Teacher Teacher { get; set; } = null!;
    public ICollection<Student> Students { get; set; } = new List<Student>();
}