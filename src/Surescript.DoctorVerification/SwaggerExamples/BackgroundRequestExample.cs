using Swashbuckle.AspNetCore.Filters;
using Surescript.DoctorVerification.Models;

namespace Surescript.DoctorVerification.SwaggerExamples
{
    /// <summary>
    /// Provides an example request for performing a LexisNexis background check
    /// on a provider for use in Swagger/OpenAPI documentation.
    /// </summary>
    public class BackgroundRequestExample : IExamplesProvider<DoctorVerificationRequest>
    {
        /// <summary>
        /// Returns an example <see cref="DoctorVerificationRequest"/> object
        /// populated with sample provider data.
        /// </summary>
        /// <returns>
        /// A sample <see cref="DoctorVerificationRequest"/> containing example
        /// license number, state, name, and date of birth.
        /// </returns>
        public DoctorVerificationRequest GetExamples()
        {
            return new DoctorVerificationRequest
            {
                LicenseNumber = "LIC987654",
                State = "FL",
                FirstName = "Alex",
                LastName = "Johnson",
                DateOfBirth = "1978-02-20"
            };
        }
    }
}