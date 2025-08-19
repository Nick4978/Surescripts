namespace Surescript.AuthServer.Models
{
    public class UserInfo
    {
        public string Id { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Name { get; set; } = default!;

        // Provider-only context
        public string? ClinicId { get; set; }     // clinic/office the user belongs to
        public string? OrgId { get; set; }        // parent organization/tenant (if any)
        public string[] Roles { get; set; } = Array.Empty<string>(); // Physician, Nurse, Admin, etc.
        public bool IsActive { get; set; } = true; // quick on/off switch
    }
}