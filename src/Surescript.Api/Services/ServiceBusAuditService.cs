using Azure.Messaging.ServiceBus;
using System.Text.Json;
using Surescript.Shared.Services;
using Surescript.Shared.Models;

namespace Surescript.Api.Services
{
    /// <summary>
    /// Provides an implementation of <see cref="IAuditService"/> that sends audit events to an Azure Service Bus queue.
    /// </summary>
    public class ServiceBusAuditService : IAuditService, IAsyncDisposable
    {
        private readonly ServiceBusClient _client;
        private readonly ServiceBusSender _sender;
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceBusAuditService"/> class using configuration settings.
        /// </summary>
        /// <param name="config">
        /// The application configuration containing the Service Bus connection string and queue name.
        /// Expected keys: <c>ServiceBus:ConnectionString</c> and <c>ServiceBus:AuditQueueName</c>.
        /// </param>
        public ServiceBusAuditService(IConfiguration config)
        {
            var connectionString = config["ServiceBus:ConnectionString"];
            var queueName = config["ServiceBus:AuditQueueName"] ?? "audit-logs";

            _client = new ServiceBusClient(connectionString);
            _sender = _client.CreateSender(queueName);
        }

        /// <summary>
        /// Logs an audit event by serializing it to JSON and sending it to the Service Bus queue.
        /// </summary>
        /// <param name="auditEvent">The audit event to log.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public async Task LogAsync(AuditEvent auditEvent)
        {
            string messageBody = JsonSerializer.Serialize(auditEvent);
            ServiceBusMessage message = new ServiceBusMessage(messageBody)
            {
                ContentType = "application/json",
                Subject = "AuditEvent",
                TimeToLive = TimeSpan.FromDays(30)
            };
            await _sender.SendMessageAsync(message);
        }

        /// <summary>
        /// Releases the unmanaged resources used by the <see cref="ServiceBusAuditService"/> class.
        /// </summary>
        /// <returns>A task that represents the asynchronous dispose operation.</returns>
        public async ValueTask DisposeAsync()
        {
            if (!_disposed)
            {
                await _sender.DisposeAsync();
                await _client.DisposeAsync();
                _disposed = true;
            }
        }

        /// <summary>
        /// Logs an audit event (duplicate method of <see cref="LogAsync"/> kept for backward compatibility).
        /// </summary>
        /// <param name="auditEvent">The audit event to log.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public async Task LogActionAsync(AuditEvent auditEvent)
        {
            string messageBody = JsonSerializer.Serialize(auditEvent);
            ServiceBusMessage message = new ServiceBusMessage(messageBody)
            {
                ContentType = "application/json",
                Subject = "AuditEvent",
                TimeToLive = TimeSpan.FromDays(30)
            };
            await _sender.SendMessageAsync(message);
        }
    }
}
