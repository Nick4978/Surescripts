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

public class TokenVerifyTests
{
    private static AuthController CreateController(
        IAuthService auth, ITokenService tokens, IPasskeyService passkeys, IAuditService audit)
    {
        var c = new AuthController(passkeys, tokens, auth, audit, new ConfigurationManager());
        var ctx = new DefaultHttpContext();
        ctx.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("203.0.113.72");
        ctx.Request.Headers.UserAgent = "UnitTest-UA";
        ctx.Request.Method = "POST";
        ctx.Request.Path = "/api/auth/tokens/verify";
        c.ControllerContext = new ControllerContext { HttpContext = ctx };
        return c;
    }

    [Fact]
    public async Task Verify_Invalid_Token_Produces_401_And_Failure_Audit()
    {
        var auth = new Mock<IAuthService>();
        auth.Setup(a => a.ValidateTokenAsync("bad")).ReturnsAsync((string?)null);

        var audit = new Mock<IAuditService>();
        audit.Setup(a => a.LogActionAsync(It.IsAny<AuditEvent>())).Returns(Task.CompletedTask);

        var controller = CreateController(auth.Object, Mock.Of<ITokenService>(), Mock.Of<IPasskeyService>(), audit.Object);

        var result = await controller.Verify(new TokenVerifyRequest { Token = "bad" });

        (result as UnauthorizedResult).Should().NotBeNull();
        audit.Verify(a => a.LogActionAsync(It.Is<AuditEvent>(e =>
            e.Category == AuditCategory.Token &&
            e.Action == "TokenVerify" &&
            e.OutcomeCode == AuditOutcome.Failure &&
            e.FailureReason == "InvalidAccessToken")), Times.Once);
    }

    [Fact]
    public async Task Verify_Valid_Token_Produces_200_And_Success_Audit()
    {
        var auth = new Mock<IAuthService>();
        auth.Setup(a => a.ValidateTokenAsync("good")).ReturnsAsync("u1");

        var audit = new Mock<IAuditService>();
        var controller = CreateController(auth.Object, Mock.Of<ITokenService>(), Mock.Of<IPasskeyService>(), audit.Object);

        var result = await controller.Verify(new TokenVerifyRequest { Token = "good" });

        (result as OkObjectResult).Should().NotBeNull();
        audit.Verify(a => a.LogActionAsync(It.Is<AuditEvent>(e =>
            e.Category == AuditCategory.Token &&
            e.Action == "TokenVerify" &&
            e.OutcomeCode == AuditOutcome.Success &&
            e.User == "u1")), Times.Once);
    }
}
