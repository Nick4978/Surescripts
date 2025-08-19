using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Surescript.AuditWorker.Data;
using Surescript.AuditWorker.Models;
using Surescript.AuditWorker.Writers;
using Surescript.Tests.TestInfra;
using Xunit;

namespace Surescript.Tests.Audit;

public class DbAuditLogWriterTests : IClassFixture<SqlServerFixture>
{
    private readonly SqlServerFixture _fx;
    public DbAuditLogWriterTests(SqlServerFixture fx) => _fx = fx;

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
    public async Task WriteAsync_Persists_All_Core_Fields_And_Meta()
    {
        await using var db = CreateContext();
        var writer = new DbAuditLogWriter(db);

        var dto = new AuditLog
        {
            Timestamp = DateTime.UtcNow,
            UserName = "doc@clinic.local",
            Method = "POST",
            Path = "/api/auth/password/login",
            IpAddress = "203.0.113.10",
            UserAgent = "UnitTest",
            OutcomeCode = "Success",
            Category = "Auth",
            Action = "PasswordLogin",
            Provider = "password",
            TokenType = "access+refresh",
            TokenExpiresAtUtc = DateTime.UtcNow.AddMinutes(15),
            CorrelationId = "corr-123",
            Meta = new Dictionary<string, string> { ["Flow"] = "PasswordLogin", ["Client"] = "UnitTestSuite" }
        };

        var rawJson = JsonSerializer.Serialize(dto, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        await writer.WriteAsync(dto, rawJson);

        var row = await db.AuditLogs.AsNoTracking().SingleAsync();
        row.UserName.Should().Be("doc@clinic.local");
        row.Method.Should().Be("POST");
        row.Path.Should().Be("/api/auth/password/login");
        row.OutcomeCode.Should().Be("Success");
        row.Category.Should().Be("Auth");
        row.Action.Should().Be("PasswordLogin");
        row.Provider.Should().Be("password");
        row.TokenType.Should().Be("access+refresh");
        row.CorrelationId.Should().Be("corr-123");
        row.Meta.Should().NotBeNull();
        row.Meta!["Flow"].Should().Be("PasswordLogin");
        row.Meta!["Client"].Should().Be("UnitTestSuite");
        row.RawJson.Should().NotBeNullOrEmpty();
    }
}
