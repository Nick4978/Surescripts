using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Surescript.AuditWorker.Data;
using Surescript.AuditWorker.Health;
using Surescript.AuditWorker.Models;
using Surescript.AuditWorker.Writers;
using Surescript.Tests.TestInfra;
using Xunit;

namespace Surescript.Tests.Audit;

public class PoisonMessageTests : IClassFixture<SqlServerFixture>
{
    private readonly SqlServerFixture _fx;
    public PoisonMessageTests(SqlServerFixture fx) => _fx = fx;

    private AuditDbContext CreateContext()
    {
        var opts = new DbContextOptionsBuilder<AuditDbContext>()
            .UseSqlServer(_fx.ConnectionString)
            .Options;
        var db = new AuditDbContext(opts);
        db.Database.Migrate();
        return db;
    }

    private static async Task ConsumeAsync(string json, AuditDbContext db, AuditHealthState state)
    {
        var writer = new DbAuditLogWriter(db);
        try
        {
            var dto = JsonSerializer.Deserialize<AuditLog>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            if (dto == null) throw new JsonException("null dto");
            await writer.WriteAsync(dto, json);
            state.MarkSuccess(DateTime.UtcNow); // using your new methods
        }
        catch (Exception ex)
        {
            state.MarkPoison(ex.Message);
        }
    }

    [Fact]
    public async Task Bad_Json_Does_Not_Persist_And_Updates_HealthState()
    {
        await using var db = CreateContext();
        var state = new AuditHealthState();

        var badJson = "{ this is not valid json }";
        await ConsumeAsync(badJson, db, state);

        (await db.AuditLogs.CountAsync()).Should().Be(0);
        state.LastError.Should().NotBeNullOrEmpty();
        state.QueueOk.Should().BeTrue(); // bus ok, payload bad
    }

    [Fact]
    public async Task Good_Json_Persists_And_Clears_Error()
    {
        await using var db = CreateContext();
        var state = new AuditHealthState();

        var good = new AuditLog
        {
            Timestamp = DateTime.UtcNow,
            Method = "POST",
            Path = "/api/auth/password/login",
            Category = "Auth",
            Action = "PasswordLogin",
            OutcomeCode = "Success"
        };
        var json = JsonSerializer.Serialize(good, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        await ConsumeAsync(json, db, state);

        (await db.AuditLogs.CountAsync()).Should().Be(1);
        state.LastError.Should().BeNull();
        state.QueueOk.Should().BeTrue();
        state.DbOk.Should().BeTrue();
        state.LastMessageReceivedUtc.Should().NotBeNull();
    }
}
