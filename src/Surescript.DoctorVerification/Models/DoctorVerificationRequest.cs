namespace Surescript.DoctorVerification.Models
{
    /// <summary>
    /// Represents the input request data required for verifying a doctor or clinic
    /// using one or more external verification systems.
    /// </summary>
    public class DoctorVerificationRequest
    {
        /// <summary>
        /// Gets or sets the National Provider Identifier (NPI) of the provider.
        /// Used primarily for NPPES registry lookups.
        /// </summary>
        public string Npi { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the CAQH identifier of the provider.
        /// Used for credential verification via CAQH ProView.
        /// </summary>
        public string CaqhId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the first name of the provider.
        /// May be required for LexisNexis or other background checks.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the last name of the provider.
        /// May be required for LexisNexis or other background checks.
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the provider's date of birth, if applicable.
        /// </summary>
        public string DateOfBirth { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the provider's medical license number.
        /// Typically used in state-specific or LexisNexis verifications.
        /// </summary>
        public string LicenseNumber { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the state in which the provider is licensed.
        /// </summary>
        public string State { get; set; } = string.Empty;
    }
}