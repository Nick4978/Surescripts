using Swashbuckle.AspNetCore.Filters;
using Surescript.DoctorVerification.Models;

namespace Surescript.DoctorVerification.SwaggerExamples
{
    /// <summary>
    /// Provides an example request for verifying providers using the NPPES NPI registry.
    /// Used for Swagger/OpenAPI documentation to display sample input values.
    /// </summary>
    public class NpiRequestExample : IExamplesProvider<DoctorVerificationRequest>
    {
        /// <summary>
        /// Returns an example <see cref="DoctorVerificationRequest"/> object
        /// populated with sample provider data for NPI-based verification.
        /// </summary>
        /// <returns>
        /// A sample <see cref="DoctorVerificationRequest"/> containing example NPI and name values.
        /// </returns>
        public DoctorVerificationRequest GetExamples()
        {
            return new DoctorVerificationRequest
            {
                Npi = "1234567890",
                FirstName = "John",
                LastName = "Doe"
            };
        }
    }
}