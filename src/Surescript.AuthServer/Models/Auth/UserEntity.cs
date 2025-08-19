namespace Surescript.AuthServer.Models.Auth;

public class UserEntity
{
    // We’ll use FirebaseUid as Id for simplicity (string PK). Swap to GUID if you prefer.
    public string Id { get; set; } = default!;
    public string FirebaseUid { get; set; } = default!;
    public string? Email { get; set; }
    public string? EmailNormalized { get; set; }
    public string? DisplayName { get; set; }
    public bool IsActive { get; set; } = true;

    public string? ClinicId { get; set; }
    public string? OrgId { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public DateTime? LastSeenUtc { get; set; }

    public ICollection<UserRoleEntity> Roles { get; set; } = new List<UserRoleEntity>();
}