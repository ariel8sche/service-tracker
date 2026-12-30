using ServiceTracker.Contracts.Exceptions;
using ServiceTracker.Infrastructure.InvoiceExtraction;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Writer;

namespace ServiceTracker.Tests.InvoiceExtraction;

public class PdfTextExtractorTests
{
    private readonly PdfTextExtractor _extractor = new();

    [Fact]
    public void ExtractText_PdfConVariasPaginas_DevuelveElTextoDeTodas()
    {
        var pdf = CreatePdf("Total a pagar: 1.234,56", "Vencimiento: 15/01/2027");

        var text = _extractor.ExtractText(pdf);

        Assert.Contains("Total a pagar: 1.234,56", text);
        Assert.Contains("Vencimiento: 15/01/2027", text);
    }

    [Fact]
    public void ExtractText_PdfSinTexto_DevuelveVacio()
    {
        var text = _extractor.ExtractText(CreatePdf(""));

        Assert.Equal("", text);
    }

    [Fact]
    public void ExtractText_TextoMuyLargo_LoRecorta()
    {
        var pages = Enumerable.Repeat(new string('a', 1_000), 35).ToArray();

        var text = _extractor.ExtractText(CreatePdf(pages));

        Assert.Equal(PdfTextExtractor.MaxCharacters, text.Length);
    }

    [Fact]
    public void ExtractText_ArchivoDaniado_LanzaExcepcionConMensajeParaElUsuario()
    {
        var pdf = "%PDF-1.7 esto no es un pdf"u8.ToArray();

        Assert.Throws<InvoiceExtractionException>(() => _extractor.ExtractText(pdf));
    }

    private static byte[] CreatePdf(params string[] pages)
    {
        var builder = new PdfDocumentBuilder();
        var font = builder.AddStandard14Font(Standard14Font.Helvetica);

        foreach (var text in pages)
        {
            var page = builder.AddPage(PageSize.A4);

            if (text.Length > 0)
                page.AddText(text, 12, new PdfPoint(25, 700), font);
        }

        return builder.Build();
    }
}
