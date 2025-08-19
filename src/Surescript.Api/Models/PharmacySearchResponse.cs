namespace Surescript.Api.Models
{
    /// <summary>
    /// Represents the response returned when searching for pharmacies.
    /// </summary>
    public class PharmacySearchResponse
    {
        /// <summary>
        /// Gets or sets the name of the pharmacy.
        /// </summary>
        public string PharmacyName { get; set; }

        /// <summary>
        /// Gets or sets the street address of the pharmacy.
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Gets or sets the primary contact phone number of the pharmacy.
        /// </summary>
        public string Phone { get; set; }
    }
}