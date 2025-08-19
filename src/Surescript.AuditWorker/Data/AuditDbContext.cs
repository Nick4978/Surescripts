using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Surescript.AuditWorker.Models;
using System.Text.Json;
using Surescript.Shared.Extensions;

namespace Surescript.AuditWorker.Data
{
    /// <summary>
    /// Represents the Entity Framework database context for audit logging.
    /// Provides access to audit log event records stored in the database.
    /// </summary>
    public sealed class AuditDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AuditDbContext"/> class.
        /// </summary>
        /// <param name="options">The database context options.</param>
        public AuditDbContext(DbContextOptions<AuditDbContext> options) : base(options) { }

        /// <summary>
        /// Gets the database set of audit log records.
        /// </summary>
        public DbSet<AuditEventRecord> AuditLogs => Set<AuditEventRecord>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            var jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

            // Converter: Dictionary <-> JSON (nvarchar(max))
            var dictConverter = new ValueConverter<Dictionary<string, string>?, string?>(
                to => to == null ? null : JsonSerializer.Serialize(to, jsonOptions),
                from => string.IsNullOrWhiteSpace(from) ? null : JsonSerializer.Deserialize<Dictionary<string, string>>(from, jsonOptions)
            );

            // Comparer: ensures EF detects changes to the dictionary (important!)
            var dictComparer = new ValueComparer<Dictionary<string, string>?>(
                (l, r) => JsonSerializer.Serialize(l, jsonOptions) == JsonSerializer.Serialize(r, jsonOptions),
                v => v == null ? 0 : JsonSerializer.Serialize(v, jsonOptions).GetHashCode(),
                v => v == null ? null : JsonSerializer.Deserialize<Dictionary<string, string>>(JsonSerializer.Serialize(v, jsonOptions), jsonOptions)
            );

            var e = b.Entity<AuditEventRecord>();
            e.ToTable("AuditLog");

            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedOnAdd();

            // Column sizing
            e.Property(x => x.UserName).HasMaxLength(200);
            e.Property(x => x.Method).HasMaxLength(20).IsRequired();
            e.Property(x => x.Path).HasMaxLength(2048).IsRequired();
            e.Property(x => x.IpAddress).HasMaxLength(100);
            e.Property(x => x.UserAgent).HasMaxLength(1024);

            e.Property(x => x.OutcomeCode).HasMaxLength(20);
            e.Property(x => x.FailureReason).HasMaxLength(200);

            e.Property(x => x.Category).HasMaxLength(50);
            e.Property(x => x.Action).HasMaxLength(100);
            e.Property(x => x.Provider).HasMaxLength(100);

            e.Property(x => x.TokenType).HasMaxLength(50);
            // TokenExpiresAtUtc is DateTime? – no special config

            e.Property(x => x.CorrelationId).HasMaxLength(100);


            // Meta as JSON string with comparer
            var metaProp = e.Property(x => x.Meta);
            metaProp.HasConversion(dictConverter);
            metaProp.Metadata.SetValueComparer(dictComparer);

            // RawJson is a big string; no need to force type on SQLite
            // Only apply SQL Server-specific facets when actually using SQL Server
            if (Database.IsSqlServer())
            {
                metaProp.HasColumnType("nvarchar(max)");
                e.Property(x => x.RawJson).HasColumnType("nvarchar(max)");

                // Computed date key (persisted) for partition/index in SQL Server
                e.Property<DateTime>("DateKeyUtc")
                    .HasComputedColumnSql("CONVERT(date, [TimestampUtc]) PERSISTED");

                // Check constraint syntax (SQL Server)
                e.ToTable(tb => tb.HasCheckConstraint(
                    "CK_AuditLog_OutcomeCode",
                    "[OutcomeCode] IS NULL OR [OutcomeCode] IN ('Success','Failure')"
                ));
            }
            else if (Database.IsSqlite())
            {
                // Let SQLite pick TEXT for big strings (no nvarchar(max))
                // RawJson/Meta stay as default TEXT via converter above

                // Computed date key for SQLite (no PERSISTED, different function)
                e.Property<string>("DateKeyUtc")
                    .HasComputedColumnSql("date([TimestampUtc])", stored: false);

                // Check constraint syntax (SQLite)
                e.ToTable(tb => tb.HasCheckConstraint(
                    "CK_AuditLog_OutcomeCode",
                    "OutcomeCode IS NULL OR OutcomeCode IN ('Success','Failure')"
                ));
            }

            
            // Indexes
            e.HasIndex(x => x.TimestampUtc);
            e.HasIndex("DateKeyUtc");
            e.HasIndex(x => x.UserName);
            e.HasIndex(x => new { x.Category, x.Action });
            e.HasIndex(x => x.CorrelationId);
            e.ToTable(tb => tb.HasCheckConstraint(
                "CK_AuditLog_OutcomeCode",
                "[OutcomeCode] IS NULL OR [OutcomeCode] IN ('Success','Failure')"
            ));
        }
    }
}
