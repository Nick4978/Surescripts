using Azure.Messaging.ServiceBus;
using System.Text.Json;
using Surescript.DoctorVerification.Models;

namespace Surescript.DoctorVerification.Services
{
    /// <summary>
    /// Publishes verification audit events to an Azure Service Bus queue.
    /// Used for compliance, traceability, and downstream auditing workflows.
    /// </summary>
    public class AuditPublisher : IAuditPublisher
    {
        private readonly ServiceBusClient _client;
        private readonly string _queueName;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditPublisher"/> class.
        /// </summary>
        /// <param name="client">The Azure Service Bus client used to create message senders.</param>
        /// <param name="config">
        /// The application configuration containing the queue name under <c>ServiceBus:AuditQueueName</c>.
        /// Defaults to <c>"audit-logs"</c> if not provided.
        /// </param>
        public AuditPublisher(ServiceBusClient client, IConfiguration config)
        {
            _client = client;
            _queueName = config["ServiceBus:AuditQueueName"] ?? "audit-logs";
        }

        /// <summary>
        /// Publishes an audit event message to the configured Azure Service Bus queue.
        /// </summary>
        /// <param name="auditEvent">The verification audit event to publish.</param>
        /// <returns>A task representing the asynchronous send operation.</returns>
        public async Task PublishAsync(VerificationAuditEvent auditEvent)
        {
            var sender = _client.CreateSender(_queueName);
            var message = new ServiceBusMessage(JsonSerializer.Serialize(auditEvent))
            {
                ContentType = "application/json",
                Subject = "VerificationAuditEvent"
            };
            await sender.SendMessageAsync(message);
        }
    }
}