namespace NurseryLink.Application.DTOs.Admin;

public class CreateAdminDto
{
    public string Name { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public List<string> Privileges { get; set; } = new();
}
