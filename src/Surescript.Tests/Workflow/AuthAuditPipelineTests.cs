using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Surescript.AuthServer.Controllers;
using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Models;
using Surescript.Shared.Models;
using Surescript.Shared.Services;

namespace Surescript.Tests.Workflow;

public class AuthAuditPipelineTests
{
    private sealed class CapturingAuditService : IAuditService
    {
        public readonly List<AuditEvent> Events = new();
        public Task LogActionAsync(AuditEvent log)
        {
            Events.Add(log);
            return Task.CompletedTask;
        }
    }

    private static AuthController CreateController(
        IAuthService authService,
        ITokenService tokenService,
        IPasskeyService passkeyService,
        IAuditService audit)
    {
        var controller = new AuthController(passkeyService, tokenService, authService, audit, new ConfigurationManager());

        // Fake HttpContext so controller can read IP/UserAgent etc.
        var ctx = new DefaultHttpContext();
        ctx.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("203.0.113.20");
        ctx.Request.Headers.UserAgent = "UnitTestUA";
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = ctx
        };

        return controller;
    }

    [Fact]
    public async Task Password_Login_Success_Publishes_TokenIssue_Audit()
    {
        var auth = new Mock<IAuthService>();
        auth.Setup(a => a.ValidatePasswordAsync("doc@clinic.local", "pwd")).ReturnsAsync("uid-1");
        auth.Setup(a => a.GetUserAsync("uid-1")).ReturnsAsync(new UserInfo
        {
            Id = "uid-1",
            Email = "doc@clinic.local",
            Name = "Dr. Test",
            Roles = new[] { "Physician" },
            ClinicId = "clinic-001",
            OrgId = "org-001",
            IsActive = true
        });

        var tokenSvc = new Mock<ITokenService>();
        tokenSvc.Setup(t => t.GenerateAccessToken(It.IsAny<UserInfo>())).Returns("access.jwt");
        tokenSvc.Setup(t => t.GenerateRefreshToken()).Returns("refresh-token");
        tokenSvc.Setup(t => t.StoreRefreshTokenAsync("uid-1", "refresh-token", It.IsAny<string>()))
                .Returns(Task.CompletedTask);

        var passkey = Mock.Of<IPasskeyService>();
        var audit = new CapturingAuditService();

        var controller = CreateController(auth.Object, tokenSvc.Object, passkey, audit);

        var result = await controller.LoginWithPassword(new PasswordLoginRequest
        {
            Email = "doc@clinic.local",
            Password = "pwd"
        });

        result.Result.Should().BeOfType<OkObjectResult>();

        audit.Events.Should().ContainSingle(e =>
            e.Category == AuditCategory.Token &&
            e.Action == "TokenIssue" &&
            e.OutcomeCode == AuditOutcome.Success &&
            e.TokenType == "access+refresh" &&
            e.User == "uid-1"
        );
    }

    [Fact]
    public async Task Password_Login_Failure_Publishes_Failure_Audit()
    {
        var auth = new Mock<IAuthService>();
        auth.Setup(a => a.ValidatePasswordAsync("doc@clinic.local", "bad")).ReturnsAsync((string?)null);

        var tokenSvc = Mock.Of<ITokenService>();
        var passkey = Mock.Of<IPasskeyService>();
        var audit = new CapturingAuditService();

        var controller = CreateController(auth.Object, tokenSvc, passkey, audit);

        var result = await controller.LoginWithPassword(new PasswordLoginRequest
        {
            Email = "doc@clinic.local",
            Password = "bad"
        });

        result.Result.Should().BeOfType<UnauthorizedResult>();

        audit.Events.Should().ContainSingle(e =>
            e.Category == AuditCategory.Auth &&
            e.Action == "PasswordLogin" &&
            e.OutcomeCode == AuditOutcome.Failure &&
            e.FailureReason == "InvalidCredentials"
        );
    }
}
