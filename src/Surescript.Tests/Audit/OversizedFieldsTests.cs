using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Surescript.AuditWorker.Data;
using Surescript.AuditWorker.Models;
using Surescript.Tests.TestInfra;
using Xunit;

namespace Surescript.Tests.Audit;

public class OversizedFieldsTests : IClassFixture<SqlServerFixture>
{
    private readonly SqlServerFixture _fx;
    public OversizedFieldsTests(SqlServerFixture fx) => _fx = fx;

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
    public async Task Too_Long_UserAgent_Should_Cause_DbUpdateException()
    {
        await using var db = CreateContext();

        var ua = new string('A', 2000); // exceeds HasMaxLength(1024)
        db.AuditLogs.Add(new AuditEventRecord
        {
            TimestampUtc = DateTime.UtcNow,
            Method = "GET",
            Path = "/p",
            UserAgent = ua
        });

        Func<Task> act = async () => await db.SaveChangesAsync();
        await act.Should().ThrowAsync<DbUpdateException>();
    }

    [Fact]
    public async Task Too_Long_Path_Should_Cause_DbUpdateException()
    {
        await using var db = CreateContext();

        var path = "/" + new string('x', 3000); // exceeds HasMaxLength(2048)
        db.AuditLogs.Add(new AuditEventRecord
        {
            TimestampUtc = DateTime.UtcNow,
            Method = "GET",
            Path = path
        });

        Func<Task> act = async () => await db.SaveChangesAsync();
        await act.Should().ThrowAsync<DbUpdateException>();
    }
}