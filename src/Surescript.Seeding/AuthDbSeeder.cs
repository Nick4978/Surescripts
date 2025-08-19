using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Surescript.AuthServer.Data.AuthDb;
using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Models.Auth;

namespace Surescript.Seeding;

public static class AuthDbSeeder
{
    public static async Task SeedAsync(IServiceProvider root)
    {
        using var scope = root.CreateScope();
        var sp = scope.ServiceProvider;
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("AuthDbSeeder");

        var cfg = sp.GetRequiredService<IConfiguration>();
        var opt = sp.GetRequiredService<IOptions<SeedingOptions>>().Value;

        var envName = cfg["ASPNETCORE_ENVIRONMENT"] ?? "Production";
        var allowed = (opt.EnvironmentAllowList ?? "Development")
                      .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (!opt.Enabled || !allowed.Contains(envName, StringComparer.OrdinalIgnoreCase))
        {
            logger.LogInformation("Seeding skipped (Enabled={Enabled}, Env={Env})", opt.Enabled, envName);
            return;
        }

        var db = sp.GetRequiredService<AuthDbContext>();
        await db.Database.MigrateAsync();

        var users = sp.GetRequiredService<IUserRepository>();

        // ---- Test fixtures ----
        var seedUsers = new[]
        {
            new
            {
                Id = "firebase:admin-test-uid",
                FirebaseUid = "admin-test-uid",
                Email = "admin@clinic.local",
                DisplayName = "Clinic Admin",
                Roles = new [] { "Admin" },
                ClinicId = "clinic-001",
                OrgId = "org-001",
                Active = true
            },
            new
            {
                Id = "firebase:physician-uid",
                FirebaseUid = "physician-uid",
                Email = "doc1@clinic.local",
                DisplayName = "Dr. Demo",
                Roles = new [] { "Physician" },
                ClinicId = "clinic-001",
                OrgId = "org-001",
                Active = true
            },
            new
            {
                Id = "firebase:nurse-uid",
                FirebaseUid = "nurse-uid",
                Email = "nurse1@clinic.local",
                DisplayName = "Nurse Demo",
                Roles = new [] { "Nurse" },
                ClinicId = "clinic-001",
                OrgId = "org-001",
                Active = true
            }
        };

        foreach (var u in seedUsers)
        {
            var existing = await users.GetByIdAsync(u.Id) ?? await users.GetByFirebaseUidAsync(u.FirebaseUid);
            if (existing is null)
            {
                var entity = new UserEntity
                {
                    Id = u.Id,                     // using FirebaseUid as ID (prefixed for clarity)
                    FirebaseUid = u.FirebaseUid,
                    Email = u.Email,
                    EmailNormalized = u.Email?.Trim().ToLowerInvariant(),
                    DisplayName = u.DisplayName,
                    IsActive = u.Active,
                    ClinicId = u.ClinicId,
                    OrgId = u.OrgId,
                    CreatedAtUtc = DateTime.UtcNow,
                    UpdatedAtUtc = DateTime.UtcNow
                };

                await users.CreateAsync(entity);
                await users.AddRolesAsync(entity.Id, u.Roles);
                await users.UpdateLastSeenAsync(entity.Id, DateTime.UtcNow);

                logger.LogInformation("Seeded user {Email} ({Id}) with roles: {Roles}",
                    entity.Email, entity.Id, string.Join(',', u.Roles));
            }
            else
            {
                // Ensure roles exist even if user already present
                await users.AddRolesAsync(existing.Id, u.Roles);
                logger.LogInformation("User {Email} already exists; ensured roles: {Roles}",
                    existing.Email ?? existing.Id, string.Join(',', u.Roles));
            }
        }

        logger.LogInformation("AuthDb seeding complete.");
    }
}
