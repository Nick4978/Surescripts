using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Surescript.AuditWorker.Configuration;
using Surescript.AuditWorker.Consumers;
using Surescript.AuditWorker.Data;
using Surescript.AuditWorker.Health;
using Surescript.AuditWorker.Writers;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// ---- Config binding ----
builder.Services.Configure<DatabaseConfig>(config.GetSection("Database"));

// ---- EF Core ----
builder.Services.AddDbContext<AuditDbContext>((sp, options) =>
{
    var dbConfig = sp.GetRequiredService<IOptions<DatabaseConfig>>().Value;
    var connectionString = config.GetConnectionString(dbConfig.Active);

    if (dbConfig.Provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
        options.UseSqlServer(connectionString);
    else
        throw new Exception($"Unsupported provider: {dbConfig.Provider}");
});

// ---- Health + background services ----
builder.Services.AddSingleton<AuditHealthState>();
builder.Services.AddHostedService<DbHealthProbe>();       // optional DB ping
builder.Services.AddScoped<IAuditLogWriter, DbAuditLogWriter>();
builder.Services.AddHostedService<AuditQueueConsumer>();  // your queue consumer
builder.Services.AddHealthChecks()
    .AddCheck<AuditStateHealthCheck>("AuditState");

var app = builder.Build();

// ---- DB migrate on startup ----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AuditDbContext>();
    db.Database.Migrate();
}

app.MapGet("/health", (HttpContext ctx) => ctx.Response.Redirect("/health/ready"));

app.MapGet("/health/live", () => Results.Ok(new { status = "Live" }));

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    ResponseWriter = async (ctx, report) =>
    {
        ctx.Response.ContentType = "application/json";
        var entry = report.Entries["AuditState"];
        var payload = new
        {
            status = report.Status.ToString(),
            description = entry.Description,
            data = entry.Data // includes queueOk, dbOk, lastMessageUtc, etc.
        };
        await ctx.Response.WriteAsync(JsonSerializer.Serialize(payload));
    },
    ResultStatusCodes =
    {
        [HealthStatus.Healthy] = StatusCodes.Status200OK,
        [HealthStatus.Degraded] = StatusCodes.Status200OK,
        [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
    }
});
// (optional) root ping
app.MapGet("/", () => Results.Ok(new { service = "Surescript.AuditWorker", status = "running" }));

app.Run();
