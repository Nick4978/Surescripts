namespace Surescript.Api.Data.Entities
{
    /// <summary>
    /// Represents a prescription issued by a healthcare provider to a patient.
    /// </summary>
    public class Prescription
    {
        /// <summary>
        /// Gets or sets the unique identifier for the prescription.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the prescribing provider.
        /// </summary>
        public string ProviderId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the unique identifier of the patient receiving the prescription.
        /// </summary>
        public string PatientId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the drug prescribed.
        /// </summary>
        public string DrugName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the prescribed dosage instructions for the drug.
        /// </summary>
        public string Dosage { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the date the prescription was created or issued.
        /// </summary>
        public DateTime DatePrescribed { get; set; }
    }
}