namespace DesignPipelineSystems.Models;

public sealed class User
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string Position { get; set; } = "";
    public UserRole Role { get; set; } = UserRole.Designer;
}