namespace Surescript.Api.Models
{
    /// <summary>
    /// Represents the request payload for creating a new prescription.
    /// </summary>
    public class PrescriptionCreateRequest
    {
        /// <summary>
        /// Gets or sets the unique identifier of the patient receiving the prescription.
        /// </summary>
        public string PatientId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the prescribed drug.
        /// </summary>
        public string DrugId { get; set; }

        /// <summary>
        /// Gets or sets the quantity of the drug to be dispensed.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Gets or sets the number of refills allowed for this prescription.
        /// </summary>
        public int Refills { get; set; }
    }
}