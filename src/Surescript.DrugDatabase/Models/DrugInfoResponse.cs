namespace Surescript.DrugDatabase.Models
{
    /// <summary>
    /// Represents the response returned when retrieving drug information.
    /// </summary>
    public class DrugInfoResponse
    {
        /// <summary>
        /// Gets or sets the name of the drug.
        /// </summary>
        public string DrugName { get; set; }

        /// <summary>
        /// Gets or sets the strength or dosage concentration of the drug (e.g., "500mg").
        /// </summary>
        public string Strength { get; set; }

        /// <summary>
        /// Gets or sets the physical form of the drug (e.g., tablet, capsule, liquid).
        /// </summary>
        public string Form { get; set; }

        /// <summary>
        /// Gets or sets the name of the manufacturer of the drug.
        /// </summary>
        public string Manufacturer { get; set; }
    }
}