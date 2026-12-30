using Moq;
using ServiceTracker.Contracts.DTOs.InvoiceExtraction;
using ServiceTracker.Contracts.Exceptions;
using ServiceTracker.Contracts.Interfaces;
using ServiceTracker.Infrastructure.InvoiceExtraction;

namespace ServiceTracker.Tests.InvoiceExtraction;

public class InvoiceExtractionServiceTests
{
    private readonly Mock<IPdfTextExtractor> _pdf = new();
    private readonly Mock<IInvoiceDataExtractor> _ai = new();

    [Fact]
    public async Task ExtractFromPdfAsync_PdfConTexto_EnviaElTextoALaIA()
    {
        var expected = new ExtractedInvoiceDto { Amount = 100m };
        _pdf.Setup(p => p.ExtractText(It.IsAny<byte[]>())).Returns("texto de la factura");
        _ai.Setup(a => a.ExtractAsync("texto de la factura", It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var result = await CreateService().ExtractFromPdfAsync([1]);

        Assert.Same(expected, result);
    }

    [Fact]
    public async Task ExtractFromPdfAsync_PdfSinTexto_NoLlamaALaIA()
    {
        _pdf.Setup(p => p.ExtractText(It.IsAny<byte[]>())).Returns("  ");

        await Assert.ThrowsAsync<InvoiceExtractionException>(
            () => CreateService().ExtractFromPdfAsync([1]));

        _ai.VerifyNoOtherCalls();
    }

    private InvoiceExtractionService CreateService() => new(_pdf.Object, _ai.Object);
}
