using Azure.Messaging.ServiceBus;
using Surescript.AuditWorker.Health;
using Surescript.AuditWorker.Models;
using Surescript.AuditWorker.Writers;
using System.Text.Json;

namespace Surescript.AuditWorker.Consumers
{
    /// <summary>
    /// Background service that listens to an Azure Service Bus queue for audit log messages
    /// and writes them to the configured audit log writer.
    /// </summary>
    public class AuditQueueConsumer : BackgroundService
    {
        private readonly IAuditLogWriter _writer;
        private readonly ServiceBusProcessor _processor;
        private readonly ILogger<AuditQueueConsumer> _logger;
        private readonly AuditHealthState _health;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditQueueConsumer"/> class.
        /// </summary>
        /// <param name="writer">The audit log writer used to persist audit events.</param>
        /// <param name="config">The configuration containing Service Bus connection settings.</param>
        /// <param name="logger">The logger for diagnostic and error messages.</param>
        public AuditQueueConsumer(IAuditLogWriter writer, IConfiguration config, ILogger<AuditQueueConsumer> logger, AuditHealthState health)
        {
            _writer = writer;
            _logger = logger;
            _health = health;

            var client = new ServiceBusClient(config["ServiceBus:ConnectionString"]);
            _processor = client.CreateProcessor(config["ServiceBus:AuditQueueName"] ?? "audit-logs", new ServiceBusProcessorOptions
            {
                MaxConcurrentCalls = 5,
                AutoCompleteMessages = false
            });

            _processor.ProcessMessageAsync += HandleMessageAsync;
            _processor.ProcessErrorAsync += ErrorHandler;
        }


        /// <summary>
        /// Handles a single incoming Service Bus message containing an audit event.
        /// Deserializes the message and writes it to the audit log storage.
        /// </summary>
        /// <param name="args">The message event arguments.</param>
        private async Task HandleMessageAsync(ProcessMessageEventArgs args)
        {
            try
            {
                var body = args.Message.Body.ToString();
                var auditLog = JsonSerializer.Deserialize<AuditLog>(body);
                if (auditLog != null)
                {
                    await _writer.WriteAsync(auditLog, body);
                }

                await args.CompleteMessageAsync(args.Message);
                _health.MarkMessageReceived();

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message");
                _health.MarkQueueError(ex.Message);

                // Retry policy: Dead-letter queue after 5 attempts
                if (args.Message.DeliveryCount >= 5)
                {
                    _logger.LogWarning("Max delivery attempts exceeded; moving message to DLQ.");
                    await args.DeadLetterMessageAsync(args.Message, "Max delivery count exceeded", ex.Message);
                }
                else
                {
                    await args.AbandonMessageAsync(args.Message);
                }
            }
        }

        /// <summary>
        /// Handles errors that occur while processing Service Bus messages.
        /// </summary>
        /// <param name="args">The error event arguments.</param>
        private Task ErrorHandler(ProcessErrorEventArgs args)
        {
            _logger.LogError(args.Exception, "Service Bus error source: {Source}", args.ErrorSource);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Starts the background service and begins processing Service Bus messages.
        /// </summary>
        /// <param name="stoppingToken">A token that signals cancellation of the background task.</param>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await _processor.StartProcessingAsync(stoppingToken);
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        /// <summary>
        /// Stops processing Service Bus messages when the background service is shutting down.
        /// </summary>
        /// <param name="cancellationToken">A token that signals shutdown.</param>
        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            await _processor.StopProcessingAsync(cancellationToken);
            await base.StopAsync(cancellationToken);
        }
    }
}
