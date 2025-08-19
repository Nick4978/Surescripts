using Swashbuckle.AspNetCore.Filters;
using Surescript.DoctorVerification.Models;

namespace Surescript.DoctorVerification.SwaggerExamples
{
    /// <summary>
    /// Provides an example request for verifying provider credentials using CAQH ProView
    /// for use in Swagger/OpenAPI documentation.
    /// </summary>
    public class CaqhRequestExample : IExamplesProvider<DoctorVerificationRequest>
    {
        /// <summary>
        /// Returns an example <see cref="DoctorVerificationRequest"/> object 
        /// populated with sample provider data for CAQH verification.
        /// </summary>
        /// <returns>
        /// A sample <see cref="DoctorVerificationRequest"/> containing example CAQH ID and name.
        /// </returns>
        public DoctorVerificationRequest GetExamples()
        {
            return new DoctorVerificationRequest
            {
                CaqhId = "CAQH123456",
                FirstName = "Jane",
                LastName = "Smith"
            };
        }
    }
}