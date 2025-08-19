using Microsoft.AspNetCore.Mvc.Filters;
using Surescript.Shared.Models;
using Surescript.Shared.Services;

/// <summary>
/// An action filter that logs HTTP requests and responses for auditing purposes.
/// </summary>
public class ApiAuditFilter : IActionFilter
{
    private readonly IAuditService _auditService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApiAuditFilter"/> class.
    /// </summary>
    /// <param name="auditService">The audit service responsible for persisting audit events.</param>
    public ApiAuditFilter(IAuditService auditService)
    {
        _auditService = auditService;
    }

    /// <summary>
    /// Called before the action executes. No pre-action auditing is performed in this implementation.
    /// </summary>
    /// <param name="context">The action executing context.</param>
    public void OnActionExecuting(ActionExecutingContext context)
    {
        // No pre-action logic required at this time
    }

    /// <summary>
    /// Called after the action executes to log details about the HTTP request.
    /// </summary>
    /// <param name="context">The action executed context.</param>
    public void OnActionExecuted(ActionExecutedContext context)
    {
        var log = new AuditEvent
        {
            Timestamp = DateTime.UtcNow,
            Method = context.HttpContext.Request.Method,
            Path = context.HttpContext.Request.Path,
            IpAddress = context.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            User = context.HttpContext.User?.Identity?.Name ?? "anonymous",
            UserAgent = context.HttpContext.Request.Headers["User-Agent"].ToString(),
        };

        // Log audit event asynchronously
        _auditService.LogActionAsync(log).ConfigureAwait(false);
    }
}