using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Surescript.AuthServer.Data.TokenDb
{
    public class TokenDbContextFactory : IDesignTimeDbContextFactory<TokenDbContext>
    {
        public TokenDbContext CreateDbContext(string[] args)
        {
            // Use the project’s appsettings.json for CLI-based migrations
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var cs = config.GetConnectionString("TokenDatabase")
                     ?? "Server=localhost;Database=SurescriptTokens;Trusted_Connection=True;TrustServerCertificate=True";

            var options = new DbContextOptionsBuilder<TokenDbContext>()
                .UseSqlServer(cs)
                .Options;

            return new TokenDbContext(options);
        }
    }
}