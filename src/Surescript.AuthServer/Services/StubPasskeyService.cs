using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Models;

namespace Surescript.AuthServer.Services
{
    public class StubPasskeyService : IPasskeyService
    {
        public Task<PasskeyRegistrationChallenge> GenerateRegistrationChallengeAsync(string userId, string userName)
        {
            return Task.FromResult(new PasskeyRegistrationChallenge { UserId = userId, UserName = userName });
        }

        public Task<PasskeyLoginChallenge> GenerateLoginChallengeAsync(string userId)
        {
            return Task.FromResult(new PasskeyLoginChallenge());
        }

        public Task<bool> ValidatePasskeyAsync(PasskeyResponse response)
        {
            return Task.FromResult(true);
        }
    }
}
