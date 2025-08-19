// Program.cs — Surescript.AuthServer
// Purpose: Centralized auth endpoints (login, refresh, passkey stubs), token issuance, storage (EF with in-memory fallback), and cleanup.

using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Surescript.AuditWorker.Writers;
using Surescript.AuthServer.Configuration;
using Surescript.AuthServer.Data.AuthDb;
using Surescript.AuthServer.Data.TokenDb;
using Surescript.AuthServer.Interfaces;
using Surescript.AuthServer.Services;
using Surescript.Shared.Services;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------
// Configuration & Logging
// ------------------------------------------------------
var config = builder.Configuration;
var env = builder.Environment;

// Bind options
builder.Services.Configure<AuditPublisherOptions>(builder.Configuration.GetSection("Audit"));

// Register the publisher as your IAuditService
builder.Services.AddScoped<IAuditService, QueueAuditService>();


// Add health check for the audit queue
builder.Services.AddSingleton<AuditQueueHealthService>();


// ------------------------------------------------------
// Services (DI)
// ------------------------------------------------------

// Controllers + JSON options
builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        // Keep property names as defined (no camelCase) if desired
        // o.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

// Swagger (OpenAPI) with XML doc support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Surescript Auth Server",
        Version = "v1",
        Description = "Centralized authentication, refresh token issuance, and passkey stubs."
    });

    // Include XML docs from this assembly, if present
    var xmlName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlName);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// CORS (allow front-end origins from config)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowTrustedOrigins", policy =>
    {
        var allowed = config.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
        policy.WithOrigins(allowed)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Optional EF Core registration (only if connection string is present)
// If not present, DistributedTokenService will automatically use in-memory fallback
// --- EF DbContext for SQL token storage ---
builder.Services.AddDbContext<TokenDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TokenDatabase")));

// --- Token Service Selection ---
// You can set this in appsettings.json or as an environment variable:
// "TokenServiceType": "Sql" | "Jwt" | "Distributed"
var tokenServiceType = builder.Configuration["TokenServiceType"] ?? "Sql";

switch (tokenServiceType.ToLowerInvariant())
{
    case "sql":
        builder.Services.AddScoped<ITokenService, SqlTokenService>();
        break;

    case "jwt":
        builder.Services.AddScoped<ITokenService, JwtTokenService>();
        break;

    case "distributed":
        builder.Services.AddScoped<ITokenService, DistributedTokenService>();
        break;

    default:
        throw new InvalidOperationException($"Unknown TokenServiceType: {tokenServiceType}");
}

// Core auth services
builder.Services.AddScoped<IAuthService, FirebaseAuthService>();     // Your current stub/impl
builder.Services.AddScoped<IPasskeyService, StubPasskeyService>();   // Passkey stubs

// Auth DB connection
var authConn = builder.Configuration.GetConnectionString("AuthDatabase");
if (string.IsNullOrWhiteSpace(authConn))
    throw new InvalidOperationException("Missing ConnectionStrings:AuthDatabase");

builder.Services.AddDbContext<AuthDbContext>(opt =>
    opt.UseSqlServer(authConn));

// Repo
builder.Services.AddScoped<IUserRepository, UserRepositoryService>();


// Token services
builder.Services.AddScoped<ITokenHasher, Argon2TokenHasher>();       // Argon2id hashing for refresh tokens

// Background cleanup of expired tokens
builder.Services.AddHostedService<TokenCleanupWorker>();

builder.Services.AddScoped<IAuditLogWriter, DbAuditLogWriter>();

var app = builder.Build();

// Global exception handling middleware
app.UseMiddleware<Surescript.AuthServer.Middleware.ExceptionHandlingMiddleware>();

// ------------------------------------------------------
// Middleware pipeline
// ------------------------------------------------------
if (env.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowTrustedOrigins");


// If you later add [Authorize] or JWT auth, keep UseAuthentication before UseAuthorization
// app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// ------------------------------------------------------
// Database migrations (if using EF Core)
// ------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    // Token DB (if configured)
    var tokenDb = scope.ServiceProvider.GetService<TokenDbContext>();
    tokenDb?.Database.Migrate();

    // Auth DB
    var authDb = scope.ServiceProvider.GetService<AuthDbContext>();
    authDb?.Database.Migrate();
}

app.Run();


// ======================================================
// Background worker to purge expired refresh tokens
// ======================================================
public class TokenCleanupWorker : BackgroundService
{
    private readonly ILogger<TokenCleanupWorker> _logger;
    private readonly IServiceProvider _services;
    private static readonly TimeSpan Interval = TimeSpan.FromHours(1); // adjust as needed

    public TokenCleanupWorker(ILogger<TokenCleanupWorker> logger, IServiceProvider services)
    {
        _logger = logger;
        _services = services;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("TokenCleanupWorker started.");
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Resolve a scoped ITokenService each iteration
                using var scope = _services.CreateScope();
                var tokenService = scope.ServiceProvider.GetRequiredService<ITokenService>();

                await tokenService.CleanupExpiredTokensAsync();
                _logger.LogInformation("Token cleanup completed at {Time}.", DateTimeOffset.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during token cleanup.");
            }

            try
            {
                await Task.Delay(Interval, stoppingToken);
            }
            catch (TaskCanceledException)
            {
                // Ignore on shutdown
            }
        }

        _logger.LogInformation("TokenCleanupWorker stopping.");
    }
}
