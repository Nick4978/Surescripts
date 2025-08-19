namespace Surescript.Api.Configuration
{
    /// <summary>
    /// Represents the database configuration settings for the application.
    /// </summary>
    public class DatabaseConfig
    {
        /// <summary>
        /// Gets or sets the database provider type (e.g., "SqlServer", "PostgreSQL").
        /// Defaults to "SqlServer".
        /// </summary>
        public string Provider { get; set; } = "SqlServer";

        /// <summary>
        /// Gets or sets the name of the active connection string defined in configuration.
        /// Defaults to "Default".
        /// </summary>
        public string Active { get; set; } = "Default";
    }
}