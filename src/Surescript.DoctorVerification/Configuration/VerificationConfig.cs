namespace Surescript.DoctorVerification.Configuration
{
    /// <summary>
    /// Represents configuration settings for doctor verification integrations.
    /// Contains sub-configurations for NPPES, CAQH, and LexisNexis services.
    /// </summary>
    public class VerificationConfig
    {
        /// <summary>
        /// Gets or sets the NPPES (National Plan and Provider Enumeration System) configuration.
        /// </summary>
        public NppesConfig Nppes { get; set; } = new();

        /// <summary>
        /// Gets or sets the CAQH (Council for Affordable Quality Healthcare) configuration.
        /// </summary>
        public CaqhConfig Caqh { get; set; } = new();

        /// <summary>
        /// Gets or sets the LexisNexis provider verification configuration.
        /// </summary>
        public LexisNexisConfig LexisNexis { get; set; } = new();
    }

    /// <summary>
    /// Represents configuration settings for accessing the NPPES API.
    /// </summary>
    public class NppesConfig
    {
        /// <summary>
        /// Gets or sets the base URL for the NPPES API.
        /// </summary>
        public string BaseUrl { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents configuration settings for accessing the CAQH API.
    /// </summary>
    public class CaqhConfig
    {
        /// <summary>
        /// Gets or sets the base URL for the CAQH API.
        /// </summary>
        public string BaseUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the API key required for authenticating with the CAQH API.
        /// </summary>
        public string ApiKey { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents configuration settings for accessing the LexisNexis provider verification API.
    /// </summary>
    public class LexisNexisConfig
    {
        /// <summary>
        /// Gets or sets the base URL for the LexisNexis API.
        /// </summary>
        public string BaseUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the API key required for authenticating with the LexisNexis API.
        /// </summary>
        public string ApiKey { get; set; } = string.Empty;
    }
}
