using Surescript.AuthServer.Data;
using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Models;
using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using Surescript.AuthServer.Data.TokenDb;

namespace Surescript.AuthServer.Services;
public class DistributedTokenService : ITokenService
{
    private readonly ITokenHasher _hasher;
    private readonly TokenDbContext? _db; // Optional EF context
    private readonly ConcurrentDictionary<string, RefreshToken> _refreshTokens = new();

    public DistributedTokenService(ITokenHasher hasher, IServiceProvider serviceProvider)
    {
        _hasher = hasher;
        _db = serviceProvider.GetService<TokenDbContext>(); // safe optional resolution
    }

    public string GenerateAccessToken(UserInfo user) =>
        Guid.NewGuid().ToString();

    public string GenerateRefreshToken() =>
        Convert.ToBase64String(Guid.NewGuid().ToByteArray());

    public async Task StoreRefreshTokenAsync(string userId, string refreshToken, string ipAddress)
    {
        var token = new RefreshToken
        {
            UserId = userId,
            TokenHash = _hasher.Hash(refreshToken),
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedByIp = ipAddress
        };

        if (_db != null)
        {
            // EF path
            _db.RefreshTokens.RemoveRange(_db.RefreshTokens.Where(x => x.UserId == userId));
            _db.RefreshTokens.Add(token);
            await _db.SaveChangesAsync();
        }
        else
        {
            // In-memory fallback
            _refreshTokens[userId] = token;
        }
    }

    public async Task<bool> ValidateRefreshTokenAsync(string userId, string refreshToken)
    {
        RefreshToken? stored;

        if (_db != null)
        {
            stored = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.UserId == userId);
        }
        else
        {
            _refreshTokens.TryGetValue(userId, out stored);
        }

        if (stored == null || stored.RevokedAt.HasValue || DateTime.UtcNow > stored.ExpiresAt)
            return false;

        return _hasher.Verify(refreshToken, stored.TokenHash);
    }

    public async Task RevokeRefreshTokenAsync(string userId, string reason)
    {
        if (_db != null)
        {
            var token = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.UserId == userId);
            if (token != null)
            {
                token.RevokedAt = DateTime.UtcNow;
                token.RevokedByIp = "system"; // TODO: capture real IP
                token.RevocationReason = reason;
                await _db.SaveChangesAsync();
            }
        }
        else if (_refreshTokens.TryGetValue(userId, out var token))
        {
            token.RevokedAt = DateTime.UtcNow;
            token.RevokedByIp = "system";
            token.RevocationReason = reason;
        }
    }

    public async Task CleanupExpiredTokensAsync()
    {
        if (_db != null)
        {
            var expired = await _db.RefreshTokens
                .Where(r => r.ExpiresAt < DateTime.UtcNow)
                .ToListAsync();

            if (expired.Any())
            {
                _db.RefreshTokens.RemoveRange(expired);
                await _db.SaveChangesAsync();
            }
        }
        else
        {
            var expired = _refreshTokens
                .Where(x => x.Value.ExpiresAt < DateTime.UtcNow)
                .Select(x => x.Key)
                .ToList();

            foreach (var key in expired)
                _refreshTokens.TryRemove(key, out _);
        }
    }
}


