using System.Net.Http.Json;
using Surescript.DoctorVerification.Models;

namespace Surescript.DoctorVerification.Services
{
    public class LexisNexisService : ILexisNexisService
    {
        private readonly HttpClient _httpClient;

        public LexisNexisService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<DoctorVerificationResult> VerifyBackgroundAsync(DoctorVerificationRequest request)
        {
            // Placeholder: Replace with real LexisNexis API integration
            // Example:
            // var response = await _httpClient.PostAsJsonAsync("api/background-check", request);

            await Task.Delay(100); // simulate latency

            return new DoctorVerificationResult
            {
                IsVerified = true,
                ProviderName = $"{request.FirstName} {request.LastName}",
                Specialty = "Verified Credential",
                Status = "Clear",
                Source = "LexisNexis"
            };
        }
    }
}