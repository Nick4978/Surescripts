using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Surescript.AuthServer.Data.AuthDb
{
    public class AuthDbContextFactory : IDesignTimeDbContextFactory<AuthDbContext>
    {
        public AuthDbContext CreateDbContext(string[] args)
        {
            // Use the project’s appsettings.json for CLI-based migrations
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var cs = config.GetConnectionString("AuthDatabase")
                     ?? "Server=localhost;Database=SurescriptAuth;Trusted_Connection=True;TrustServerCertificate=True";

            var options = new DbContextOptionsBuilder<AuthDbContext>()
                .UseSqlServer(cs)
                .Options;

            return new AuthDbContext(options);
        }
    }
}