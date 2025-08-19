using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surescript.Api.Data;
using Surescript.Api.Data.Entities;

namespace Surescript.Api.Controllers
{
    /// <summary>
    /// Provides endpoints for managing prescriptions.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PrescriptionsController : ControllerBase
    {
        private readonly SurescriptDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="PrescriptionsController"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public PrescriptionsController(SurescriptDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all prescriptions.
        /// </summary>
        /// <returns>A list of all prescriptions.</returns>
        /// <response code="200">Returns the list of prescriptions.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Prescription>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Prescription>>> GetPrescriptions()
            => await _context.Prescriptions.ToListAsync();

        /// <summary>
        /// Retrieves a prescription by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the prescription.</param>
        /// <returns>The requested prescription record if found.</returns>
        /// <response code="200">Returns the prescription if found.</response>
        /// <response code="404">If the prescription is not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Prescription), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Prescription>> GetPrescription(int id)
        {
            var prescription = await _context.Prescriptions.FindAsync(id);
            return prescription == null ? NotFound() : prescription;
        }

        /// <summary>
        /// Creates a new prescription record.
        /// </summary>
        /// <param name="prescription">The prescription information to create.</param>
        /// <returns>The created prescription record.</returns>
        /// <response code="201">Returns the newly created prescription.</response>
        /// <response code="400">If the input data is invalid.</response>
        [HttpPost]
        [ProducesResponseType(typeof(Prescription), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Prescription>> CreatePrescription(Prescription prescription)
        {
            _context.Prescriptions.Add(prescription);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetPrescription), new { id = prescription.Id }, prescription);
        }

        /// <summary>
        /// Updates an existing prescription record.
        /// </summary>
        /// <param name="id">The unique identifier of the prescription to update.</param>
        /// <param name="prescription">The updated prescription information.</param>
        /// <returns>No content if the update is successful.</returns>
        /// <response code="204">Prescription updated successfully.</response>
        /// <response code="400">If the ID in the URL does not match the prescription object.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdatePrescription(int id, Prescription prescription)
        {
            if (id != prescription.Id) return BadRequest();
            _context.Entry(prescription).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Deletes a prescription record.
        /// </summary>
        /// <param name="id">The unique identifier of the prescription to delete.</param>
        /// <returns>No content if the deletion is successful.</returns>
        /// <response code="204">Prescription deleted successfully.</response>
        /// <response code="404">If the prescription is not found.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletePrescription(int id)
        {
            var prescription = await _context.Prescriptions.FindAsync(id);
            if (prescription == null) return NotFound();
            _context.Prescriptions.Remove(prescription);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
