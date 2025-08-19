namespace Surescript.Shared.Models
{

    /// <summary>
    /// Represents the possible outcomes of an audit operation.
    /// </summary>
    /// <remarks>Use this enumeration to indicate whether an audit operation was successful or
    /// failed.</remarks>
    public enum AuditOutcome { Success, Failure }
    
    /// <summary>
    /// Represents the category of an audit event.
    /// </summary>
    /// <remarks>Use this enumeration to specify the type of audit event being logged or processed. The
    /// categories include: <list type="bullet"> <item><term><see cref="Auth"/></term><description>Audit events related
    /// to authentication.</description></item> <item><term><see cref="Token"/></term><description>Audit events related
    /// to token generation or validation.</description></item> <item><term><see
    /// cref="System"/></term><description>Audit events related to system-level operations.</description></item>
    /// </list></remarks>
    public enum AuditCategory { Auth, Token, System }

    /// <summary>
    /// Defines the actions that can be performed on a token.
    /// </summary>
    /// <remarks>This enumeration represents the various operations that can be applied to a token, such as
    /// issuing, refreshing, revoking, or verifying its validity.</remarks>
    public enum TokenAction { Issue, Refresh, Revoke, Verify }

    /// <summary>
    /// Represents an audit event that captures details about an API request for logging and compliance purposes.
    /// </summary>
    public class AuditEvent
    {



        /// <summary>
        /// Gets or sets the username or identifier of the user making the request.
        /// </summary>
        public string? User { get; set; }

        /// <summary>
        /// Gets or sets the HTTP method used for the request (e.g., GET, POST, PUT, DELETE).
        /// </summary>
        public string Method { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the path of the requested endpoint.
        /// </summary>
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the timestamp of when the request occurred (in UTC).
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Gets or sets the originating IP address of the request.
        /// </summary>
        public string? IpAddress { get; set; }

        /// <summary>
        /// Gets or sets the user agent string from the request headers.
        /// </summary>
        public string? UserAgent { get; set; }

        /// <summary>
        /// Gets or sets the outcome string from the request.
        /// </summary>
        public string Outcome { get; set; } = string.Empty; // e.g. "Success", "Unauthorized", etc.


        // New (structured)
        public AuditOutcome? OutcomeCode { get; set; }        // Success/Failure
        public string? FailureReason { get; set; }            // e.g. InvalidCredentials, InvalidRefreshToken
        public AuditCategory? Category { get; set; }          // Auth, Token, System
        public string? Action { get; set; }                   // "PasswordLogin", "FirebaseLogin", "PasskeyLogin", "TokenIssue", ...
        public string? Provider { get; set; }                 // "password", "firebase:google", "passkey"

        // Token metadata (no secrets)
        public string? TokenType { get; set; }                // "access", "refresh", "access+refresh"
        public DateTime? TokenExpiresAtUtc { get; set; }

        // Correlation/trace
        public string? CorrelationId { get; set; }            // HttpContext.TraceIdentifier or X-Correlation-ID

        // Extension bag for extras (no PHI)
        public Dictionary<string, string>? Meta { get; set; }

    }
}