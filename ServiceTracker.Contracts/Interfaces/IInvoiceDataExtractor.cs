using ServiceTracker.Contracts.DTOs.InvoiceExtraction;

namespace ServiceTracker.Contracts.Interfaces
{
    public interface IInvoiceDataExtractor
    {
        Task<ExtractedInvoiceDto> ExtractAsync(string invoiceText, CancellationToken cancellationToken = default);
    }
}
