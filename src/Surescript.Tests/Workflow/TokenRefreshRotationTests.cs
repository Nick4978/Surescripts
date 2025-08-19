using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Surescript.AuthServer.Controllers;
using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Models;
using Surescript.Shared.Services;
using System.Collections.Concurrent;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols;

namespace Surescript.Tests.Workflow;

public class TokenRefreshRotationTests
{
    // Simple policy-enforcing fake: one active refresh per user.
    private sealed class SingleActiveRefreshTokenService : ITokenService
    {
        private readonly ConcurrentDictionary<string, string> _active = new();
        public string GenerateAccessToken(UserInfo user) => "access.jwt";
        public string GenerateRefreshToken() => Guid.NewGuid().ToString("n");

        public Task StoreRefreshTokenAsync(string userId, string refreshToken, string? ipAddress)
        {
            _active[userId] = refreshToken; // rotate
            return Task.CompletedTask;
        }

        public Task<bool> ValidateRefreshTokenAsync(string userId, string refreshToken)
            => Task.FromResult(_active.TryGetValue(userId, out var current) && current == refreshToken);

        public Task RevokeRefreshTokenAsync(string userId, string reason)
        {
            _active.TryRemove(userId, out _);
            return Task.CompletedTask;
        }

        public Task CleanupExpiredTokensAsync() => Task.CompletedTask;
    }

    private static AuthController CreateController(
        IAuthService auth, ITokenService tokens, IPasskeyService passkeys, IAuditService audit)
    {
        var c = new AuthController(passkeys, tokens, auth, audit, new ConfigurationManager());
        var ctx = new DefaultHttpContext();
        ctx.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("203.0.113.50");
        ctx.Request.Headers.UserAgent = "UnitTest-UA";
        ctx.Request.Method = "POST";
        ctx.Request.Path = "/api/auth/tokens/refresh";
        c.ControllerContext = new ControllerContext { HttpContext = ctx };
        return c;
    }

    [Fact]
    public async Task Refresh_Rotates_RefreshToken_And_Invalidates_Old()
    {
        // Arrange: user + initial refresh token
        var user = new UserInfo { Id = "u1", Email = "doc@clinic.local", Name = "Dr Test", IsActive = true };
        var auth = new Mock<IAuthService>();
        auth.Setup(a => a.GetUserAsync("u1")).ReturnsAsync(user);

        var tokens = new SingleActiveRefreshTokenService();
        var audit = Mock.Of<IAuditService>();          // we don't care here
        var passkeys = Mock.Of<IPasskeyService>();
        var controller = CreateController(auth.Object, tokens, passkeys, audit);

        // Seed an initial refresh token (simulate earlier login)
        var oldRefresh = tokens.GenerateRefreshToken();
        await tokens.StoreRefreshTokenAsync(user.Id, oldRefresh, "203.0.113.50");
        (await tokens.ValidateRefreshTokenAsync(user.Id, oldRefresh)).Should().BeTrue();

        // Act: call refresh endpoint with the old refresh token
        var resp = await controller.RefreshToken(new TokenRefreshRequest { UserId = "u1", RefreshToken = oldRefresh });

        // Assert: OK, new tokens returned
        resp.Result.Should().BeOfType<OkObjectResult>();
        var payload = (resp.Result as OkObjectResult)!.Value!;
        payload.Should().NotBeNull();

        // Extract new refresh token from response dynamic
        var newRefresh = (string)payload.GetType().GetProperty("refreshToken")!.GetValue(payload)!;
        newRefresh.Should().NotBeNullOrWhiteSpace();
        newRefresh.Should().NotBe(oldRefresh);

        // Old should now be invalid (rotated out)
        (await tokens.ValidateRefreshTokenAsync("u1", oldRefresh)).Should().BeFalse();
        (await tokens.ValidateRefreshTokenAsync("u1", newRefresh)).Should().BeTrue();
    }
}
