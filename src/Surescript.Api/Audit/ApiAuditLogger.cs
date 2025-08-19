using Surescript.Shared.Services;
using Surescript.Shared.Models;

namespace Surescript.Api.Services
{
    /// <summary>
    /// Provides auditing functionality for API requests and actions.
    /// Logs audit events to the console for now, but can be extended to publish to message queues or external audit stores.
    /// </summary>
    public class ApiAuditLogger : IAuditService
    {
        /// <summary>
        /// Logs an audit event asynchronously.
        /// </summary>
        /// <param name="log">The audit event containing details of the executed action.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task LogActionAsync(AuditEvent log)
        {
            // TODO: Replace with publishing to Azure Service Bus or RabbitMQ.
            Console.WriteLine($"AUDIT LOG: {System.Text.Json.JsonSerializer.Serialize(log)}");
            return Task.CompletedTask;
        }
    }
}