using Microsoft.EntityFrameworkCore;

namespace Surescript.AuditWorker.Configuration
{
    /// <summary>
    /// Represents the database configuration settings for the AuditWorker.
    /// </summary>
    public class DatabaseConfig
    {
        /// <summary>
        /// Gets or sets the database provider to use (e.g., <c>SqlServer</c>, <c>PostgreSQL</c>).
        /// Defaults to <c>SqlServer</c>.
        /// </summary>
        public string Provider { get; set; } = "SqlServer";

        /// <summary>
        /// Gets or sets the name of the active connection string key from configuration.
        /// Defaults to <c>Default</c>.
        /// </summary>
        public string Active { get; set; } = "Default";
    }
}