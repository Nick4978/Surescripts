namespace Surescript.AuthServer.Models.Auth;

public class UserRoleEntity
{
    public long Id { get; set; }
    public string UserId { get; set; } = default!;
    public string Role { get; set; } = default!; // Physician, Nurse, Admin, etc.

    public UserEntity? User { get; set; }
}