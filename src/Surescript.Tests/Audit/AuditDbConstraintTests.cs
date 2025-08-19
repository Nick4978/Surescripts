using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Surescript.AuditWorker.Data;
using Surescript.AuditWorker.Models;
using Surescript.Tests.TestInfra;
using Xunit;

namespace Surescript.Tests.Audit;

public class AuditDbConstraintTests : IClassFixture<SqlServerFixture>
{
    private readonly SqlServerFixture _fx;
    public AuditDbConstraintTests(SqlServerFixture fx) => _fx = fx;

    private AuditDbContext CreateContext()
    {
        var opts = new DbContextOptionsBuilder<AuditDbContext>()
            .UseSqlServer(_fx.ConnectionString)
            .Options;
        var db = new AuditDbContext(opts);
        db.Database.Migrate();
        return db;
    }

    [Fact]
    public async Task Invalid_OutcomeCode_Is_Rejected_By_Check_Constraint()
    {
        await using var db = CreateContext();

        db.AuditLogs.Add(new AuditEventRecord
        {
            TimestampUtc = DateTime.UtcNow,
            Method = "POST",
            Path = "/api/auth/password/login",
            OutcomeCode = "NotARealOutcome",
            Category = "Auth",
            Action = "PasswordLogin"
        });

        Func<Task> act = async () => await db.SaveChangesAsync();
        await act.Should().ThrowAsync<DbUpdateException>();
    }
}