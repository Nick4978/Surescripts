using Surescript.AuthServer.Models;

namespace Surescript.AuthServer.Interfaces
{
    public interface IPasskeyService
    {
        Task<PasskeyRegistrationChallenge> GenerateRegistrationChallengeAsync(string userId, string userName);
        Task<PasskeyLoginChallenge> GenerateLoginChallengeAsync(string userId);
        Task<bool> ValidatePasskeyAsync(PasskeyResponse response);
    }
}
