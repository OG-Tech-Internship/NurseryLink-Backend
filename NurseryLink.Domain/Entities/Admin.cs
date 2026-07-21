namespace NurseryLink.Domain.Entities;

public class Admin
{
    public int AdminId { get; set; }
    public int AccountId { get; set; }
    public int? CreatedByAdminId { get; set; }

    public Account Account { get; set; } = null!;
    public Admin? CreatedByAdmin { get; set; }
}