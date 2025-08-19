using FirebaseAdmin;
using FirebaseAdmin.Auth;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Configuration;
using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Models;
using Surescript.AuthServer.Models.Auth;

namespace Surescript.AuthServer.Services
{
    public class FirebaseAuthService : IAuthService
    {
        private readonly IConfiguration _config;
        private readonly FirebaseAuth _firebaseAuth;
        private readonly IUserRepository _users;

        public FirebaseAuthService(IConfiguration config, IUserRepository users)
        {
            _config = config;
            _users = users;

            if (FirebaseApp.DefaultInstance is null)
            {
                FirebaseApp.Create(new AppOptions
                {
                    Credential = ResolveGoogleCredential(config)
                });
            }

            _firebaseAuth = FirebaseAuth.DefaultInstance;
        }

        private static GoogleCredential ResolveGoogleCredential(IConfiguration config)
        {
            var path = config["Firebase:CredentialPath"];
            if (!string.IsNullOrWhiteSpace(path))
                return GoogleCredential.FromFile(path);

            var b64 = config["Firebase:CredentialJsonBase64"];
            if (!string.IsNullOrWhiteSpace(b64))
            {
                var json = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(b64));
                using var ms = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));
                return GoogleCredential.FromStream(ms);
            }

            return GoogleCredential.GetApplicationDefault();
        }

        // ---------------- IAuthService ----------------

        public async Task<FirebaseLoginResult?> ValidateFirebaseIdTokenAsync(string idToken)
        {
            if (string.IsNullOrWhiteSpace(idToken)) return null;

            FirebaseToken decoded;
            try
            {
                decoded = await _firebaseAuth.VerifyIdTokenAsync(idToken);
            }
            catch
            {
                return null;
            }

            var uid = decoded.Uid;

            decoded.Claims.TryGetValue("email", out var emailObj);
            decoded.Claims.TryGetValue("name", out var nameObj);

            string? provider = null;
            if (decoded.Claims.TryGetValue("firebase", out var fbObj) && fbObj is IDictionary<string, object> fb &&
                fb.TryGetValue("sign_in_provider", out var prov))
            {
                provider = prov?.ToString();
            }

            return new FirebaseLoginResult
            {
                UserId = uid, // we’ll use Firebase UID as our local user ID (or map in repo)
                Email = emailObj?.ToString() ?? string.Empty,
                DisplayName = nameObj?.ToString(),
                Provider = string.IsNullOrWhiteSpace(provider) ? "firebase" : $"firebase:{provider}",
                FirebaseUid = uid
            };
        }

        public async Task<UserInfo?> GetOrCreateUserFromFirebaseAsync(FirebaseLoginResult result)
        {
            if (result is null) return null;

            // 1) Find by FirebaseUid
            var user = await _users.GetByFirebaseUidAsync(result.FirebaseUid);
            if (user is null)
            {
                // 2) Create a new provider user (no PHI). Roles can be assigned by admin later.
                user = new UserEntity
                {
                    Id = result.UserId,                 // using Firebase UID as primary key (string). If you prefer GUIDs, generate here and store FirebaseUid separately.
                    FirebaseUid = result.FirebaseUid,
                    Email = NormalizeEmail(result.Email),
                    DisplayName = string.IsNullOrWhiteSpace(result.DisplayName) ? result.Email ?? result.FirebaseUid : result.DisplayName!,
                    IsActive = true,
                    ClinicId = null,                    // set by admin later
                    OrgId = null,                       // set by admin later
                    CreatedAtUtc = DateTime.UtcNow,
                    UpdatedAtUtc = DateTime.UtcNow
                };

                await _users.CreateAsync(user);
                // Optional: assign a default role such as "Physician" only if you really want a default.
                // await _users.AddRolesAsync(user.Id, new [] { "Physician" });
            }

            // 3) Touch last-seen time
            await _users.UpdateLastSeenAsync(user.Id, DateTime.UtcNow);

            // 4) Load roles
            var roles = await _users.GetRolesAsync(user.Id);

            // 5) Project to UserInfo for token claims
            return new UserInfo
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                Name = user.DisplayName ?? user.Email ?? user.Id,
                ClinicId = user.ClinicId,
                OrgId = user.OrgId,
                Roles = roles?.ToArray() ?? Array.Empty<string>(),
                IsActive = user.IsActive
            };
        }

        public async Task<UserInfo?> GetUserAsync(string userId)
        {
            var user = await _users.GetByIdAsync(userId);
            if (user is null) return null;
            var roles = await _users.GetRolesAsync(user.Id);

            return new UserInfo
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                Name = user.DisplayName ?? user.Email ?? user.Id,
                ClinicId = user.ClinicId,
                OrgId = user.OrgId,
                Roles = roles?.ToArray() ?? Array.Empty<string>(),
                IsActive = user.IsActive
            };
        }

        public Task<string?> ValidatePasswordAsync(string email, string password)
        {
            // TODO: If you support password logins, inject a password hasher and repo verify here.
            return Task.FromResult<string?>(null);
        }

        public Task<string?> ValidateTokenAsync(string token)
        {
            // TODO: validate your first-party JWT (issuer, audience, signature, expiry).
            return Task.FromResult("user-123" as string);
        }

        // ---------------- helpers ----------------

        private static string? NormalizeEmail(string? email)
            => string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
    }
}
