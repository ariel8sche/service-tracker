using ServiceTracker.Contracts.Exceptions;
using ServiceTracker.Contracts.Interfaces;
using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace ServiceTracker.Infrastructure.InvoiceExtraction
{
    public class PdfTextExtractor : IPdfTextExtractor
    {
        // Los datos de la factura están al principio; esto acota el costo de cada consulta.
        public const int MaxCharacters = 30_000;

        public string ExtractText(byte[] pdf)
        {
            try
            {
                using var document = PdfDocument.Open(pdf);
                var text = new StringBuilder();

                foreach (var page in document.GetPages())
                {
                    text.AppendLine(ContentOrderTextExtractor.GetText(page));

                    if (text.Length >= MaxCharacters)
                        return text.ToString(0, MaxCharacters);
                }

                return text.ToString().Trim();
            }
            catch (Exception ex)
            {
                // PdfPig lanza distintos tipos de excepción con archivos dañados o con contraseña.
                throw new InvoiceExtractionException(
                    "The PDF could not be read. It may be damaged or password protected.", ex);
            }
        }
    }
}
