using Surescript.DoctorVerification.Models;

namespace Surescript.DoctorVerification.Services
{
    /// <summary>
    /// Defines a contract for verifying providers using the NPPES (National Plan and Provider Enumeration System) registry.
    /// </summary>
    public interface INppesService
    {
        /// <summary>
        /// Verifies a provider using their National Provider Identifier (NPI).
        /// </summary>
        /// <param name="npi">The NPI of the provider to verify.</param>
        /// <returns>
        /// A <see cref="DoctorVerificationResult"/> containing the verification result, including provider details and status.
        /// </returns>
        Task<DoctorVerificationResult> VerifyNpiAsync(string npi);
    }
}