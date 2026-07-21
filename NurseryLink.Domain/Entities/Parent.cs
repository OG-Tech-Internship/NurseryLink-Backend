namespace NurseryLink.Domain.Entities;

public class Parent
{
    public int ParentId { get; set; }
    public int AccountId { get; set; }

    public Account Account { get; set; } = null!;
    public ICollection<StudentParent> StudentParents { get; set; } = new List<StudentParent>();
}