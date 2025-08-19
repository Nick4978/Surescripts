using Surescript.AuthServer.Models;

namespace Surescript.AuthServer.Interfaces
{
    public interface IAuthService
    {
        Task<string?> ValidatePasswordAsync(string email, string password);
        Task<UserInfo?> GetUserAsync(string userId);

        // Firebase
        Task<FirebaseLoginResult?> ValidateFirebaseIdTokenAsync(string idToken);
        Task<UserInfo?> GetOrCreateUserFromFirebaseAsync(FirebaseLoginResult result);

        // Generic token verification (your own JWT)
        Task<string?> ValidateTokenAsync(string token);
    }

    public sealed class FirebaseLoginResult
    {
        public string UserId { get; set; } = default!;      // Your local user ID mapping
        public string Email { get; set; } = default!;
        public string? DisplayName { get; set; }
        public string Provider { get; set; } = "firebase";
        public string FirebaseUid { get; set; } = default!;
    }


}
