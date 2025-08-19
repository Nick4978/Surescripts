using Microsoft.EntityFrameworkCore;
using Surescript.AuditWorker.Data;

namespace Surescript.AuditWorker.Health;

public sealed class DbHealthProbe : BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly AuditHealthState _state;
    private readonly ILogger<DbHealthProbe> _logger;

    public DbHealthProbe(IServiceProvider sp, AuditHealthState state, ILogger<DbHealthProbe> logger)
    {
        _sp = sp; _state = state; _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AuditDbContext>();
                await db.Database.ExecuteSqlRawAsync("SELECT 1", cancellationToken: stoppingToken);
                _state.SetDbOk(true);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "DB health probe failed.");
                _state.SetDbOk(false);
            }

            try { await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); }
            catch (TaskCanceledException) { /* ignore */ }
        }
    }
}