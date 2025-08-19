using Microsoft.EntityFrameworkCore;
using Surescript.Api.Data.Entities;

namespace Surescript.Api.Data
{
    /// <summary>
    /// Represents the Entity Framework database context for the Surescript API.
    /// Provides access to entity sets for prescriptions, providers, patients, and pharmacies.
    /// </summary>
    public class SurescriptDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SurescriptDbContext"/> class.
        /// </summary>
        /// <param name="options">The database context options.</param>
        public SurescriptDbContext(DbContextOptions<SurescriptDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the prescriptions entity set.
        /// </summary>
        public DbSet<Prescription> Prescriptions { get; set; }

        /// <summary>
        /// Gets or sets the providers entity set.
        /// </summary>
        public DbSet<Provider> Providers { get; set; }

        /// <summary>
        /// Gets or sets the patients entity set.
        /// </summary>
        public DbSet<Patient> Patients { get; set; }

        /// <summary>
        /// Gets or sets the pharmacies entity set.
        /// </summary>
        public DbSet<Pharmacy> Pharmacies { get; set; }

        /// <summary>
        /// Configures entity relationships, indexes, and additional settings.
        /// </summary>
        /// <param name="modelBuilder">The model builder used to configure entities.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Add any custom configuration here (indexes, relationships, etc.)
        }
    }
}