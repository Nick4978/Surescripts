namespace Surescript.Api.Data.Entities
{
    /// <summary>
    /// Represents a pharmacy that can dispense prescriptions and interact with providers.
    /// </summary>
    public class Pharmacy
    {
        /// <summary>
        /// Gets or sets the unique identifier for the pharmacy.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the pharmacy.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the street address of the pharmacy.
        /// </summary>
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the city in which the pharmacy is located.
        /// </summary>
        public string City { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the state in which the pharmacy is located.
        /// </summary>
        public string State { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the postal ZIP code of the pharmacy.
        /// </summary>
        public string ZipCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the primary contact phone number of the pharmacy.
        /// </summary>
        public string Phone { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the fax number of the pharmacy.
        /// </summary>
        public string Fax { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the email address of the pharmacy.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the primary contact person for the pharmacy.
        /// </summary>
        public string Contact { get; set; } = string.Empty;
    }
}