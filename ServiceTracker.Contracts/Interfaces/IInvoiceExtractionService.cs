using ServiceTracker.Contracts.DTOs.InvoiceExtraction;

namespace ServiceTracker.Contracts.Interfaces
{
    public interface IInvoiceExtractionService
    {
        Task<ExtractedInvoiceDto> ExtractFromPdfAsync(byte[] pdf, CancellationToken cancellationToken = default);
    }
}
