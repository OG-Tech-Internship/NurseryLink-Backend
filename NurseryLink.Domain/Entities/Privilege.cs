namespace NurseryLink.Domain.Entities;

public class Privilege
{
    public int PrivilegeId { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<AccountPrivilege> AccountPrivileges { get; set; } = new List<AccountPrivilege>();
}