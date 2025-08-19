using Surescript.Shared.Services;
using Surescript.Shared.Models;

namespace Surescript.Api.Middleware
{
    /// <summary>
    /// Middleware that captures HTTP request information and logs it as an audit event.
    /// </summary>
    public class AuditLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IAuditService _auditService;
        private readonly ILogger<AuditLoggingMiddleware> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLoggingMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next middleware in the pipeline.</param>
        /// <param name="auditService">The audit service used to log the audit event.</param>
        /// <param name="logger">The logger for capturing middleware-related events.</param>
        public AuditLoggingMiddleware(RequestDelegate next, IAuditService auditService, ILogger<AuditLoggingMiddleware> logger)
        {
            _next = next;
            _auditService = auditService;
            _logger = logger;
        }

        /// <summary>
        /// Invokes the middleware to log the HTTP request as an audit event before continuing to the next component.
        /// </summary>
        /// <param name="context">The current HTTP context.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            var auditEvent = new AuditEvent
            {
                User = context.User?.Identity?.Name ?? "anonymous",
                Path = context.Request.Path,
                Method = context.Request.Method,
                Timestamp = DateTime.UtcNow,
                IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                UserAgent = context.Request.Headers["User-Agent"].ToString()
            };

            try
            {
                await _auditService.LogActionAsync(auditEvent);
                _logger.LogInformation("Audit event sent to Service Bus: {@AuditEvent}", auditEvent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send audit event.");
            }

            await _next(context);
        }
    }
}
