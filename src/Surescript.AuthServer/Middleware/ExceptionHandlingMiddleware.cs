using Surescript.Shared.Models;
using Surescript.Shared.Services;

namespace Surescript.AuthServer.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IAuditService _audit;

        public ExceptionHandlingMiddleware(RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            IAuditService audit) // inject
        {
            _next = next;
            _logger = logger;
            _audit = audit;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                // existing logging...
                _logger.LogError(ex, "Unhandled exception");

                // audit event (no PHI, no payload)
                var evt = new AuditEvent
                {
                    User = context.User?.Identity?.Name,
                    Method = context.Request.Method,
                    Path = context.Request.Path.Value ?? string.Empty,
                    Timestamp = DateTime.UtcNow,
                    IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                    UserAgent = context.Request.Headers.UserAgent.ToString(),
                    Outcome = $"Failure:{ex.GetType().Name}",

                    OutcomeCode = AuditOutcome.Failure,
                    Category = AuditCategory.System,
                    Action = "UnhandledException",
                    FailureReason = ex.GetType().Name,
                    CorrelationId = context.TraceIdentifier
                };

                try
                {
                    await _audit.LogActionAsync(evt);
                }
                catch (Exception auditEx)
                {
                    _logger.LogWarning(auditEx, "Failed to publish audit event for unhandled exception.");
                }

                // existing error response handling...
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new { error = "Internal Server Error" });
            }
        }
    }
}
