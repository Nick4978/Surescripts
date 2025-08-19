using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Surescript.AuditWorker.Health;

public sealed class AuditStateHealthCheck : IHealthCheck
{
    private readonly AuditHealthState _state;

    // consider the queue “stale” if no messages in this window
    private static readonly TimeSpan StaleWindow = TimeSpan.FromMinutes(5);

    public AuditStateHealthCheck(AuditHealthState state) => _state = state;

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var age = _state.LastMessageReceivedUtc.HasValue
            ? now - _state.LastMessageReceivedUtc.Value
            : (TimeSpan?)null;

        var stale = age.HasValue && age.Value > StaleWindow;

        var ready = _state.DbOk && _state.QueueOk && !stale;

        var data = new Dictionary<string, object?>
        {
            ["startedUtc"] = _state.StartedUtc,
            ["lastMessageUtc"] = _state.LastMessageReceivedUtc,
            ["secondsSinceLastMessage"] = age?.TotalSeconds,
            ["queueOk"] = _state.QueueOk,
            ["dbOk"] = _state.DbOk,
            ["lastError"] = _state.LastError
        };

        return Task.FromResult(ready
            ? HealthCheckResult.Healthy("Audit worker is ready.", data)
            : HealthCheckResult.Unhealthy("Audit worker is not ready.", data: data));
    }
}