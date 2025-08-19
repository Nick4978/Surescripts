using Microsoft.AspNetCore.Mvc;
using Surescript.AuthServer.Services;

namespace Surescript.AuthServer.Controllers
{
    [ApiController]
    [Route("health/audit")]
    public class AuditHealthController(AuditQueueHealthService healthService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var (ok, message) = await healthService.CheckAsync();
            return ok ? Ok(new { status = "Healthy", message })
                : StatusCode(503, new { status = "Unhealthy", message });
        }
    }
}