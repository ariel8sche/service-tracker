using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ServiceTracker.Contracts.DTOs.Invoices;
using ServiceTracker.Contracts.DTOs.Services;
using ServiceTracker.Contracts.Interfaces;
using ServiceTracker.Domain.Entities;
using ServiceTracker.Web.Areas.Client.ViewModels;
using System.Security.Claims;

namespace ServiceTracker.Web.Areas.Client.Controllers
{
    [Area("Client")]
    [Authorize]
    public class InvoicesController : Controller
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IServiceService _serviceService;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public InvoicesController(IInvoiceService invoiceService, IServiceService serviceService, IWebHostEnvironment hostingEnvironment)
        {
            _invoiceService = invoiceService;
            _serviceService = serviceService;
            _hostingEnvironment = hostingEnvironment;
        }

        // =========================
        // INDEX
        // =========================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var services = await _invoiceService
                .GetUserServicesAsync(userId!);

            return View(services);
        }

        // =========================
        // BY SERVICE
        // =========================
        public async Task<IActionResult> ByService(int id)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var invoices = await _invoiceService
                .GetByServiceAsync(id, userId!);

            return View(invoices);
        }

        // =========================
        // CREATE
        // =========================
        [HttpGet]
        public async Task<IActionResult> Create()
        {

            var vm = new CreateInvoiceVM();
            
            await LoadServicesAsync(vm);

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateInvoiceVM vm)
        {
            if (!ModelState.IsValid)
            {
                await LoadServicesAsync(vm);

                return View(vm);
            }

            try
            {
                var userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                string rootPath = _hostingEnvironment.WebRootPath;

                var files = HttpContext.Request.Form.Files;

                // =========================
                // ORIGINAL INVOICE PDF
                // =========================

                var originalInvoiceFile = files
                    .FirstOrDefault(f => f.Name == "OriginalInvoiceFile");

                if (originalInvoiceFile == null)
                    throw new Exception(
                        "Invoice PDF is required.");

                string invoicesFolder = Path.Combine(
                    rootPath,
                    @"uploads\invoices");

                Directory.CreateDirectory(invoicesFolder);

                string invoiceFileName =
                    Guid.NewGuid().ToString();

                string invoiceExtension =
                    Path.GetExtension(
                        originalInvoiceFile.FileName);

                string invoiceFullPath = Path.Combine(
                    invoicesFolder,
                    invoiceFileName + invoiceExtension);

                using (var stream = new FileStream(
                    invoiceFullPath,
                    FileMode.Create))
                {
                    await originalInvoiceFile
                        .CopyToAsync(stream);
                }

                vm.Invoice.OriginalFilePath =
                    @"/uploads/invoices/"
                    + invoiceFileName
                    + invoiceExtension;

                // =========================
                // PAYMENT PROOF (OPTIONAL)
                // =========================

                var paymentProofFile = files
                    .FirstOrDefault(f => f.Name == "PaymentProofFile");

                if (paymentProofFile != null)
                {
                    string proofsFolder = Path.Combine(
                        rootPath,
                        @"uploads\payment-proofs");

                    Directory.CreateDirectory(proofsFolder);

                    string proofFileName =
                        Guid.NewGuid().ToString();

                    string proofExtension =
                        Path.GetExtension(
                            paymentProofFile.FileName);

                    string proofFullPath = Path.Combine(
                        proofsFolder,
                        proofFileName + proofExtension);

                    using (var stream = new FileStream(
                        proofFullPath,
                        FileMode.Create))
                    {
                        await paymentProofFile
                            .CopyToAsync(stream);
                    }

                    vm.Invoice.PaymentProofPath =
                        @"/uploads/payment-proofs/"
                        + proofFileName
                        + proofExtension;
                }

                // =========================
                // CREATE
                // =========================

                await _invoiceService.CreateAsync(
                    vm.Invoice,
                    userId!);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                await LoadServicesAsync(vm);

                return View(vm);
            }
        }

        // =========================
        // EDIT - GET
        // =========================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);
            
            try
            {
                var service = await _invoiceService.GetByIdAsync(id, userId);

                var dto = new UpdateInvoiceDto
                {
                    Id = service.Id,
                    ServiceId = service.Id,
                    Amount = service.Amount
                };

                return View(dto);
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        private async Task LoadServicesAsync(
            CreateInvoiceVM vm)
        {
            var services = await _serviceService
                .GetAllAsync();

            vm.Services = services
                .Where(s => s.IsActive)
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Name
                });
        }
    }
}
