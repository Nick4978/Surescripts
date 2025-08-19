namespace Surescript.Api.Configuration
{
    /// <summary>
    /// Provides extension methods for configuring CORS (Cross-Origin Resource Sharing) in the API.
    /// </summary>
    public static class CorsConfig
    {
        /// <summary>
        /// Adds and configures the API's CORS policy using allowed origins defined in configuration.
        /// </summary>
        /// <param name="services">The service collection to configure.</param>
        /// <param name="config">The application configuration containing CORS settings.</param>
        /// <returns>The updated <see cref="IServiceCollection"/> with CORS configured.</returns>
        /// <remarks>
        /// This method expects a configuration section "Cors:AllowedOrigins" to contain an array of allowed origins.
        /// </remarks>
        public static IServiceCollection AddApiCors(this IServiceCollection services, IConfiguration config)
        {
            var allowedOrigins = config.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
            services.AddCors(options =>
            {
                options.AddPolicy("AllowTrustedOrigins", policy =>
                {
                    policy.WithOrigins(allowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });
            return services;
        }
    }
}