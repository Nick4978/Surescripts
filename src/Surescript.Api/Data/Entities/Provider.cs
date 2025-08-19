namespace Surescript.Api.Data.Entities
{
    /// <summary>
    /// Represents a healthcare provider, such as a doctor, nurse practitioner, or other prescriber.
    /// </summary>
    public class Provider
    {
        /// <summary>
        /// Gets or sets the unique identifier for the provider.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the full name of the provider.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the National Provider Identifier (NPI) of the provider.
        /// </summary>
        public string Npi { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the specialty or field of practice of the provider.
        /// </summary>
        public string Specialty { get; set; } = string.Empty;
    }
}