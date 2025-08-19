using Microsoft.EntityFrameworkCore;

namespace Surescript.AuthServer.Data.TokenDb
{
    public class TokenDbContext : DbContext
    {
        public TokenDbContext(DbContextOptions<TokenDbContext> options)
            : base(options) { }

        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RefreshToken>()
                .HasIndex(r => r.UserId)
                .IsUnique(); // One token per user at a time
        }
    }
}
