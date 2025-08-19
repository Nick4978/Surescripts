using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surescript.Api.Data;
using Surescript.Api.Data.Entities;

namespace Surescript.Api.Controllers
{
    /// <summary>
    /// Provides endpoints for managing patients and their prescriptions.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly SurescriptDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="PatientsController"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public PatientsController(SurescriptDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves a list of all patients.
        /// </summary>
        /// <returns>A list of patient records.</returns>
        /// <response code="200">Returns the list of patients.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Patient>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Patient>>> GetPatients()
            => await _context.Patients.ToListAsync();

        /// <summary>
        /// Retrieves a patient by their unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the patient.</param>
        /// <returns>The requested patient record if found.</returns>
        /// <response code="200">Returns the patient if found.</response>
        /// <response code="404">If the patient is not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Patient), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Patient>> GetPatient(string id)
        {
            var patient = await _context.Patients.FindAsync(id);
            return patient == null ? NotFound() : patient;
        }

        /// <summary>
        /// Creates a new patient record.
        /// </summary>
        /// <param name="patient">The patient information to create.</param>
        /// <returns>The created patient record.</returns>
        /// <response code="201">Returns the newly created patient.</response>
        /// <response code="400">If the input data is invalid.</response>
        [HttpPost]
        [ProducesResponseType(typeof(Patient), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Patient>> CreatePatient(Patient patient)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetPatient), new { id = patient.Id }, patient);
        }

        /// <summary>
        /// Updates an existing patient record.
        /// </summary>
        /// <param name="id">The unique identifier of the patient to update.</param>
        /// <param name="patient">The updated patient information.</param>
        /// <returns>No content if the update is successful.</returns>
        /// <response code="204">Patient updated successfully.</response>
        /// <response code="400">If the ID in the URL does not match the patient object.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdatePatient(int id, Patient patient)
        {
            if (id != patient.Id) return BadRequest();
            _context.Entry(patient).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Deletes a patient record.
        /// </summary>
        /// <param name="id">The unique identifier of the patient to delete.</param>
        /// <returns>No content if the deletion is successful.</returns>
        /// <response code="204">Patient deleted successfully.</response>
        /// <response code="404">If the patient is not found.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletePatient(string id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Retrieves all prescriptions associated with a patient.
        /// </summary>
        /// <param name="id">The unique identifier of the patient.</param>
        /// <returns>A list of prescriptions belonging to the specified patient.</returns>
        /// <response code="200">Returns the patient's prescriptions.</response>
        [HttpGet("{id}/prescriptions")]
        [ProducesResponseType(typeof(IEnumerable<Prescription>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Prescription>>> GetPatientPrescriptions(string id)
        {
            var prescriptions = await _context.Prescriptions
                                              .Where(p => p.PatientId == id)
                                              .ToListAsync();
            return prescriptions;
        }
    }
}
