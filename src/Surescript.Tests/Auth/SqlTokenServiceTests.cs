using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using Surescript.AuthServer.Data.TokenDb;
using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Models;
using Surescript.AuthServer.Services;

namespace Surescript.Tests.Auth;

public class SqlTokenServiceTests
{
    private static ITokenService CreateService(out IConfiguration config, ITokenHasher? hasher = null)
    {
        var dict = new Dictionary<string, string?>
        {
            ["Jwt:Secret"] = "this_is_a_very_long_test_secret_for_hmac_sha256",
            ["Jwt:Issuer"] = "Surescript.AuthServer",
            ["Jwt:Audience"] = "Surescript.Api",
            ["Jwt:AccessTokenMinutes"] = "15",
            ["ConnectionStrings:TokenDatabase"] = "Fake"
        };

        config = new ConfigurationBuilder().AddInMemoryCollection(dict!).Build();

        var hasherMock = hasher ?? Mock.Of<ITokenHasher>();
        var db = CreateTokenDb();
        return new SqlTokenService(config, hasherMock, db);
    }

    private static TokenDbContext CreateTokenDb()
    {
        var options = new DbContextOptionsBuilder<TokenDbContext>()
            .UseInMemoryDatabase("TokenDb")
            .Options;
        return new TokenDbContext(options);
    }

    [Fact]
    public void GenerateAccessToken_Includes_Roles_Clinic_Org_Claims()
    {
        var svc = CreateService(out var cfg);
        var user = new UserInfo
        {
            Id = "user-1",
            Email = "user1@clinic.local",
            Name = "User One",
            ClinicId = "clinic-001",
            OrgId = "org-001",
            Roles = ["Physician", "Admin"],
            IsActive = true
        };

        var jwt = svc.GenerateAccessToken(user);

        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(jwt);

        token.Claims.Should().Contain(c => c.Type == ClaimTypes.Role && c.Value == "Physician");
        token.Claims.Should().Contain(c => c.Type == ClaimTypes.Role && c.Value == "Admin");
        token.Claims.Should().Contain(c => c.Type == "clinic_id" && c.Value == "clinic-001");
        token.Claims.Should().Contain(c => c.Type == "org_id" && c.Value == "org-001");
        token.Claims.Should().Contain(c => c.Type == JwtRegisteredClaimNames.Sub && c.Value == "user-1");
    }

    [Fact]
    public void GenerateAccessToken_Throws_For_Disabled_User()
    {
        var svc = CreateService(out _);
        var user = new UserInfo
        {
            Id = "disabled",
            Email = "x@example.com",
            Name = "X",
            IsActive = false
        };

        Action act = () => svc.GenerateAccessToken(user);
        act.Should().Throw<InvalidOperationException>()
           .WithMessage("*disabled*");
    }
}
