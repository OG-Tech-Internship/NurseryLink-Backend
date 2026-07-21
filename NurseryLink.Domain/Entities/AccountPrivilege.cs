namespace NurseryLink.Domain.Entities;

public class AccountPrivilege
{
    public int PrivilegeId { get; set; }
    public int AccountId { get; set; }

    public Privilege Privilege { get; set; } = null!;
    public Account Account { get; set; } = null!;
}