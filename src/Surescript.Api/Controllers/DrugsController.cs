using Microsoft.AspNetCore.Mvc;
using Surescript.Api.Models;
using Surescript.Auth.Interfaces;
using Surescript.DrugDatabase.Models;

namespace Surescript.Api.Controllers
{
    /// <summary>
    /// Provides endpoints for retrieving drug information.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DrugsController : ControllerBase
    {
        private readonly IAuthService _auth;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProvidersController"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        /// <param name="auth">The auth service for ensuring authorization to the endpoints.</param>
        public DrugsController(IAuthService auth)
        {
            _auth = auth;
        }

        /// <summary>
        /// Retrieves drug information by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the drug.</param>
        /// <returns>
        /// A <see cref="DrugInfoResponse"/> containing the drug name, strength, form, and manufacturer.
        /// </returns>
        /// <response code="200">Returns the drug information successfully.</response>
        /// <response code="404">If the drug with the given ID is not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(DrugInfoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<DrugInfoResponse> GetDrug(string id)
        {
            // TODO: Replace with real lookup logic
            return new DrugInfoResponse
            {
                DrugName = "Example Drug",
                Strength = "500mg",
                Form = "Tablet",
                Manufacturer = "Pharma Inc."
            };
        }
    }
}