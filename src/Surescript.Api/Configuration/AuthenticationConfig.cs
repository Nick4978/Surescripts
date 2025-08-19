namespace Surescript.Api.Configuration
{
    /// <summary>
    /// Provides extension methods for configuring authentication in the API.
    /// </summary>
    public static class AuthenticationConfig
    {
        /// <summary>
        /// Adds JWT (JSON Web Token) or OAuth2 authentication to the service collection.
        /// </summary>
        /// <param name="services">The service collection to configure.</param>
        /// <param name="config">The application configuration containing authentication settings.</param>
        /// <returns>The updated <see cref="IServiceCollection"/> with authentication services configured.</returns>
        /// <remarks>
        /// This method currently contains a placeholder and should be extended to add
        /// JWT bearer authentication or OAuth2 integration as required.
        /// </remarks>
        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration config)
        {
            // TODO: Add JWT or OAuth2 configuration here
            return services;
        }
    }
}