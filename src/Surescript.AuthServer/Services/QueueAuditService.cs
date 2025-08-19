using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Options;
using Surescript.AuthServer.Configuration;
using Surescript.Shared.Models;
using Surescript.Shared.Services;

namespace Surescript.AuthServer.Services
{
    /// <summary>
    /// Publishes audit events to Azure Service Bus so Surescript.AuditWorker can persist them.
    /// </summary>
    public sealed class QueueAuditService : IAuditService, IAsyncDisposable
    {
        private readonly ServiceBusClient _client;
        private readonly ServiceBusSender _sender;
        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        public QueueAuditService(IOptions<AuditPublisherOptions> opts)
        {
            var o = opts.Value ?? throw new ArgumentNullException(nameof(opts));
            if (string.IsNullOrWhiteSpace(o.ServiceBusConnection))
                throw new InvalidOperationException("Audit:ServiceBusConnection is not configured.");
            if (string.IsNullOrWhiteSpace(o.QueueName))
                throw new InvalidOperationException("Audit:QueueName is not configured.");

            _client = new ServiceBusClient(o.ServiceBusConnection);
            _sender = _client.CreateSender(o.QueueName);
        }

        public async Task LogActionAsync(AuditEvent log)
        {
            // Normalize timestamp
            if (log.Timestamp == default) log.Timestamp = DateTime.UtcNow;

            // Map to the worker's DTO shape (note: worker uses UserName, string enums)
            var dto = new WireAuditLog
            {
                UserName = log.User, // AuthServer uses "User"; worker expects "UserName"
                Method = log.Method,
                Path = log.Path,
                Timestamp = log.Timestamp,
                IpAddress = log.IpAddress,
                UserAgent = log.UserAgent,

                OutcomeCode = log.OutcomeCode?.ToString(),    // "Success" | "Failure"
                FailureReason = log.FailureReason,
                Category = log.Category?.ToString(),          // "Auth" | "Token" | "System"
                Action = log.Action,                          // e.g. PasswordLogin, TokenIssue
                Provider = log.Provider,                      // e.g. password, firebase:google

                TokenType = log.TokenType,                    // access | refresh | access+refresh
                TokenExpiresAtUtc = log.TokenExpiresAtUtc,

                CorrelationId = log.CorrelationId,
                Meta = log.Meta
            };

            var payload = JsonSerializer.Serialize(dto, JsonOpts);

            var msg = new ServiceBusMessage(payload)
            {
                MessageId = Guid.NewGuid().ToString("N"),
                ContentType = "application/json",
                Subject = $"{dto.Category}:{dto.Action}"
            };

            await _sender.SendMessageAsync(msg);
        }

        public async ValueTask DisposeAsync()
        {
            await _sender.DisposeAsync();
            await _client.DisposeAsync();
        }

        // Internal wire model that matches Surescript.AuditWorker.Models.AuditLog
        private sealed class WireAuditLog
        {
            public string? UserName { get; set; }
            public string Method { get; set; } = string.Empty;
            public string Path { get; set; } = string.Empty;
            public DateTime Timestamp { get; set; }
            public string? IpAddress { get; set; }
            public string? UserAgent { get; set; }

            public string? OutcomeCode { get; set; }
            public string? FailureReason { get; set; }
            public string? Category { get; set; }
            public string? Action { get; set; }
            public string? Provider { get; set; }

            public string? TokenType { get; set; }
            public DateTime? TokenExpiresAtUtc { get; set; }

            public string? CorrelationId { get; set; }
            public Dictionary<string, string>? Meta { get; set; }
        }
    }
}
