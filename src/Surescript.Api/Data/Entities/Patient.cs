namespace Surescript.Api.Data.Entities
{
    /// <summary>
    /// Represents a patient within the healthcare system.
    /// </summary>
    public class Patient
    {
        /// <summary>
        /// Gets or sets the unique identifier for the patient.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the patient's first name.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the patient's last name.
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the patient's date of birth.
        /// </summary>
        public DateTime DateOfBirth { get; set; }
    }
}