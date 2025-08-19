using Surescript.DoctorVerification.Models;

namespace Surescript.DoctorVerification.Services
{
    /// <summary>
    /// Defines a contract for verifying provider credentials against the CAQH ProView system.
    /// </summary>
    public interface ICaqhService
    {
        /// <summary>
        /// Verifies a provider's credentials using their CAQH identifier.
        /// </summary>
        /// <param name="caqhId">The CAQH identifier for the provider.</param>
        /// <returns>
        /// A <see cref="DoctorVerificationResult"/> containing the verification status, provider details, 
        /// and the source system information.
        /// </returns>
        Task<DoctorVerificationResult> VerifyCaqhAsync(string caqhId);
    }
}