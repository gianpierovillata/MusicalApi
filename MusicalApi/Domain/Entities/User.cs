namespace MusicalApi.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } =default!;
    public Role role { get; set; }= Role.User;
}

public enum Role
{
    Admin,
    User,
    Guest
}