using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Surescript.AuthServer.Data;
using Surescript.AuthServer.Data.AuthDb;
using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Models.Auth;
using Surescript.AuthServer.Services;

var builder = Host.CreateApplicationBuilder(args);

// Config (appsettings.json + env)
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile($"appsettings.{builder.Configuration["Environment"] ?? "Development"}.json", optional: true)
    .AddEnvironmentVariables();

var cfg = builder.Configuration;

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(o => { o.SingleLine = true; });

// DbContext (Auth DB only)
var authCs = cfg.GetConnectionString("AuthDatabase")
    ?? throw new InvalidOperationException("ConnectionStrings:AuthDatabase missing.");
builder.Services.AddDbContext<AuthDbContext>(opt => opt.UseSqlServer(authCs));

// Repo
builder.Services.AddScoped<IUserRepository, UserRepositoryService>();

var app = builder.Build();

await using var scope = app.Services.CreateAsyncScope();
var sp = scope.ServiceProvider;
var log = sp.GetRequiredService<ILoggerFactory>().CreateLogger("Seeding");

var enabled = cfg.GetValue("Seed:Enabled", true);
if (!enabled)
{
    log.LogInformation("Seeding disabled. Set Seed:Enabled=true to run.");
    return;
}

// Migrate
var db = sp.GetRequiredService<AuthDbContext>();
log.LogInformation("Applying migrations to Auth DB...");
await db.Database.MigrateAsync();

// Seed data
var users = sp.GetRequiredService<IUserRepository>();
var now = DateTime.UtcNow;

var seedUsers = new[]
{
    new SeedUser("firebase:admin-test-uid", "admin-test-uid", "admin@clinic.local", "Clinic Admin", new[] { "Admin" }, "clinic-001", "org-001"),
    new SeedUser("firebase:physician-uid", "physician-uid", "doc1@clinic.local", "Dr. Demo", new[] { "Physician" }, "clinic-001", "org-001"),
    new SeedUser("firebase:nurse-uid", "nurse-uid", "nurse1@clinic.local", "Nurse Demo", new[] { "Nurse" }, "clinic-001", "org-001"),
};

foreach (var u in seedUsers)
{
    var existing = await users.GetByIdAsync(u.Id) ?? await users.GetByFirebaseUidAsync(u.FirebaseUid);
    if (existing is null)
    {
        var entity = new UserEntity
        {
            Id = u.Id,
            FirebaseUid = u.FirebaseUid,
            Email = u.Email,
            EmailNormalized = u.Email?.Trim().ToLowerInvariant(),
            DisplayName = u.DisplayName,
            IsActive = true,
            ClinicId = u.ClinicId,
            OrgId = u.OrgId,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        await users.CreateAsync(entity);
        await users.AddRolesAsync(entity.Id, u.Roles);
        await users.UpdateLastSeenAsync(entity.Id, now);

        log.LogInformation("Seeded {Email} ({Id}) roles=[{Roles}]",
            entity.Email, entity.Id, string.Join(',', u.Roles));
    }
    else
    {
        await users.AddRolesAsync(existing.Id, u.Roles);
        log.LogInformation("User exists {EmailOrId}; ensured roles=[{Roles}]",
            existing.Email ?? existing.Id, string.Join(',', u.Roles));
    }
}

log.LogInformation("Seeding complete.");
return;

record SeedUser(string Id, string FirebaseUid, string Email, string DisplayName, string[] Roles, string ClinicId, string OrgId);
