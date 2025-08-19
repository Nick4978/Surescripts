using Microsoft.AspNetCore.Mvc;
using Surescript.AuthServer.Interfaces;
using Surescript.DoctorVerification.Models;
using Surescript.DoctorVerification.Services;
using Surescript.DoctorVerification.SwaggerExamples;
using Swashbuckle.AspNetCore.Annotations;
using Swashbuckle.AspNetCore.Filters;

namespace Surescript.DoctorVerification.Controllers
{
    /// <summary>
    /// Provides endpoints for verifying doctors or clinics using multiple external verification systems
    /// (NPPES, CAQH ProView, and LexisNexis).
    /// </summary>
    [ApiController]
    [Route("verify")]
    public class DoctorVerificationController : ControllerBase
    {
        private readonly IAuthService _auth;
        private readonly INppesService _nppesService;
        private readonly ICaqhService _caqhService;
        private readonly ILexisNexisService _lexisNexisService;
        private readonly IAuditPublisher _auditPublisher;

        /// <summary>
        /// Initializes a new instance of the <see cref="DoctorVerificationController"/> class.
        /// </summary>
        /// <param name="nppesService">The NPPES verification service.</param>
        /// <param name="caqhService">The CAQH verification service.</param>
        /// <param name="lexisNexisService">The LexisNexis verification service.</param>
        /// <param name="auditPublisher">The audit publisher for recording verification activity.</param>
        /// <param name="auth">The auth service for ensuring authorization to the endpoints.</param>
        public DoctorVerificationController(
            INppesService nppesService,
            ICaqhService caqhService,
            ILexisNexisService lexisNexisService,
            IAuditPublisher auditPublisher,
            IAuthService auth)
        {
            _auth = auth;
            _nppesService = nppesService;
            _caqhService = caqhService;
            _lexisNexisService = lexisNexisService;
            _auditPublisher = auditPublisher;
        }


        /// <summary>
        /// Verifies a doctor or clinic using the NPPES NPI registry.
        /// </summary>
        /// <param name="request">The verification request containing the NPI identifier.</param>
        /// <returns>The verification result indicating success or failure.</returns>
        [HttpPost("npi")]
        [SwaggerRequestExample(typeof(DoctorVerificationRequest), typeof(NpiRequestExample))]
        [ProducesResponseType(typeof(DoctorVerificationResult), StatusCodes.Status200OK)]
        public async Task<ActionResult<DoctorVerificationResult>> VerifyByNpi([FromHeader(Name = "Authorization")] string? bearerToken, [FromBody] DoctorVerificationRequest request)
        {
            if (string.IsNullOrWhiteSpace(bearerToken) || !bearerToken.StartsWith("Bearer "))
                return Unauthorized("Missing or invalid token");

            var token = bearerToken["Bearer ".Length..].Trim();
            var userId = await _auth.ValidateTokenAsync(token);
            if (userId == null)
                return Unauthorized("Token validation failed");

            var result = await _nppesService.VerifyNpiAsync(request.Npi);
            await _auditPublisher.PublishAsync(new VerificationAuditEvent
            {
                SourceSystem = "NPPES",
                ProviderName = result.ProviderName,
                Identifier = request.Npi,
                Status = result.IsVerified ? "Verified" : "Failed",
                RequestedBy = User?.Identity?.Name ?? "system"
            });
            return Ok(result);
        }

        /// <summary>
        /// Verifies doctor or clinic credentials using CAQH ProView.
        /// </summary>
        /// <param name="request">The verification request containing the CAQH identifier.</param>
        /// <returns>The verification result indicating success or failure.</returns>
        [HttpPost("caqh")]
        [SwaggerRequestExample(typeof(DoctorVerificationRequest), typeof(CaqhRequestExample))]
        [ProducesResponseType(typeof(DoctorVerificationResult), StatusCodes.Status200OK)]
        public async Task<ActionResult<DoctorVerificationResult>> VerifyByCaqh([FromBody] DoctorVerificationRequest request)
        {
            var result = await _caqhService.VerifyCaqhAsync(request.CaqhId);
            await _auditPublisher.PublishAsync(new VerificationAuditEvent
            {
                SourceSystem = "CAQH",
                ProviderName = result.ProviderName,
                Identifier = request.CaqhId,
                Status = result.IsVerified ? "Verified" : "Failed",
                RequestedBy = User?.Identity?.Name ?? "system"
            });
            return Ok(result);
        }

        /// <summary>
        /// Performs a LexisNexis background check on the provider.
        /// </summary>
        /// <param name="request">The verification request containing license and background details.</param>
        /// <returns>The verification result indicating success or failure.</returns>
        [HttpPost("background")]
        [SwaggerRequestExample(typeof(DoctorVerificationRequest), typeof(BackgroundRequestExample))]
        [ProducesResponseType(typeof(DoctorVerificationResult), StatusCodes.Status200OK)]
        public async Task<ActionResult<DoctorVerificationResult>> VerifyBackground([FromBody] DoctorVerificationRequest request)
        {
            var result = await _lexisNexisService.VerifyBackgroundAsync(request);
            await _auditPublisher.PublishAsync(new VerificationAuditEvent
            {
                SourceSystem = "LexisNexis",
                ProviderName = result.ProviderName,
                Identifier = request.LicenseNumber,
                Status = result.IsVerified ? "Verified" : "Failed",
                RequestedBy = User?.Identity?.Name ?? "system"
            });
            return Ok(result);
        }
    }
}
