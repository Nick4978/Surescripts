using Surescript.DoctorVerification.Models;

namespace Surescript.DoctorVerification.Services
{
    public interface ILexisNexisService
    {
        Task<DoctorVerificationResult> VerifyBackgroundAsync(DoctorVerificationRequest request);
    }
}