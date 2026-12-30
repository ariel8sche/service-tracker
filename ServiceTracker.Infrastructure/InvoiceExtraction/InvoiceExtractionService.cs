using ServiceTracker.Contracts.DTOs.InvoiceExtraction;
using ServiceTracker.Contracts.Exceptions;
using ServiceTracker.Contracts.Interfaces;

namespace ServiceTracker.Infrastructure.InvoiceExtraction
{
    public class InvoiceExtractionService : IInvoiceExtractionService
    {
        private readonly IPdfTextExtractor _pdfTextExtractor;
        private readonly IInvoiceDataExtractor _invoiceDataExtractor;

        public InvoiceExtractionService(
            IPdfTextExtractor pdfTextExtractor,
            IInvoiceDataExtractor invoiceDataExtractor)
        {
            _pdfTextExtractor = pdfTextExtractor;
            _invoiceDataExtractor = invoiceDataExtractor;
        }

        public async Task<ExtractedInvoiceDto> ExtractFromPdfAsync(
            byte[] pdf,
            CancellationToken cancellationToken = default)
        {
            var text = _pdfTextExtractor.ExtractText(pdf);

            if (string.IsNullOrWhiteSpace(text))
                throw new InvoiceExtractionException(
                    "This PDF is a scanned image, so its text cannot be read.");

            return await _invoiceDataExtractor.ExtractAsync(text, cancellationToken);
        }
    }
}
