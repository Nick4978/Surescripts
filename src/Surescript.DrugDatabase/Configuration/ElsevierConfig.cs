namespace Surescript.DrugDatabase.Configuration
{
    public class ElsevierConfig
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string InteractionsEndpoint { get; set; } = string.Empty;
        public string AllergiesEndpoint { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
    }
}