using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols;
using Moq;
using Surescript.AuthServer.Controllers;
using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Models;
using Surescript.Shared.Models;
using Surescript.Shared.Services;

namespace Surescript.Tests.Workflow;

public class AuditPublishFailureTests
{
    private static AuthController CreateController(
        IAuthService auth, ITokenService tokens, IPasskeyService passkeys, IAuditService audit, string path)
    {
        var c = new AuthController(passkeys, tokens, auth, audit, new ConfigurationManager());
        var ctx = new DefaultHttpContext();
        ctx.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("203.0.113.60");
        ctx.Request.Headers.UserAgent = "UnitTest-UA";
        ctx.Request.Method = "POST";
        ctx.Request.Path = path;
        c.ControllerContext = new ControllerContext { HttpContext = ctx };
        return c;
    }

    [Fact]
    public async Task Password_Login_Succeeds_Even_If_Audit_Publish_Fails()
    {
        // Arrange: valid user/password
        var auth = new Mock<IAuthService>();
        auth.Setup(a => a.ValidatePasswordAsync("doc@clinic.local", "pwd")).ReturnsAsync("u1");
        auth.Setup(a => a.GetUserAsync("u1")).ReturnsAsync(new UserInfo { Id = "u1", Email = "doc@clinic.local", Name = "Dr Test", IsActive = true });

        var tokens = new Mock<ITokenService>();
        tokens.Setup(t => t.GenerateAccessToken(It.IsAny<UserInfo>())).Returns("access.jwt");
        tokens.Setup(t => t.GenerateRefreshToken()).Returns("refresh");
        tokens.Setup(t => t.StoreRefreshTokenAsync("u1", "refresh", It.IsAny<string>())).Returns(Task.CompletedTask);

        // Make audit throw on any call
        var audit = new Mock<IAuditService>();
        audit.Setup(a => a.LogActionAsync(It.IsAny<AuditEvent>())).ThrowsAsync(new Exception("SB send failed"));

        var controller = CreateController(auth.Object, tokens.Object, Mock.Of<IPasskeyService>(), audit.Object,
            "/api/auth/password/login");

        // Act: still should succeed (200) even if audit publish fails
        var result = await controller.LoginWithPassword(new PasswordLoginRequest { Email = "doc@clinic.local", Password = "pwd" });

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Password_Login_Fails_Even_If_Audit_Publish_Fails()
    {
        // Arrange: invalid credentials
        var auth = new Mock<IAuthService>();
        auth.Setup(a => a.ValidatePasswordAsync("doc@clinic.local", "bad")).ReturnsAsync((string?)null);

        var tokens = Mock.Of<ITokenService>();

        var audit = new Mock<IAuditService>();
        audit.Setup(a => a.LogActionAsync(It.IsAny<AuditEvent>())).ThrowsAsync(new Exception("SB send failed"));

        var controller = CreateController(auth.Object, tokens, Mock.Of<IPasskeyService>(), audit.Object,
            "/api/auth/password/login");

        // Act
        var result = await controller.LoginWithPassword(new PasswordLoginRequest { Email = "doc@clinic.local", Password = "bad" });

        // Assert: still Unauthorized even if logging blows up
        result.Result.Should().BeOfType<UnauthorizedResult>();
    }
}
