using System.Text.Json;
using Surescript.AuditWorker.Writers;
using Surescript.AuditWorker.Models;

namespace Surescript.Tests.TestInfra;

public static class InMemoryAuditConsumer
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Simulate the AuditWorker: dequeue JSON messages, deserialize to AuditLog, write via DbAuditLogWriter.
    /// </summary>
    public static async Task DrainAsync(InMemoryAuditBus bus, DbAuditLogWriter writer, CancellationToken ct = default)
    {
        while (bus.Messages.TryDequeue(out var json))
        {
            var dto = JsonSerializer.Deserialize<AuditLog>(json, JsonOpts) ?? throw new InvalidOperationException("Bad audit JSON");
            await writer.WriteAsync(dto, json);
            if (ct.IsCancellationRequested) break;
        }
    }
}