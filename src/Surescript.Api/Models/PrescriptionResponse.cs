namespace Surescript.Api.Models
{
    /// <summary>
    /// Represents the response returned after creating or retrieving a prescription.
    /// </summary>
    public class PrescriptionResponse
    {
        /// <summary>
        /// Gets or sets the unique identifier of the prescription.
        /// </summary>
        public string PrescriptionId { get; set; }

        /// <summary>
        /// Gets or sets the current status of the prescription (e.g., "Active", "Completed", "Cancelled").
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the prescription was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}