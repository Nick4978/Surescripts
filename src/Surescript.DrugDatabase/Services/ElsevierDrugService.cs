using Surescript.DrugDatabase.Configuration;
using System.Net.Http.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Surescript.Shared.Services;
using Surescript.DrugDatabase.Models;
using Surescript.Shared.Models;

namespace Surescript.DrugDatabase.Services
{
    public class ElsevierDrugService : IElsevierDrugService
    {
        private readonly HttpClient _httpClient;
        private readonly ElsevierConfig _config;
        private readonly IMemoryCache _cache;
        private readonly IAuditService _audit;

        public ElsevierDrugService(
            HttpClient httpClient,
            IOptions<ElsevierConfig> config,
            IMemoryCache cache,
            IAuditService audit)
        {
            _httpClient = httpClient;
            _config = config.Value;
            _cache = cache;
            _audit = audit;
        }

        public async Task<DrugInfoResponse?> GetDrugAsync(string drugName)
        {
            if (string.IsNullOrWhiteSpace(drugName))
                return null;

            // Check cache first
            if (_cache.TryGetValue(drugName, out DrugInfoResponse cached))
                return cached;

            var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{_config.BaseUrl}?query={Uri.EscapeDataString(drugName)}");
            request.Headers.Add("X-ELS-APIKey", _config.ApiKey);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var elsevierResponse = await response.Content.ReadFromJsonAsync<ElsevierDrugResponse>();
            if (elsevierResponse == null) return null;

            var result = new DrugInfoResponse
            {
                DrugName = elsevierResponse.GenericName ?? drugName,
                Strength = elsevierResponse.Strength ?? "N/A",
                Form = elsevierResponse.Form ?? "N/A",
                Manufacturer = elsevierResponse.Manufacturer ?? "N/A"
            };

            // Cache result for 30 min
            _cache.Set(drugName, result, TimeSpan.FromMinutes(30));

            // Audit
            await _audit.LogActionAsync(new AuditEvent
            {
                User = "system",
                Method = "GET",
                Path = $"Elsevier:Drug:{drugName}",
                Timestamp = DateTime.UtcNow,
                IpAddress = "internal",
                UserAgent = "DrugLookupService"
            });

            return result;
        }

        public async Task<IEnumerable<string>> GetDrugInteractionsAsync(string drugId)
        {
            var cacheKey = $"interactions-{drugId}";
            if (_cache.TryGetValue(cacheKey, out IEnumerable<string> cached))
                return cached;

            var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{_config.InteractionsEndpoint}?drugId={Uri.EscapeDataString(drugId)}");
            request.Headers.Add("X-ELS-APIKey", _config.ApiKey);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var interactions = await response.Content.ReadFromJsonAsync<List<string>>() ?? new();

            _cache.Set(cacheKey, interactions, TimeSpan.FromHours(1));

            await _audit.LogActionAsync(new AuditEvent
            {
                User = "system",
                Method = "GET",
                Path = $"Elsevier:Interactions:{drugId}",
                Timestamp = DateTime.UtcNow,
                IpAddress = "internal",
                UserAgent = "DrugLookupService"
            });

            return interactions;
        }

        public async Task<IEnumerable<string>> GetDrugAllergiesAsync(string patientId)
        {
            var cacheKey = $"allergies-{patientId}";
            if (_cache.TryGetValue(cacheKey, out IEnumerable<string> cached))
                return cached;

            var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{_config.AllergiesEndpoint}?patientId={Uri.EscapeDataString(patientId)}");
            request.Headers.Add("X-ELS-APIKey", _config.ApiKey);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var allergies = await response.Content.ReadFromJsonAsync<List<string>>() ?? new();

            _cache.Set(cacheKey, allergies, TimeSpan.FromMinutes(10));

            await _audit.LogActionAsync(new AuditEvent
            {
                User = "system",
                Method = "GET",
                Path = $"Elsevier:Allergies:{patientId}",
                Timestamp = DateTime.UtcNow,
                IpAddress = "internal",
                UserAgent = "DrugLookupService"
            });

            return allergies;
        }
    }
}
