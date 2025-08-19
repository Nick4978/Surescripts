using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using Surescript.AuditWorker.Data;
using Surescript.AuditWorker.Writers;
using Surescript.AuthServer.Controllers;
using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Models;
using Surescript.Shared.Models;
using Surescript.Shared.Services;
using Surescript.Tests.TestInfra;
using Xunit;

namespace Surescript.Tests.Workflow;

public class AuthToAudit_EndToEndTests : IClassFixture<SqlServerFixture>
{
    private readonly SqlServerFixture _fx;
    public AuthToAudit_EndToEndTests(SqlServerFixture fx) => _fx = fx;

    private AuditDbContext CreateContext()
    {
        var opts = new DbContextOptionsBuilder<AuditDbContext>()
            .UseSqlServer(_fx.ConnectionString)
            .Options;
        var db = new AuditDbContext(opts);
        db.Database.Migrate();
        return db;
    }

    private sealed class InMemoryAuditBus : IAuditService
    {
        public readonly Queue<string> Messages = new();
        public Task LogActionAsync(AuditEvent log)
        {
            var dto = new Surescript.AuditWorker.Models.AuditLog
            {
                UserName = log.User,
                Method = log.Method,
                Path = log.Path,
                Timestamp = log.Timestamp == default ? DateTime.UtcNow : log.Timestamp,
                IpAddress = log.IpAddress,
                UserAgent = log.UserAgent,
                OutcomeCode = log.OutcomeCode?.ToString(),
                FailureReason = log.FailureReason,
                Category = log.Category?.ToString(),
                Action = log.Action,
                Provider = log.Provider,
                TokenType = log.TokenType,
                TokenExpiresAtUtc = log.TokenExpiresAtUtc,
                CorrelationId = log.CorrelationId,
                Meta = log.Meta
            };
            var json = JsonSerializer.Serialize(dto, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            Messages.Enqueue(json);
            return Task.CompletedTask;
        }
    }

    private static AuthController CreateController(
        IAuthService auth, ITokenService tokens, IPasskeyService passkeys, IAuditService audit)
    {
        var c = new AuthController(passkeys, tokens, auth, audit, new ConfigurationManager());
        var ctx = new DefaultHttpContext();
        ctx.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("203.0.113.77");
        ctx.Request.Headers.UserAgent = "E2E-UnitTest";
        ctx.Request.Method = "POST";
        ctx.Request.Path = "/api/auth/password/login";
        c.ControllerContext = new ControllerContext { HttpContext = ctx };
        return c;
    }

    private static async Task DrainAsync(InMemoryAuditBus bus, DbAuditLogWriter writer)
    {
        while (bus.Messages.Count > 0)
        {
            var json = bus.Messages.Dequeue();
            var dto = JsonSerializer.Deserialize<Surescript.AuditWorker.Models.AuditLog>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
            await writer.WriteAsync(dto, json);
        }
    }

    [Fact]
    public async Task Password_Login_Success_RoundTrips_To_AuditLog()
    {
        var auditBus = new InMemoryAuditBus();

        var auth = new Mock<IAuthService>();
        auth.Setup(a => a.ValidatePasswordAsync("doc@clinic.local", "pwd")).ReturnsAsync("uid-1");
        auth.Setup(a => a.GetUserAsync("uid-1")).ReturnsAsync(new UserInfo
        {
            Id = "uid-1",
            Email = "doc@clinic.local",
            Name = "Dr. Demo",
            Roles = new[] { "Physician" },
            ClinicId = "clinic-001",
            OrgId = "org-001",
            IsActive = true
        });

        var tokens = new Mock<ITokenService>();
        tokens.Setup(t => t.GenerateAccessToken(It.IsAny<UserInfo>())).Returns("access.jwt");
        tokens.Setup(t => t.GenerateRefreshToken()).Returns("refresh-token");
        tokens.Setup(t => t.StoreRefreshTokenAsync("uid-1", "refresh-token", It.IsAny<string>()))
              .Returns(Task.CompletedTask);

        var controller = CreateController(auth.Object, tokens.Object, Mock.Of<IPasskeyService>(), auditBus);

        var result = await controller.LoginWithPassword(new PasswordLoginRequest
        {
            Email = "doc@clinic.local",
            Password = "pwd"
        });

        result.Result.Should().BeOfType<OkObjectResult>();
        auditBus.Messages.Should().HaveCountGreaterThan(0);

        await using var db = CreateContext();
        var writer = new DbAuditLogWriter(db);
        await DrainAsync(auditBus, writer);

        var row = await db.AuditLogs.AsNoTracking().SingleAsync();
        row.Category.Should().Be("Token");
        row.Action.Should().Be("TokenIssue");
        row.OutcomeCode.Should().Be("Success");
        row.TokenType.Should().Be("access+refresh");
        row.UserName.Should().Be("uid-1");
        row.Path.Should().Be("/api/auth/password/login");
    }

    [Fact]
    public async Task Password_Login_Failure_RoundTrips_To_AuditLog()
    {
        var auditBus = new InMemoryAuditBus();

        var auth = new Mock<IAuthService>();
        auth.Setup(a => a.ValidatePasswordAsync("doc@clinic.local", "bad")).ReturnsAsync((string?)null);

        var controller = CreateController(auth.Object, Mock.Of<ITokenService>(), Mock.Of<IPasskeyService>(), auditBus);

        var result = await controller.LoginWithPassword(new PasswordLoginRequest
        {
            Email = "doc@clinic.local",
            Password = "bad"
        });

        result.Result.Should().BeOfType<UnauthorizedResult>();
        auditBus.Messages.Should().HaveCountGreaterThan(0);

        await using var db = CreateContext();
        var writer = new DbAuditLogWriter(db);
        await DrainAsync(auditBus, writer);

        var row = await db.AuditLogs.AsNoTracking().SingleAsync();
        row.Category.Should().Be("Auth");
        row.Action.Should().Be("PasswordLogin");
        row.OutcomeCode.Should().Be("Failure");
        row.FailureReason.Should().Be("InvalidCredentials");
        row.UserName.Should().BeNullOrEmpty();
        row.Path.Should().Be("/api/auth/password/login");
    }
}
