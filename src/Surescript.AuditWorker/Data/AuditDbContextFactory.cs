using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Surescript.AuditWorker.Data;

namespace Surescript.AuthServer.Data
{
    public class AuditDbContextFactory : IDesignTimeDbContextFactory<AuditDbContext>
    {
        public AuditDbContext CreateDbContext(string[] args)
        {
            // Use the project’s appsettings.json for CLI-based migrations
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var cs = config.GetConnectionString("SqlConnectionString")
                     ?? "Server=localhost;Database=SurescriptAudit;Trusted_Connection=True;TrustServerCertificate=True";

            var options = new DbContextOptionsBuilder<AuditDbContext>()
                .UseSqlServer(cs)
                .Options;

            return new AuditDbContext(options);
        }
    }
}