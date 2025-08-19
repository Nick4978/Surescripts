using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Surescript.AuthServer.Data;
using Surescript.AuthServer.Data.TokenDb;
using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Surescript.AuthServer.Services
{
    public class SqlTokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly ITokenHasher _hasher;
        private readonly TokenDbContext _db;

        public SqlTokenService(IConfiguration config, ITokenHasher hasher, TokenDbContext db)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _hasher = hasher ?? throw new ArgumentNullException(nameof(hasher));
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        /// <summary>
        /// Issues a signed JWT access token with claims from the UserInfo model.
        /// </summary>
        public string GenerateAccessToken(UserInfo user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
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

            // Add role claims (use ClaimTypes.Role so [Authorize(Roles="...")] works)
            if (user.Roles is { Length: > 0 })
            {
                foreach (var role in user.Roles.Where(r => !string.IsNullOrWhiteSpace(r)))
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                    // (Optional) also include "role" for clients that expect it:
                    // claims.Add(new Claim("role", role));
                }
            }

            var expiryMinutes = int.TryParse(_config["Jwt:AccessTokenMinutes"], out var mins) ? mins : 15;

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>
        /// Generates a secure random refresh token string (raw value to client).
        /// </summary>
        public string GenerateRefreshToken()
        {
            var bytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }

        /// <summary>
        /// Persists the hashed refresh token in the database (one active token per user).
        /// </summary>
        public async Task StoreRefreshTokenAsync(string userId, string refreshToken, string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(userId)) throw new ArgumentNullException(nameof(userId));
            if (string.IsNullOrWhiteSpace(refreshToken)) throw new ArgumentNullException(nameof(refreshToken));

            var ttlDays = int.TryParse(_config["Jwt:RefreshTokenDays"], out var days) ? days : 7;

            // Remove any existing refresh tokens for this user
            var existingTokens = await _db.RefreshTokens.Where(r => r.UserId == userId).ToListAsync();
            if (existingTokens.Any())
            {
                _db.RefreshTokens.RemoveRange(existingTokens);
            }

            var entity = new RefreshToken
            {
                UserId = userId,
                TokenHash = _hasher.Hash(refreshToken),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(ttlDays),
                CreatedByIp = ipAddress
            };

            _db.RefreshTokens.Add(entity);
            await _db.SaveChangesAsync();
        }

        /// <summary>
        /// Validates the refresh token against the stored hash and expiry.
        /// </summary>
        public async Task<bool> ValidateRefreshTokenAsync(string userId, string refreshToken)
        {
            var stored = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.UserId == userId);

            if (stored == null || stored.RevokedAt.HasValue || DateTime.UtcNow > stored.ExpiresAt)
                return false;

            return _hasher.Verify(refreshToken, stored.TokenHash);
        }

        /// <summary>
        /// Revokes the current refresh token for the given user with an audit reason.
        /// </summary>
        public async Task RevokeRefreshTokenAsync(string userId, string reason)
        {
            var token = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.UserId == userId);
            if (token != null)
            {
                token.RevokedAt = DateTime.UtcNow;
                token.RevokedByIp = "system"; // TODO: capture real caller IP
                token.RevocationReason = reason;
                await _db.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Deletes all expired tokens from the database.
        /// </summary>
        public async Task CleanupExpiredTokensAsync()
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
    }
}
