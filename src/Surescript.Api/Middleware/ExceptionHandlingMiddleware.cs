using Surescript.Shared.Models;
using Surescript.Shared.Services;
using System.Net;
using System.Text.Json;

namespace Surescript.Api.Middleware
{
    /// <summary>
    /// Middleware that provides centralized exception handling for unhandled exceptions.
    /// Logs errors and returns a standardized JSON response to the client.
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IWebHostEnvironment _env;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExceptionHandlingMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next middleware in the HTTP request pipeline.</param>
        /// <param name="logger">The logger used to capture exception details.</param>
        /// <param name="env">The current web hosting environment (used for detailed error output in development).</param>
        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IWebHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        /// <summary>
        /// Handles exceptions thrown during request processing and writes a standardized error response.
        /// </summary>
        /// <param name="context">The HTTP context for the current request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task InvokeAsync(HttpContext context, IAuditService  auditService)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var ip = context.Connection.RemoteIpAddress?.ToString();
                var ua = context.Request.Headers.UserAgent.ToString();

                _logger.LogError(ex, "Unhandled exception occurred.");


                // Log the exception as an audit event
                await auditService.LogActionAsync(new AuditEvent
                {
                    Category = AuditCategory.System,
                    Action = "UnhandledException",
                    Outcome = "Failure",
                    FailureReason = ex.GetType().Name,
                    IpAddress = ip,
                    UserAgent = ua,
                    CorrelationId = context.TraceIdentifier
                });

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                var response = new
                {
                    Message = "An unexpected error occurred.",
                    Detail = _env.IsDevelopment() ? ex.ToString() : null
                };

                var json = JsonSerializer.Serialize(response);
                await context.Response.WriteAsync(json);
            }
        }
    }
}
