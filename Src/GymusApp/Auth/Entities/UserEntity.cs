using gymus_server.Shared.Enums;

namespace gymus_server.GymusApp.Auth.Models;

public class UserEntity
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string Role { get; set; } = nameof(Roles.Owner);
    public DateTime? CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; } = DateTime.Now;
}