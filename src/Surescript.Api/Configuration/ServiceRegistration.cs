namespace Surescript.Api.Configuration
{
    /// <summary>
    /// Provides extension methods for registering application-level services 
    /// such as repositories, business logic, and external integrations.
    /// </summary>
    public static class ServiceRegistration
    {
        /// <summary>
        /// Registers application-specific services into the dependency injection container.
        /// </summary>
        /// <param name="services">The service collection to configure.</param>
        /// <param name="config">The application configuration, useful for initializing services with settings.</param>
        /// <returns>
        /// The updated <see cref="IServiceCollection"/> with application services registered.
        /// </returns>
        /// <remarks>
        /// Currently contains a placeholder. Add service registrations such as repositories, 
        /// API clients, and domain services as needed.
        /// </remarks>
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
        {
            // Register application services, like repositories and business logic
            return services;
        }
    }
}