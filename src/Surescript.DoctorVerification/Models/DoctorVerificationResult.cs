namespace Surescript.DoctorVerification.Models
{
    /// <summary>
    /// Represents the response returned after verifying a doctor or clinic
    /// using one or more external verification systems.
    /// </summary>
    public class DoctorVerificationResult
    {
        /// <summary>
        /// Gets or sets a value indicating whether the provider was successfully verified.
        /// </summary>
        public bool IsVerified { get; set; }

        /// <summary>
        /// Gets or sets the full name of the provider returned by the verification source.
        /// </summary>
        public string ProviderName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the provider's specialty (e.g., family medicine, cardiology).
        /// </summary>
        public string Specialty { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the status of the verification (e.g., "Verified", "Failed", "Pending").
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the external source system that performed the verification
        /// (e.g., "NPPES", "CAQH", "LexisNexis").
        /// </summary>
        public string Source { get; set; } = string.Empty;
    }
}