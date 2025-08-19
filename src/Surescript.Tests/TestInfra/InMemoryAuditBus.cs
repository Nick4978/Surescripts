using System.Collections.Concurrent;
using System.Text.Json;
using Surescript.Shared.Models;
using Surescript.Shared.Services;
using Surescript.AuditWorker.Models;

namespace Surescript.Tests.TestInfra;

/// <summary>
/// Test double for IAuditService that mimics the wire format sent to the AuditWorker.
/// It serializes AuditEvent to the AuditWorker's expected DTO shape (AuditLog) and enqueues JSON.
/// </summary>
public sealed class InMemoryAuditBus : IAuditService
{
    public readonly ConcurrentQueue<string> Messages = new();
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    public Task LogActionAsync(AuditEvent log)
    {
        // Normalize timestamp (worker does this too)
        if (log.Timestamp == default) log.Timestamp = DateTime.UtcNow;

        // Map shared AuditEvent -> worker wire DTO (AuditLog)
        var dto = new AuditLog
        {
            UserName = log.User,
            Method = log.Method,
            Path = log.Path,
            Timestamp = log.Timestamp,
            IpAddress = log.IpAddress,
            UserAgent = log.UserAgent,

            OutcomeCode = log.OutcomeCode?.ToString(),
            FailureReason = log.FailureReason,
            Category = log.Category?.ToString(),
            Action = log.Action,
            Provider = log.Provider,

            TokenType = log.TokenType,
            TokenExpiresAtUtc = log.TokenExpiresAtUtc,

            CorrelationId = log.CorrelationId,
            Meta = log.Meta
        };

        var json = JsonSerializer.Serialize(dto, JsonOpts);
        Messages.Enqueue(json);
        return Task.CompletedTask;
    }
}