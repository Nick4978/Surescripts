using Surescript.DrugDatabase.Models;

namespace Surescript.DrugDatabase.Services
{
    public interface IElsevierDrugService
    {
        Task<DrugInfoResponse?> GetDrugAsync(string drugName);
        Task<IEnumerable<string>> GetDrugInteractionsAsync(string drugId);
        Task<IEnumerable<string>> GetDrugAllergiesAsync(string patientId);
    }

}
