using Microsoft.IdentityModel.Tokens;
using Surescript.AuthServer.Data;
using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Models;
using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Surescript.AuthServer.Services;

public class JwtTokenService : ITokenService
{
    private readonly IConfiguration _config;
    private readonly ITokenHasher _hasher;

    // In-memory store; swap for EF/Redis in production
    private readonly ConcurrentDictionary<string, RefreshToken> _refreshStore = new();

    public JwtTokenService(IConfiguration config, ITokenHasher hasher)
    {
        _config = config;
        _hasher = hasher;
    }

    /// <summary>
    /// Issues a signed JWT access token (short-lived).
    /// </summary>
    public string GenerateAccessToken(UserInfo user)
    {
        if (!user.IsActive) throw new InvalidOperationException("User is disabled.");

        var secret = _config["Jwt:Secret"];
        if (string.IsNullOrWhiteSpace(secret))
            throw new InvalidOperationException("Jwt:Secret is not configured.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new Claim("name", user.Name ?? string.Empty)
        };

        if (!string.IsNullOrWhiteSpace(user.ClinicId))
            claims.Add(new Claim("clinic_id", user.ClinicId!));
        if (!string.IsNullOrWhiteSpace(user.OrgId))
            claims.Add(new Claim("org_id", user.OrgId!));

        if (user.Roles is { Length: > 0 })
        {
            foreach (var role in user.Roles.Where(r => !string.IsNullOrWhiteSpace(r)))
                claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                int.TryParse(_config["Jwt:AccessTokenMinutes"], out var mins) ? mins : 15),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// Generates a high-entropy refresh token (raw value returned to client).
    /// </summary>
    public string GenerateRefreshToken()
    {
        var bytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// Stores a hashed refresh token with metadata and 7-day default expiry.
    /// </summary>
    public Task StoreRefreshTokenAsync(string userId, string refreshToken, string ipAddress)
    {
        var ttlDays = int.TryParse(_config["Jwt:RefreshTokenDays"], out var days) ? days : 7;

        var entity = new RefreshToken
        {
            UserId = userId,
            TokenHash = _hasher.Hash(refreshToken),
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(ttlDays),
            CreatedByIp = ipAddress
        };

        // One active token per user; overwrite is intentional
        _refreshStore[userId] = entity;
        return Task.CompletedTask;
    }

    /// <summary>
    /// Validates an incoming refresh token against stored hash and expiry.
    /// </summary>
    public Task<bool> ValidateRefreshTokenAsync(string userId, string refreshToken)
    {
        if (!_refreshStore.TryGetValue(userId, out var stored))
            return Task.FromResult(false);

        if (stored.RevokedAt.HasValue || DateTime.UtcNow > stored.ExpiresAt)
            return Task.FromResult(false);

        var ok = _hasher.Verify(refreshToken, stored.TokenHash);
        return Task.FromResult(ok);
    }

    /// <summary>
    /// Revokes the current refresh token with a reason (kept for audit).
    /// </summary>
    public Task RevokeRefreshTokenAsync(string userId, string reason)
    {
        if (_refreshStore.TryGetValue(userId, out var stored))
        {
            stored.RevokedAt = DateTime.UtcNow;
            stored.RevokedByIp = "system"; // TODO: plumb caller IP if available
            stored.RevocationReason = reason;
        }
        return Task.CompletedTask;
    }

    /// <summary>
    /// Removes expired tokens from the in-memory store.
    /// </summary>
    public Task CleanupExpiredTokensAsync()
    {
        var now = DateTime.UtcNow;
        var expiredKeys = _refreshStore
            .Where(kv => kv.Value.ExpiresAt <= now)
            .Select(kv => kv.Key)
            .ToList();

        foreach (var key in expiredKeys)
            _refreshStore.TryRemove(key, out _);

        return Task.CompletedTask;
    }
}
