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
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IInvoiceService _invoiceService;
        private readonly IServiceService _serviceService;

        // =========================
        // CONSTRUCTOR
        // =========================
        public InvoicesController(IInvoiceService invoiceService, IServiceService serviceService, IWebHostEnvironment hostingEnvironment)
        {
            _invoiceService = invoiceService;
            _serviceService = serviceService;
            _hostingEnvironment = hostingEnvironment;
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

            var service = await _serviceService
                .GetByIdAsync(id);

            var serviceInvoices = new ServiceInvoicesVM
            {
                Service = service!,
                Invoices = invoices
            };

            await LoadServicesExpensesAsync(serviceInvoices);

            return View(serviceInvoices);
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
        public async Task<IActionResult> Create(CreateInvoiceVM vm)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors);

                foreach (var error in errors)
                {
                    Console.WriteLine(error.ErrorMessage);
                }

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
        // DELETE
        // =========================
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);
            try
            {
                // existing invoice
                var invoice = await _invoiceService.GetByIdAsync(id, userId!);

                // Delete invoice from database
                await _invoiceService.DeleteAsync(id, userId!);

                // Delete associated files

                string rootPath = _hostingEnvironment.WebRootPath;

                var originalInvoicePath = Path.Combine(
                    rootPath,
                    invoice.OriginalFilePath.TrimStart('/').Replace("/", "\\"));

                if (System.IO.File.Exists(originalInvoicePath))
                {
                    System.IO.File.Delete(originalInvoicePath);
                }

                if (!string.IsNullOrEmpty(invoice.PaymentProofPath))
                {
                    var paymentProofPath = Path.Combine(
                        rootPath,
                        invoice.PaymentProofPath.TrimStart('/').Replace("/", "\\"));

                    if (System.IO.File.Exists(paymentProofPath))
                    {
                        System.IO.File.Delete(paymentProofPath);
                    }
                }

                var remainingInvoices = await _invoiceService.GetByServiceAsync(
                        invoice.ServiceId,
                        userId!);

                if (!remainingInvoices.Any())
                {
                    return Json(new
                    {
                        success = true,
                        redirectUrl = Url.Action(nameof(Index))
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = true
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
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
                var invoice = await _invoiceService.GetByIdAsync(id, userId);

                var updateInvoiceDto = new UpdateInvoiceDto
                {
                    Id = invoice.Id,
                    ServiceId = invoice.ServiceId,
                    Amount = invoice.Amount,
                    Date = invoice.Date,
                    IsPaid = invoice.IsPaid,
                    OriginalFilePath = invoice.OriginalFilePath,
                    PaymentProofPath = invoice.PaymentProofPath
                };

                var vm = new EditInvoiceVM
                {
                    Invoice = updateInvoiceDto
                };

                await LoadServicesAsync(vm);

                return View(vm);
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditInvoiceVM vm)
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

                var existingInvoice = await _invoiceService.GetByIdAsync(vm.Invoice.Id, userId);

                // =========================
                // FILES
                // =========================

                // NEW ORIGINAL INVOICE
                var newOriginalInvoiceFile = files
                    .FirstOrDefault(f => f.Name == "OriginalInvoiceFile");

                if (newOriginalInvoiceFile != null && newOriginalInvoiceFile.Length > 0)
                {
                    if (!string.IsNullOrEmpty(existingInvoice.OriginalFilePath))
                    {
                        string oldPath = Path.Combine(
                            rootPath,
                            existingInvoice
                                .OriginalFilePath
                                .TrimStart('/')
                                .Replace("/", "\\"));

                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    string invoicesFolder = Path.Combine(
                        rootPath,
                        @"uploads\invoices");

                    Directory.CreateDirectory(invoicesFolder);

                    string invoiceFileName =
                        Guid.NewGuid().ToString();

                    string extension =
                        Path.GetExtension(
                            newOriginalInvoiceFile.FileName);

                    string fullPath = Path.Combine(
                        invoicesFolder,
                        invoiceFileName + extension);

                    using (var stream = new FileStream(
                        fullPath,
                        FileMode.Create))
                    {
                        await newOriginalInvoiceFile
                            .CopyToAsync(stream);
                    }

                    // REPLACE PATH
                    vm.Invoice.OriginalFilePath =
                        "/uploads/invoices/"
                        + invoiceFileName
                        + extension;
                }
                else
                {
                    vm.Invoice.OriginalFilePath =
                        existingInvoice.OriginalFilePath;
                }

                // NEW PAYMENT PROOF
                var newPaymentProofFile = files
                    .FirstOrDefault(f => f.Name == "PaymentProofFile");

                if (newPaymentProofFile != null && newPaymentProofFile.Length > 0)
                {
                    if (!string.IsNullOrEmpty(existingInvoice.PaymentProofPath))
                    {
                        string oldPath = Path.Combine(
                            rootPath,
                            existingInvoice
                                .PaymentProofPath
                                .TrimStart('/')
                                .Replace("/", "\\"));

                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    string proofsFolder = Path.Combine(
                        rootPath,
                        @"uploads/payment-proofs");

                    Directory.CreateDirectory(proofsFolder);

                    string proofFileName =
                        Guid.NewGuid().ToString();

                    string extension =
                        Path.GetExtension(
                            newPaymentProofFile.FileName);

                    string fullPath = Path.Combine(
                        proofsFolder,
                        proofFileName + extension);

                    using (var stream = new FileStream(
                        fullPath,
                        FileMode.Create))
                    {
                        await newPaymentProofFile
                            .CopyToAsync(stream);
                    }

                    // REPLACE PATH
                    vm.Invoice.PaymentProofPath =
                        "/uploads/payment-proofs/"
                        + proofFileName
                        + extension;
                }
                else
                {
                    vm.Invoice.PaymentProofPath =
                        existingInvoice.PaymentProofPath;
                }

                await _invoiceService.UpdateAsync(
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
        // PRIVATE METHODS
        // =========================

        private async Task LoadServicesAsync(IHasServices vm)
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

        private async Task LoadServicesExpensesAsync(ServiceInvoicesVM vm)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            vm.ServiceExpenses = await _invoiceService
                .GetServiceMonthlyExpensesAsync(userId, vm.Service.Id);

            vm.ServiceStatistics = await _invoiceService
                .GetServiceStatisticsAsync(userId, vm.Service.Id);
        }
    }
}