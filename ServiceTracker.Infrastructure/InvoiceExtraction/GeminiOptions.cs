namespace ServiceTracker.Infrastructure.InvoiceExtraction
{
    public class GeminiOptions
    {
        public const string SectionName = "Gemini";

        // Se configura con User Secrets, nunca en appsettings.json.
        public string ApiKey { get; set; } = "";

        public string Model { get; set; } = "gemini-3.5-flash-lite";

        // Se usa cuando el modelo principal sigue saturado.
        public string FallbackModel { get; set; } = "gemini-3.1-flash-lite";

        // Espera antes del primer reintento; se duplica en cada uno.
        public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(1);

        // Límite para toda la lectura, con los reintentos incluidos.
        public TimeSpan TotalTimeout { get; set; } = TimeSpan.FromSeconds(45);

        public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta/";
    }
}
