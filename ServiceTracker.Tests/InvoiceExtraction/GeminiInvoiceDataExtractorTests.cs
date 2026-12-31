using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using ServiceTracker.Contracts.Exceptions;
using ServiceTracker.Infrastructure.InvoiceExtraction;
using System.Net;
using System.Text.Json;

namespace ServiceTracker.Tests.InvoiceExtraction;

// No llaman a Gemini: FakeHandler devuelve respuestas preparadas.
public class GeminiInvoiceDataExtractorTests
{
    [Fact]
    public async Task ExtractAsync_RespuestaCompleta_DevuelveMontoYVencimiento()
    {
        var handler = FakeHandler.WithModelText("""{"amount":1234.56,"dueDate":"2027-01-15"}""");

        var result = await CreateExtractor(handler).ExtractAsync("factura");

        Assert.Equal(1234.56m, result.Amount);
        Assert.Equal(new DateOnly(2027, 1, 15), result.DueDate);
    }

    [Fact]
    public async Task ExtractAsync_EnviaElTextoConLaClaveEnElEncabezado()
    {
        var handler = FakeHandler.WithModelText("""{"amount":1,"dueDate":null}""");

        await CreateExtractor(handler).ExtractAsync("texto de la factura");

        Assert.Equal("https://gemini.test/v1beta/models/modelo-de-prueba:generateContent", handler.Url);
        Assert.Equal("clave", handler.ApiKey);

        using var body = JsonDocument.Parse(handler.Body!);
        var sentText = body.RootElement.GetProperty("contents")[0]
            .GetProperty("parts")[0].GetProperty("text").GetString();
        Assert.Equal("texto de la factura", sentText);
    }

    [Theory]
    [InlineData("""{"amount":null,"dueDate":null}""")]
    [InlineData("""{}""")]
    [InlineData("""{"amount":0,"dueDate":"15/01/2027"}""")]
    [InlineData("""{"amount":-50,"dueDate":"2027-02-31"}""")]
    [InlineData("""{"amount":"1.234,56","dueDate":""}""")]
    public async Task ExtractAsync_DatosAusentesOInvalidos_LosDejaEnNull(string modelText)
    {
        var result = await CreateExtractor(FakeHandler.WithModelText(modelText)).ExtractAsync("factura");

        Assert.Null(result.Amount);
        Assert.Null(result.DueDate);
    }

    [Theory]
    [InlineData(HttpStatusCode.OK, """{"promptFeedback":{"blockReason":"OTHER"}}""")]
    [InlineData(HttpStatusCode.OK, """{"candidates":[]}""")]
    [InlineData(HttpStatusCode.OK, """{"candidates":[{"content":{"parts":[{"text":"no es json"}]}}]}""")]
    [InlineData(HttpStatusCode.OK, """{"candidates":[{"content":{"parts":[{"text":"[]"}]}}]}""")]
    [InlineData(HttpStatusCode.OK, "<html></html>")]
    [InlineData(HttpStatusCode.BadRequest, "{}")]
    [InlineData(HttpStatusCode.InternalServerError, "")]
    public async Task ExtractAsync_RespuestaInesperada_LanzaExcepcionConMensajeParaElUsuario(
        HttpStatusCode status, string body)
    {
        var extractor = CreateExtractor(new FakeHandler(status, body));

        await Assert.ThrowsAsync<InvoiceExtractionException>(() => extractor.ExtractAsync("factura"));
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, """{"error":{"details":[{"reason":"API_KEY_INVALID"}]}}""", "API key")]
    [InlineData(HttpStatusCode.Forbidden, "{}", "API key")]
    [InlineData(HttpStatusCode.NotFound, "{}", "model")]
    [InlineData(HttpStatusCode.TooManyRequests, "{}", "limit")]
    [InlineData(HttpStatusCode.ServiceUnavailable, "{}", "overloaded")]
    public async Task ExtractAsync_ErrorDeGemini_ExplicaLaCausa(
        HttpStatusCode status, string body, string expected)
    {
        var extractor = CreateExtractor(new FakeHandler(status, body));

        var ex = await Assert.ThrowsAsync<InvoiceExtractionException>(() => extractor.ExtractAsync("factura"));

        Assert.Contains(expected, ex.Message);
    }

    [Fact]
    public async Task ExtractAsync_GeminiSaturado_ReintentaYPasaAlModeloAlternativo()
    {
        var handler = FakeHandler.WithModelText("""{"amount":10,"dueDate":null}""");
        handler.FailuresBeforeSuccess = 2;

        var result = await CreateExtractor(handler).ExtractAsync("factura");

        Assert.Equal(10m, result.Amount);
        Assert.Equal(3, handler.Calls);
        Assert.Contains("modelo-alternativo", handler.Url);
    }

    [Theory]
    [InlineData(HttpStatusCode.ServiceUnavailable, 4)]
    [InlineData(HttpStatusCode.TooManyRequests, 1)]
    [InlineData(HttpStatusCode.BadRequest, 1)]
    public async Task ExtractAsync_ErrorPersistente_SoloReintentaErroresDelServidor(
        HttpStatusCode status, int expectedCalls)
    {
        var handler = new FakeHandler(status, "{}");

        await Assert.ThrowsAsync<InvoiceExtractionException>(
            () => CreateExtractor(handler).ExtractAsync("factura"));

        Assert.Equal(expectedCalls, handler.Calls);
    }

    [Fact]
    public async Task ExtractAsync_ClaveConEspacios_LosQuita()
    {
        var handler = FakeHandler.WithModelText("{}");

        await CreateExtractor(handler, apiKey: " clave\n").ExtractAsync("factura");

        Assert.Equal("clave", handler.ApiKey);
    }

    [Fact]
    public async Task ExtractAsync_SinClave_NoLlamaAGemini()
    {
        var handler = FakeHandler.WithModelText("{}");

        await Assert.ThrowsAsync<InvoiceExtractionException>(
            () => CreateExtractor(handler, apiKey: "").ExtractAsync("factura"));

        Assert.Null(handler.Url);
    }

    private static GeminiInvoiceDataExtractor CreateExtractor(FakeHandler handler, string apiKey = "clave")
    {
        var options = Options.Create(new GeminiOptions
        {
            ApiKey = apiKey,
            Model = "modelo-de-prueba",
            FallbackModel = "modelo-alternativo",
            RetryDelay = TimeSpan.Zero,
            BaseUrl = "https://gemini.test/v1beta/"
        });

        return new GeminiInvoiceDataExtractor(
            new HttpClient(handler), options, NullLogger<GeminiInvoiceDataExtractor>.Instance);
    }

    private class FakeHandler(HttpStatusCode status, string responseBody) : HttpMessageHandler
    {
        public int FailuresBeforeSuccess { get; set; }
        public int Calls { get; private set; }
        public string? Url { get; private set; }
        public string? ApiKey { get; private set; }
        public string? Body { get; private set; }

        public static FakeHandler WithModelText(string modelText) => new(
            HttpStatusCode.OK,
            JsonSerializer.Serialize(new
            {
                candidates = new[] { new { content = new { parts = new[] { new { text = modelText } } } } }
            }));

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Url = request.RequestUri!.ToString();
            ApiKey = request.Headers.GetValues("x-goog-api-key").Single();
            Body = await request.Content!.ReadAsStringAsync(cancellationToken);

            var currentStatus = ++Calls <= FailuresBeforeSuccess
                ? HttpStatusCode.ServiceUnavailable
                : status;

            return new HttpResponseMessage(currentStatus) { Content = new StringContent(responseBody) };
        }
    }
}
