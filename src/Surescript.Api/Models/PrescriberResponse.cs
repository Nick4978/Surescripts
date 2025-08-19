namespace Surescript.Api.Models
{
    /// <summary>
    /// Represents the response returned when retrieving prescriber information.
    /// </summary>
    public class PrescriberResponse
    {
        /// <summary>
        /// Gets or sets the name of the prescriber.
        /// </summary>
        public string PrescriberName { get; set; }

        /// <summary>
        /// Gets or sets the National Provider Identifier (NPI) of the prescriber.
        /// </summary>
        public string Npi { get; set; }

        /// <summary>
        /// Gets or sets the address of the prescriber.
        /// </summary>
        public string Address { get; set; }
    }
}