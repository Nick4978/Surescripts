using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Models;
using Surescript.Shared.Models;      // AuditEvent, AuditOutcome, AuditCategory
using Surescript.Shared.Services;    // IAuditService
using System.ComponentModel.DataAnnotations;

namespace Surescript.AuthServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(
        IPasskeyService passkeyService,
        ITokenService tokenService,
        IAuthService authService,
        IAuditService audit,
        IConfiguration config)
        : ControllerBase
    {
        private (string? ip, string? ua, string corr) Ctx()
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var ua = HttpContext.Request.Headers.UserAgent.ToString();
            var corr = HttpContext.TraceIdentifier;
            return (ip, ua, corr);
        }

        // ---------- SHARED RESPONSE ----------
        private TokenResponse BuildTokenResponse(string access, string refresh)
        {
            var minutes = int.TryParse(config["Jwt:AccessTokenMinutes"], out var m) ? m : 15;
            return new TokenResponse
            {
                AccessToken = access,
                RefreshToken = refresh,
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(minutes),
                TokenType = "Bearer"
            };
        }

        // ---------- USERNAME/PASSWORD ----------
        [HttpPost("password/login")]
        public async Task<ActionResult<TokenResponse>> LoginWithPassword([FromBody] PasswordLoginRequest req)
        {
            if (!ModelState.IsValid)
            {
                await audit.LogActionAsync(BuildEvent(
                    user: null,
                    category: AuditCategory.Auth,
                    action: "PasswordLogin",
                    outcome: AuditOutcome.Failure,
                    failureReason: "InvalidRequest",
                    provider: "password"
                ));
                return ValidationProblem(ModelState);
            }

            var (ip, _, corr) = Ctx();

            var userId = await authService.ValidatePasswordAsync(req.Email, req.Password);
            if (string.IsNullOrEmpty(userId))
            {
                await audit.LogActionAsync(BuildEvent(
                    user: null,
                    category: AuditCategory.Auth,
                    action: "PasswordLogin",
                    outcome: AuditOutcome.Failure,
                    failureReason: "InvalidCredentials",
                    provider: "password"
                ));
                return Unauthorized();
            }

            var user = await authService.GetUserAsync(userId);
            if (user is null)
            {
                await audit.LogActionAsync(BuildEvent(
                    user: userId,
                    category: AuditCategory.Auth,
                    action: "PasswordLogin",
                    outcome: AuditOutcome.Failure,
                    failureReason: "UserNotFound",
                    provider: "password"
                ));
                return Unauthorized();
            }

            var access = tokenService.GenerateAccessToken(user);
            var refresh = tokenService.GenerateRefreshToken();
            await tokenService.StoreRefreshTokenAsync(user.Id, refresh, ip);

            var minutes = int.TryParse(config["Jwt:AccessTokenMinutes"], out var m) ? m : 15;
            await audit.LogActionAsync(BuildEvent(
                user: user.Id,
                category: AuditCategory.Token,
                action: "TokenIssue",
                outcome: AuditOutcome.Success,
                provider: "password",
                tokenType: "access+refresh",
                tokenExpiresAtUtc: DateTime.UtcNow.AddMinutes(minutes),
                meta: new() { ["Flow"] = "PasswordLogin", ["CorrelationId"] = corr }
            ));

            return Ok(BuildTokenResponse(access, refresh));
        }

        // ---------- FIREBASE (Google/Apple/MSFT/Facebook via Firebase) ----------
        [HttpPost("firebase/login")]
        public async Task<ActionResult<TokenResponse>> LoginWithFirebase([FromBody] FirebaseLoginRequest req)
        {
            if (!ModelState.IsValid)
            {
                await audit.LogActionAsync(BuildEvent(
                    user: null,
                    category: AuditCategory.Auth,
                    action: "FirebaseLogin",
                    outcome: AuditOutcome.Failure,
                    failureReason: "InvalidRequest",
                    provider: "firebase"
                ));
                return ValidationProblem(ModelState);
            }

            var (ip, _, corr) = Ctx();

            var res = await authService.ValidateFirebaseIdTokenAsync(req.IdToken);
            if (res is null)
            {
                await audit.LogActionAsync(BuildEvent(
                    user: null,
                    category: AuditCategory.Auth,
                    action: "FirebaseLogin",
                    outcome: AuditOutcome.Failure,
                    failureReason: "InvalidFirebaseToken",
                    provider: "firebase"
                ));
                return Unauthorized();
            }

            var user = await authService.GetOrCreateUserFromFirebaseAsync(res);
            if (user is null)
            {
                await audit.LogActionAsync(BuildEvent(
                    user: res.UserId,
                    category: AuditCategory.Auth,
                    action: "FirebaseLogin",
                    outcome: AuditOutcome.Failure,
                    failureReason: "UserMappingFailed",
                    provider: res.Provider ?? "firebase"
                ));
                return Unauthorized();
            }

            var access = tokenService.GenerateAccessToken(user);
            var refresh = tokenService.GenerateRefreshToken();
            await tokenService.StoreRefreshTokenAsync(user.Id, refresh, ip);

            var minutes = int.TryParse(config["Jwt:AccessTokenMinutes"], out var m) ? m : 15;
            await audit.LogActionAsync(BuildEvent(
                user: user.Id,
                category: AuditCategory.Token,
                action: "TokenIssue",
                outcome: AuditOutcome.Success,
                provider: res.Provider ?? "firebase",
                tokenType: "access+refresh",
                tokenExpiresAtUtc: DateTime.UtcNow.AddMinutes(minutes),
                meta: new() { ["FirebaseUid"] = res.FirebaseUid, ["CorrelationId"] = corr }
            ));

            return Ok(BuildTokenResponse(access, refresh));
        }

        // ---------- PASSKEY (Registration + Login) ----------
        [HttpPost("passkey/register")]
        public async Task<IActionResult> RegisterPasskey([FromBody] PasskeyRegistrationRequest req)
        {
            if (!ModelState.IsValid)
            {
                await audit.LogActionAsync(BuildEvent(
                    user: null,
                    category: AuditCategory.Auth,
                    action: "PasskeyRegistration",
                    outcome: AuditOutcome.Failure,
                    failureReason: "InvalidRequest",
                    provider: "passkey"
                ));
                return ValidationProblem(ModelState);
            }

            var challenge = await passkeyService.GenerateRegistrationChallengeAsync(req.UserId, req.UserName);
            if (challenge is null)
            {
                await audit.LogActionAsync(BuildEvent(
                    user: req.UserId,
                    category: AuditCategory.Auth,
                    action: "PasskeyRegistration",
                    outcome: AuditOutcome.Failure,
                    failureReason: "ChallengeGenerationFailed",
                    provider: "passkey"
                ));
                return BadRequest("Failed to generate passkey registration challenge.");
            }

            await audit.LogActionAsync(BuildEvent(
                user: req.UserId,
                category: AuditCategory.Auth,
                action: "PasskeyRegistration",
                outcome: AuditOutcome.Success,
                provider: "passkey"
            ));

            return Ok(challenge);
        }

        [HttpPost("passkey/login")]
        public async Task<ActionResult<TokenResponse>> LoginPasskey([FromBody] PasskeyResponse response)
        {
            var (ip, _, corr) = Ctx();

            if (!await passkeyService.ValidatePasskeyAsync(response))
            {
                await audit.LogActionAsync(BuildEvent(
                    user: response.UserHandle,
                    category: AuditCategory.Auth,
                    action: "PasskeyLogin",
                    outcome: AuditOutcome.Failure,
                    failureReason: "PasskeyValidationFailed",
                    provider: "passkey"
                ));
                return Unauthorized();
            }

            var user = await authService.GetUserAsync(response.UserHandle);
            if (user == null)
            {
                await audit.LogActionAsync(BuildEvent(
                    user: response.UserHandle,
                    category: AuditCategory.Auth,
                    action: "PasskeyLogin",
                    outcome: AuditOutcome.Failure,
                    failureReason: "UserNotFound",
                    provider: "passkey"
                ));
                return Unauthorized();
            }

            var access = tokenService.GenerateAccessToken(user);
            var refresh = tokenService.GenerateRefreshToken();
            await tokenService.StoreRefreshTokenAsync(user.Id, refresh, ip);

            var minutes = int.TryParse(config["Jwt:AccessTokenMinutes"], out var m) ? m : 15;
            await audit.LogActionAsync(BuildEvent(
                user: user.Id,
                category: AuditCategory.Token,
                action: "TokenIssue",
                outcome: AuditOutcome.Success,
                provider: "passkey",
                tokenType: "access+refresh",
                tokenExpiresAtUtc: DateTime.UtcNow.AddMinutes(minutes),
                meta: new() { ["Flow"] = "PasskeyLogin", ["CorrelationId"] = corr }
            ));

            return Ok(BuildTokenResponse(access, refresh));
        }

        // ---------- ISSUE (manual) ----------
        [HttpPost("tokens/issue")]
        public async Task<ActionResult<TokenResponse>> IssueToken([FromBody] TokenIssueRequest req)
        {
            if (!ModelState.IsValid)
            {
                await audit.LogActionAsync(BuildEvent(
                    user: req.UserId,
                    category: AuditCategory.Token,
                    action: "TokenIssue",
                    outcome: AuditOutcome.Failure,
                    failureReason: "InvalidRequest",
                    provider: "manual"
                ));
                return ValidationProblem(ModelState);
            }

            var (ip, _, corr) = Ctx();

            var user = await authService.GetUserAsync(req.UserId);
            if (user is null)
            {
                await audit.LogActionAsync(BuildEvent(
                    user: req.UserId,
                    category: AuditCategory.Token,
                    action: "TokenIssue",
                    outcome: AuditOutcome.Failure,
                    failureReason: "UserNotFound",
                    provider: "manual"
                ));
                return Unauthorized();
            }

            var access = tokenService.GenerateAccessToken(user);
            var refresh = tokenService.GenerateRefreshToken();
            await tokenService.StoreRefreshTokenAsync(user.Id, refresh, req.IpAddress ?? ip);

            var minutes = int.TryParse(config["Jwt:AccessTokenMinutes"], out var m) ? m : 15;
            await audit.LogActionAsync(BuildEvent(
                user: user.Id,
                category: AuditCategory.Token,
                action: "TokenIssue",
                outcome: AuditOutcome.Success,
                provider: "manual",
                tokenType: "access+refresh",
                tokenExpiresAtUtc: DateTime.UtcNow.AddMinutes(minutes),
                meta: new() { ["Flow"] = "ManualIssue", ["CorrelationId"] = corr }
            ));

            return Ok(BuildTokenResponse(access, refresh));
        }

        // ---------- REFRESH / REVOKE / VERIFY ----------
        [HttpPost("tokens/refresh")]
        public async Task<ActionResult<TokenResponse>> RefreshToken([FromBody] TokenRefreshRequest req)
        {
            if (!ModelState.IsValid)
            {
                await audit.LogActionAsync(BuildEvent(
                    user: req.UserId,
                    category: AuditCategory.Token,
                    action: "TokenRefresh",
                    outcome: AuditOutcome.Failure,
                    failureReason: "InvalidRequest",
                    tokenType: "refresh"
                ));
                return ValidationProblem(ModelState);
            }

            var (ip, _, corr) = Ctx();

            if (!await tokenService.ValidateRefreshTokenAsync(req.UserId, req.RefreshToken))
            {
                await audit.LogActionAsync(BuildEvent(
                    user: req.UserId,
                    category: AuditCategory.Token,
                    action: "TokenRefresh",
                    outcome: AuditOutcome.Failure,
                    failureReason: "InvalidRefreshToken",
                    tokenType: "refresh"
                ));
                return Unauthorized();
            }

            var user = await authService.GetUserAsync(req.UserId);
            if (user == null)
            {
                await audit.LogActionAsync(BuildEvent(
                    user: req.UserId,
                    category: AuditCategory.Token,
                    action: "TokenRefresh",
                    outcome: AuditOutcome.Failure,
                    failureReason: "UserNotFound",
                    tokenType: "refresh"
                ));
                return Unauthorized();
            }

            var newAccess = tokenService.GenerateAccessToken(user);
            var newRefresh = tokenService.GenerateRefreshToken();
            await tokenService.StoreRefreshTokenAsync(user.Id, newRefresh, ip);

            var minutes = int.TryParse(config["Jwt:AccessTokenMinutes"], out var m) ? m : 15;
            await audit.LogActionAsync(BuildEvent(
                user: user.Id,
                category: AuditCategory.Token,
                action: "TokenRefresh",
                outcome: AuditOutcome.Success,
                tokenType: "access+refresh",
                tokenExpiresAtUtc: DateTime.UtcNow.AddMinutes(minutes),
                meta: new() { ["CorrelationId"] = corr }
            ));

            return Ok(BuildTokenResponse(newAccess, newRefresh));
        }

        [HttpPost("tokens/revoke")]
        public async Task<IActionResult> Revoke([FromBody] TokenRevokeRequest req)
        {
            if (!ModelState.IsValid)
            {
                await audit.LogActionAsync(BuildEvent(
                    user: req.UserId,
                    category: AuditCategory.Token,
                    action: "TokenRevoke",
                    outcome: AuditOutcome.Failure,
                    failureReason: "InvalidRequest",
                    provider: "manual",
                    tokenType: "refresh"
                ));
                return ValidationProblem(ModelState);
            }

            var (ip, _, corr) = Ctx();

            await tokenService.RevokeRefreshTokenAsync(req.UserId, req.Reason ?? "Manual revocation");

            await audit.LogActionAsync(BuildEvent(
                user: req.UserId,
                category: AuditCategory.Token,
                action: "TokenRevoke",
                outcome: AuditOutcome.Success,
                provider: "manual",
                tokenType: "refresh",
                meta: new() { ["Reason"] = req.Reason ?? "Manual revocation", ["CorrelationId"] = corr }
            ));
            return Ok();
        }

        [HttpPost("tokens/verify")]
        public async Task<IActionResult> Verify([FromBody] TokenVerifyRequest req)
        {
            if (!ModelState.IsValid)
            {
                await audit.LogActionAsync(BuildEvent(
                    user: null,
                    category: AuditCategory.Token,
                    action: "TokenVerify",
                    outcome: AuditOutcome.Failure,
                    failureReason: "InvalidRequest",
                    tokenType: "access"
                ));
                return ValidationProblem(ModelState);
            }

            var userId = await authService.ValidateTokenAsync(req.Token);
            if (string.IsNullOrEmpty(userId))
            {
                await audit.LogActionAsync(BuildEvent(
                    user: null,
                    category: AuditCategory.Token,
                    action: "TokenVerify",
                    outcome: AuditOutcome.Failure,
                    failureReason: "InvalidAccessToken",
                    tokenType: "access"
                ));
                return Unauthorized();
            }

            await audit.LogActionAsync(BuildEvent(
                user: userId,
                category: AuditCategory.Token,
                action: "TokenVerify",
                outcome: AuditOutcome.Success,
                tokenType: "access"
            ));

            return Ok(new { valid = true, userId });
        }

        // ---------- Audit Event Builder ----------
        private AuditEvent BuildEvent(
            string? user,
            AuditCategory category,
            string action,
            AuditOutcome outcome,
            string? failureReason = null,
            string? provider = null,
            string? tokenType = null,
            DateTime? tokenExpiresAtUtc = null,
            Dictionary<string, string>? meta = null)
        {
            var method = HttpContext.Request.Method;
            var path = HttpContext.Request.Path.Value ?? string.Empty;
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var ua = HttpContext.Request.Headers.UserAgent.ToString();
            var corr = HttpContext.TraceIdentifier;

            return new AuditEvent
            {
                // original fields (kept for compatibility)
                User = user,
                Method = method,
                Path = path,
                Timestamp = DateTime.UtcNow,
                IpAddress = ip,
                UserAgent = ua,
                Outcome = outcome == AuditOutcome.Success ? "Success"
                    : failureReason is null ? "Failure" : $"Failure:{failureReason}",

                // structured
                OutcomeCode = outcome,
                FailureReason = failureReason,
                Category = category,
                Action = action,
                Provider = provider,
                TokenType = tokenType,
                TokenExpiresAtUtc = tokenExpiresAtUtc,
                CorrelationId = corr,
                Meta = meta
            };
        }
    }

    // ---------- DTOs ----------
    public sealed class PasswordLoginRequest
    {
        [Required, EmailAddress] public string Email { get; set; } = default!;
        [Required] public string Password { get; set; } = default!;
    }

    public sealed class FirebaseLoginRequest
    {
        [Required] public string IdToken { get; set; } = default!;
    }

    public sealed class PasskeyRegistrationRequest
    {
        [Required] public string UserId { get; set; } = default!;
        [Required] public string UserName { get; set; } = default!;
    }

    public sealed class TokenIssueRequest
    {
        [Required] public string UserId { get; set; } = default!;
        public string? IpAddress { get; set; }
    }

    public sealed class TokenRefreshRequest
    {
        [Required] public string UserId { get; set; } = default!;
        [Required] public string RefreshToken { get; set; } = default!;
    }

    public sealed class TokenRevokeRequest
    {
        [Required] public string UserId { get; set; } = default!;
        public string? Reason { get; set; }
    }

    public sealed class TokenVerifyRequest
    {
        [Required] public string Token { get; set; } = default!;
    }

    public sealed class TokenResponse
    {
        public string AccessToken { get; set; } = default!;
        public string RefreshToken { get; set; } = default!;
        public DateTime ExpiresAtUtc { get; set; }
        public string TokenType { get; set; } = "Bearer";
    }
}
