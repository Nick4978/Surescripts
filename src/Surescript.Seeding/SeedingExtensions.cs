using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Surescript.Seeding;

public static class SeedingExtensions
{
    public static IServiceCollection AddSurescriptSeeding(this IServiceCollection services, IConfiguration cfg)
    {
        services.Configure<SeedingOptions>(cfg.GetSection("Seed"));
        return services;
    }

    /// <summary>Call once at startup after building the WebApplication.</summary>
    public static async Task RunSurescriptSeedingAsync(this IHost app)
    {
        var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Seeding");
        logger.LogInformation("Running seeding (if enabled)...");
        await AuthDbSeeder.SeedAsync(app.Services);
    }
}