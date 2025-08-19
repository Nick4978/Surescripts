using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Options;
using Surescript.AuthServer.Configuration;

namespace Surescript.AuthServer.Services
{
    public sealed class AuditQueueHealthService(IOptions<AuditPublisherOptions> opts)
    {
        private readonly AuditPublisherOptions _opts = opts.Value;

        public async Task<(bool ok, string message)> CheckAsync()
        {
            if (string.IsNullOrWhiteSpace(_opts.ServiceBusConnection))
                return (false, "ServiceBus connection string not configured.");

            if (string.IsNullOrWhiteSpace(_opts.QueueName))
                return (false, "Queue name not configured.");

            try
            {
                await using var client = new ServiceBusClient(_opts.ServiceBusConnection);
                var sender = client.CreateSender(_opts.QueueName);

                // Send a lightweight test message with a short TTL so it auto-expires
                var testMessage = new ServiceBusMessage($"healthcheck:{DateTime.UtcNow}")
                {
                    TimeToLive = TimeSpan.FromSeconds(10),
                    Subject = "healthcheck"
                };

                await sender.SendMessageAsync(testMessage);
                return (true, "Successfully connected and sent test message.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }
    }
}