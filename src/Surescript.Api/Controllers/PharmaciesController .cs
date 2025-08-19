using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surescript.Api.Data;
using Surescript.Api.Data.Entities;

namespace Surescript.Api.Controllers
{
    /// <summary>
    /// Provides endpoints for managing pharmacies.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PharmaciesController : ControllerBase
    {
        private readonly SurescriptDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="PharmaciesController"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public PharmaciesController(SurescriptDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves a list of all pharmacies.
        /// </summary>
        /// <returns>A list of pharmacies.</returns>
        /// <response code="200">Returns the list of pharmacies.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Pharmacy>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Pharmacy>>> GetPharmacies()
            => await _context.Pharmacies.ToListAsync();

        /// <summary>
        /// Retrieves a pharmacy by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the pharmacy.</param>
        /// <returns>The requested pharmacy if found.</returns>
        /// <response code="200">Returns the pharmacy if found.</response>
        /// <response code="404">If the pharmacy is not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Pharmacy), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Pharmacy>> GetPharmacy(int id)
        {
            var pharmacy = await _context.Pharmacies.FindAsync(id);
            return pharmacy == null ? NotFound() : pharmacy;
        }

        /// <summary>
        /// Creates a new pharmacy record.
        /// </summary>
        /// <param name="pharmacy">The pharmacy information to create.</param>
        /// <returns>The created pharmacy record.</returns>
        /// <response code="201">Returns the newly created pharmacy.</response>
        /// <response code="400">If the input data is invalid.</response>
        [HttpPost]
        [ProducesResponseType(typeof(Pharmacy), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Pharmacy>> CreatePharmacy(Pharmacy pharmacy)
        {
            _context.Pharmacies.Add(pharmacy);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetPharmacy), new { id = pharmacy.Id }, pharmacy);
        }

        /// <summary>
        /// Updates an existing pharmacy record.
        /// </summary>
        /// <param name="id">The unique identifier of the pharmacy to update.</param>
        /// <param name="pharmacy">The updated pharmacy information.</param>
        /// <returns>No content if the update is successful.</returns>
        /// <response code="204">Pharmacy updated successfully.</response>
        /// <response code="400">If the ID in the URL does not match the pharmacy object.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdatePharmacy(int id, Pharmacy pharmacy)
        {
            if (id != pharmacy.Id) return BadRequest();
            _context.Entry(pharmacy).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Deletes a pharmacy record.
        /// </summary>
        /// <param name="id">The unique identifier of the pharmacy to delete.</param>
        /// <returns>No content if the deletion is successful.</returns>
        /// <response code="204">Pharmacy deleted successfully.</response>
        /// <response code="404">If the pharmacy is not found.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletePharmacy(int id)
        {
            var pharmacy = await _context.Pharmacies.FindAsync(id);
            if (pharmacy == null) return NotFound();
            _context.Pharmacies.Remove(pharmacy);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
