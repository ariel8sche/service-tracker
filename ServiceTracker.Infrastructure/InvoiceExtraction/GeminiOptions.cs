namespace ServiceTracker.Infrastructure.InvoiceExtraction
{
    public class GeminiOptions
    {
        public const string SectionName = "Gemini";

        // Se configura con User Secrets, nunca en appsettings.json.
        public string ApiKey { get; set; } = "";

        public string Model { get; set; } = "gemini-3.5-flash-lite";

        public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta/";
    }
}
