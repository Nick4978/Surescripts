using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Surescript.AuthServer.Controllers;
using Surescript.AuthServer.Interfaces;
using Surescript.Shared.Models;
using Surescript.Shared.Services;

namespace Surescript.Tests.Workflow;

public class TokenRevokeTests
{
    private static AuthController CreateController(
        IAuthService auth, ITokenService tokens, IPasskeyService passkeys, IAuditService audit, string path)
    {
        var c = new AuthController(passkeys, tokens, auth, audit, new ConfigurationManager());
        var ctx = new DefaultHttpContext();
        ctx.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("203.0.113.71");
        ctx.Request.Headers.UserAgent = "UnitTest-UA";
        ctx.Request.Method = "POST";
        ctx.Request.Path = path;
        c.ControllerContext = new ControllerContext { HttpContext = ctx };
        return c;
    }

    [Fact]
    public async Task Revoke_Calls_Service_And_Audits_Success()
    {
        var tokens = new Mock<ITokenService>();
        tokens.Setup(t => t.RevokeRefreshTokenAsync("u1", It.IsAny<string>())).Returns(Task.CompletedTask);

        var audit = new Mock<IAuditService>();
        audit.Setup(a => a.LogActionAsync(It.IsAny<AuditEvent>())).Returns(Task.CompletedTask);

        var controller = CreateController(Mock.Of<IAuthService>(), tokens.Object, Mock.Of<IPasskeyService>(), audit.Object,
            "/api/auth/tokens/revoke");

        var res = await controller.Revoke(new TokenRevokeRequest { UserId = "u1", Reason = "UnitTest" });

        (res as OkResult).Should().NotBeNull();
        tokens.Verify(t => t.RevokeRefreshTokenAsync("u1", "UnitTest"), Times.Once);
        audit.Verify(a => a.LogActionAsync(It.Is<AuditEvent>(e =>
            e.Category == AuditCategory.Auth &&
            e.Action == "TokenRevoke" &&
            e.OutcomeCode == AuditOutcome.Success &&
            e.User == "u1")), Times.Once);
    }
}
