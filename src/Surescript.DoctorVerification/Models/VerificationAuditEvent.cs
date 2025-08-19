namespace Surescript.DoctorVerification.Models
{
    /// <summary>
    /// Represents an audit event for doctor verification operations.
    /// Used for compliance and traceability logging.
    /// </summary>
    public class VerificationAuditEvent
    {
        /// <summary>
        /// Gets or sets the type of audit event.
        /// Defaults to <c>"DoctorVerification"</c>.
        /// </summary>
        public string EventType { get; set; } = "DoctorVerification";

        /// <summary>
        /// Gets or sets the name of the source system used for verification 
        /// (e.g., "CAQH", "NPPES", "LexisNexis").
        /// </summary>
        public string SourceSystem { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the provider being verified.
        /// </summary>
        public string ProviderName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the unique identifier used for verification (e.g., NPI or CAQH ID).
        /// </summary>
        public string Identifier { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the verification status (e.g., "Verified", "Failed").
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the timestamp (in UTC) of when the verification request was processed.
        /// Defaults to <see cref="DateTime.UtcNow"/>.
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the username or system name that initiated the request.
        /// </summary>
        public string RequestedBy { get; set; } = string.Empty;
    }
}