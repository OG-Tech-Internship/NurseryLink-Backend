namespace NurseryLink.Application.DTOs.Admin;

public class AdminDto
{
    public int AdminId { get; set; }
    public int AccountId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int? CreatedByAdminId { get; set; }
    public string? CreatedByAdminName { get; set; }
    public List<string> Privileges { get; set; } = new();
}
