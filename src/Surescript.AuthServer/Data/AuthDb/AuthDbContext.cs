using Microsoft.EntityFrameworkCore;
using Surescript.Shared.Extensions;
using Surescript.AuthServer.Models.Auth;

namespace Surescript.AuthServer.Data.AuthDb;

public class AuthDbContext : DbContext
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { }

    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<UserRoleEntity> UserRoles => Set<UserRoleEntity>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // Users
        var u = b.Entity<UserEntity>();
        u.ToTable("Users");
        u.HasKey(x => x.Id);
        u.Property(x => x.Id).HasMaxLength(128);
        u.Property(x => x.FirebaseUid).HasMaxLength(128).IsRequired();
        u.HasIndex(x => x.FirebaseUid).IsUnique();

        u.Property(x => x.Email).HasMaxLength(256);
        u.Property(x => x.EmailNormalized).HasMaxLength(256);
        u.HasIndex(x => x.EmailNormalized);

        u.Property(x => x.DisplayName).HasMaxLength(256);
        u.Property(x => x.ClinicId).HasMaxLength(64);
        u.Property(x => x.OrgId).HasMaxLength(64);

        if (Database.IsSqlServer())
        {
            u.Property(x => x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        }
        else if (Database.IsSqlite())
        {
            // SQLite has CURRENT_TIMESTAMP (UTC) as a built-in
            u.Property(x => x.CreatedAtUtc).HasDefaultValueSql("CURRENT_TIMESTAMP");
        }
        else
        {
            // Fallback: let app set it in code (no DB default)
            u.Property(x => x.CreatedAtUtc);
        }

        u.Property(x => x.IsActive).HasDefaultValue(true);

        // Roles
        var r = b.Entity<UserRoleEntity>();
        r.ToTable("UserRoles");
        r.HasKey(x => x.Id);
        r.Property(x => x.Role).HasMaxLength(64).IsRequired();
        r.Property(x => x.UserId).HasMaxLength(128).IsRequired();
        r.HasIndex(x => new { x.UserId, x.Role }).IsUnique();

        r.HasOne(x => x.User)
            .WithMany(x => x.Roles)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}