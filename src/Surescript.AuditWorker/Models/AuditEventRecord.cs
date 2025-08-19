using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Surescript.AuditWorker.Models
{
    /// <summary>
    /// Represents a single audit event record persisted in the database.
    /// </summary>
    public class AuditEventRecord
    {
        /// <summary>
        /// Gets or sets the unique identifier for the audit record.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the username associated with the request (if available).
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// Gets or sets the HTTP method used in the request (e.g., GET, POST).
        /// </summary>
        public string Method { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the path of the requested API endpoint.
        /// </summary>
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the timestamp (UTC) when the event occurred.
        /// </summary>
        public DateTime TimestampUtc { get; set; }

        /// <summary>
        /// Gets or sets the originating IP address of the request.
        /// </summary>
        public string? IpAddress { get; set; }

        /// <summary>
        /// Gets or sets the user agent string from the request.
        /// </summary>
        public string? UserAgent { get; set; }

        public string? OutcomeCode { get; set; }         // "Success" / "Failure"
        public string? FailureReason { get; set; }

        // Classification
        public string? Category { get; set; }            // Auth / Token / System
        public string? Action { get; set; }              // PasswordLogin / TokenIssue / ...
        public string? Provider { get; set; }            // password / firebase:google / passkey

        // Token metadata (no secrets)
        public string? TokenType { get; set; }           // access / refresh / access+refresh
        public DateTime? TokenExpiresAtUtc { get; set; }

        // Correlation
        public string? CorrelationId { get; set; }

        /// <summary>
        /// Gets or sets the raw JSON content of the audit event for traceability.
        /// </summary>
        public string RawJson { get; set; } = string.Empty;

        /// <summary>Small, structured metadata. DO NOT store PHI or raw tokens.</summary>
        public Dictionary<string, string>? Meta { get; set; }
    }
}
