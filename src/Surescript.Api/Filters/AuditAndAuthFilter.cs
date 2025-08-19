using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Surescript.AuthServer.Interfaces;
using Surescript.Shared.Models;
using Surescript.Shared.Services;
using static System.Net.WebRequestMethods;

namespace Surescript.Shared.Filters
{
    public class AuditAndAuthFilter : IAsyncActionFilter
    {
        private readonly IAuthService _authService;
        private readonly IAuditService _auditService;

        public AuditAndAuthFilter(IAuthService authService, IAuditService auditService)
        {
            _authService = authService;
            _auditService = auditService;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var http = context.HttpContext;
            var headers = http.Request.Headers;
            var token = headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "");
            string? userId = null;

            // 🔍 Check for [AllowAnonymous]
            var isAnonymous = context.ActionDescriptor.EndpointMetadata
                .OfType<AllowAnonymousAttribute>().Any();

            // 🛡️ Validate Token if not anonymous
            if (!isAnonymous && !string.IsNullOrWhiteSpace(token))
            {
                userId = await _authService.ValidateTokenAsync(token);
                if (string.IsNullOrWhiteSpace(userId))
                {
                    context.Result = new UnauthorizedResult();
                    await LogAudit(context, null, "Unauthorized");
                    return;
                }

                http.Items["UserId"] = userId;
            }

            // ➕ Continue to controller action
            var resultContext = await next();

            // 📋 Log the audit after result (even for anonymous)
            var statusCode = resultContext.HttpContext.Response?.StatusCode ?? 0;
            await LogAudit(context, userId, $"Completed {statusCode}");
        }

        private async Task LogAudit(ActionExecutingContext context, string? userId, string outcome)
        {
            var http = context.HttpContext;
            var request = http.Request;

            var audit = new AuditEvent
            {
                User = userId ?? "anonymous",
                Method = request.Method,
                Path = request.Path,
                Timestamp = DateTime.UtcNow,
                IpAddress = http.Connection.RemoteIpAddress?.ToString(),
                UserAgent = request.Headers["User-Agent"],
                Outcome = outcome // Add this line
            };

            await _auditService.LogActionAsync(audit);
        }
    }
}
