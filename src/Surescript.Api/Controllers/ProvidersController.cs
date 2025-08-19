using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surescript.Api.Data;
using Surescript.Api.Data.Entities;

namespace Surescript.Api.Controllers
{
    /// <summary>
    /// Provides endpoints for managing healthcare providers.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProvidersController : ControllerBase
    {
        private readonly SurescriptDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProvidersController"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public ProvidersController(SurescriptDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all providers.
        /// </summary>
        /// <returns>A list of healthcare providers.</returns>
        /// <response code="200">Returns the list of providers.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Provider>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Provider>>> GetProviders()
            => await _context.Providers.ToListAsync();

        /// <summary>
        /// Retrieves a provider by their unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the provider.</param>
        /// <returns>The requested provider record if found.</returns>
        /// <response code="200">Returns the provider if found.</response>
        /// <response code="404">If the provider is not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Provider), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Provider>> GetProvider(string id)
        {
            var provider = await _context.Providers.FindAsync(id);
            return provider == null ? NotFound() : provider;
        }

        /// <summary>
        /// Creates a new provider record.
        /// </summary>
        /// <param name="provider">The provider information to create.</param>
        /// <returns>The created provider record.</returns>
        /// <response code="201">Returns the newly created provider.</response>
        /// <response code="400">If the input data is invalid.</response>
        [HttpPost]
        [ProducesResponseType(typeof(Provider), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Provider>> CreateProvider(Provider provider)
        {
            _context.Providers.Add(provider);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProvider), new { id = provider.Id }, provider);
        }

        /// <summary>
        /// Updates an existing provider record.
        /// </summary>
        /// <param name="id">The unique identifier of the provider to update.</param>
        /// <param name="provider">The updated provider information.</param>
        /// <returns>No content if the update is successful.</returns>
        /// <response code="204">Provider updated successfully.</response>
        /// <response code="400">If the ID in the URL does not match the provider object.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateProvider(int id, Provider provider)
        {
            if (id != provider.Id) return BadRequest();
            _context.Entry(provider).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Deletes a provider record.
        /// </summary>
        /// <param name="id">The unique identifier of the provider to delete.</param>
        /// <returns>No content if the deletion is successful.</returns>
        /// <response code="204">Provider deleted successfully.</response>
        /// <response code="404">If the provider is not found.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteProvider(string id)
        {
            var provider = await _context.Providers.FindAsync(id);
            if (provider == null) return NotFound();
            _context.Providers.Remove(provider);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
