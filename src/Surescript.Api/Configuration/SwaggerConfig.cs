using Microsoft.OpenApi.Models;

namespace Surescript.Api.Configuration
{
    /// <summary>
    /// Provides extension methods for configuring Swagger (OpenAPI) documentation.
    /// </summary>
    public static class SwaggerConfig
    {
        /// <summary>
        /// Adds and configures Swagger (OpenAPI) for the API.
        /// </summary>
        /// <param name="services">The service collection to configure.</param>
        /// <returns>The updated <see cref="IServiceCollection"/> with Swagger services registered.</returns>
        /// <remarks>
        /// Swagger generates interactive API documentation at runtime, allowing developers
        /// and API consumers to explore endpoints and test API requests directly from the browser.
        /// </remarks>
        public static IServiceCollection AddApiSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Surescript API",
                    Version = "v1",
                    Description = "API for prescription and provider operations"
                });
            });
            return services;
        }
    }
}