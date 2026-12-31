using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceTracker.Contracts.Exceptions;
using ServiceTracker.Contracts.Interfaces;

namespace ServiceTracker.Web.Areas.Client.Controllers
{
    [Area("Client")]
    [Authorize]
    public class InvoiceExtractionController : Controller
    {
        private const int MaxFileSize = 10 * 1024 * 1024;

        private readonly IInvoiceExtractionService _extractionService;

        public InvoiceExtractionController(IInvoiceExtractionService extractionService)
        {
            _extractionService = extractionService;
        }

        // Lee la factura y devuelve los datos para completar el formulario. No guarda nada.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Extract(IFormFile? file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Select a PDF file." });

            if (file.Length > MaxFileSize)
                return BadRequest(new { message = "The PDF must be 10 MB or smaller." });

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream, cancellationToken);
            var pdf = stream.ToArray();

            if (!pdf.AsSpan().StartsWith("%PDF-"u8))
                return BadRequest(new { message = "This file is an image or another format, not a PDF." });

            try
            {
                var invoice = await _extractionService.ExtractFromPdfAsync(pdf, cancellationToken);

                return Json(invoice);
            }
            catch (InvoiceExtractionException ex)
            {
                return UnprocessableEntity(new { message = ex.Message });
            }
        }
    }
}
