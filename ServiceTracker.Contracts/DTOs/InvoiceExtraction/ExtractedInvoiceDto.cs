namespace ServiceTracker.Contracts.DTOs.InvoiceExtraction
{
    // Un campo queda en null cuando la factura no lo muestra con claridad.
    public class ExtractedInvoiceDto
    {
        public decimal? Amount { get; set; }

        public DateOnly? DueDate { get; set; }
    }
}
