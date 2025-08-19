using Surescript.AuthServer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Surescript.AuthServer.Interfaces
{
    public interface ITokenService
    {
        string GenerateAccessToken(UserInfo user);
        string GenerateRefreshToken();
        Task<bool> ValidateRefreshTokenAsync(string userId, string refreshToken);
        Task StoreRefreshTokenAsync(string userId, string refreshToken, string ipAddress);
        Task RevokeRefreshTokenAsync(string userId, string reason);
        Task CleanupExpiredTokensAsync();
    }
}
