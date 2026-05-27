using Microsoft.EntityFrameworkCore;
using ServiceTracker.Contracts.DTOs.Invoices;
using ServiceTracker.Contracts.DTOs.InvoiceServiceCard;
using ServiceTracker.Contracts.DTOs.MonthlyExpenses;
using ServiceTracker.Contracts.DTOs.Services;
using ServiceTracker.Contracts.DTOs.ServiceStatistics;
using ServiceTracker.Contracts.Interfaces;
using ServiceTracker.Domain.Entities;
using ServiceTracker.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTracker.Infrastructure.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly ApplicationDbContext _context;

        public InvoiceService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ========================
        // CREATE
        // ========================
        public async Task<InvoiceDto> CreateAsync(CreateInvoiceDto dto, string userId)
        {
            // =========================
            // VALIDAR DUPLICADOS
            // =========================
            var exists = await _context.Invoices
                .AnyAsync(i =>
                    i.UserId == userId &&
                    i.ServiceId == dto.ServiceId &&
                    i.Amount == dto.Amount &&
                    i.Date == dto.Date);

            if (exists)
                throw new Exception("This invoice already exists.");

            // =========================
            // VALIDAR SERVICE
            // =========================

            var serviceExists = await _context.Services
                .AnyAsync(s =>
                    s.Id == dto.ServiceId &&
                    s.IsActive);

            if (!serviceExists)
                throw new Exception("Service not found.");

            var invoice = new Invoice
            {
                UserId = userId,
                ServiceId = dto.ServiceId,
                Amount = dto.Amount!.Value,
                Date = dto.Date!.Value,
                IsPaid = dto.IsPaid,
                OriginalFilePath = dto.OriginalFilePath!,
                PaymentProofPath = dto.PaymentProofPath
            };

            _context.Invoices.Add(invoice);

            await _context.SaveChangesAsync();

            var createdInvoice = await _context.Invoices
                .Include(i => i.Service)
                .FirstOrDefaultAsync(i => i.Id == invoice.Id)
                ?? throw new Exception("Invoice creation failed.");

            return MapToDto(createdInvoice);
        }

        // ========================
        // DELETE
        // ========================
        public async Task DeleteAsync(int id, string userId)
        {
            var invoice = await _context.Invoices
                .FirstOrDefaultAsync(i =>
                    i.Id == id &&
                    i.UserId == userId);

            if (invoice == null)
                throw new Exception("Invoice not found.");

            _context.Invoices.Remove(invoice);
            await _context.SaveChangesAsync();
        }

        // ========================
        // GET ALL
        // ========================
        public async Task<IEnumerable<InvoiceDto>> GetAllAsync(string userId)
        {
            return await _context.Invoices
                .Where(i => i.UserId == userId)
                .Select(s => new InvoiceDto
                {
                    Id = s.Id,
                    ServiceId = s.ServiceId,
                    ServiceName = s.Service.Name,
                    Amount = s.Amount,
                    Date = s.Date,
                    IsPaid = s.IsPaid,
                    PaymentProofPath = s.PaymentProofPath,
                    OriginalFilePath = s.OriginalFilePath

                })
                .ToListAsync();
        }

        // ========================
        // GET BY ID
        // ========================
        public async Task<InvoiceDto> GetByIdAsync(int id, string userId)
        {
            var invoice = await _context.Invoices
                .Where(i =>
                    i.Id == id &&
                    i.UserId == userId)
                .Select(i => new InvoiceDto
                {
                    Id = i.Id,
                    ServiceId = i.ServiceId,
                    ServiceName = i.Service.Name,
                    Amount = i.Amount,
                    Date = i.Date,
                    IsPaid = i.IsPaid,
                    PaymentProofPath = i.PaymentProofPath,
                    OriginalFilePath = i.OriginalFilePath
                })
                .FirstOrDefaultAsync();

            if (invoice == null)
                throw new Exception("Invoice not found.");

            return invoice;
        }

        // ========================
        // UPDATE
        // ========================
        public async Task UpdateAsync(UpdateInvoiceDto dto, string userId)
        {

            // =========================
            // VALIDAR INVOICE
            // =========================

            var invoice = await _context.Invoices
                .FirstOrDefaultAsync(s =>
                    s.Id == dto.Id &&
                    s.UserId == userId);

            if (invoice == null)
                throw new Exception("Invoice not found.");

            // =========================
            // VALIDAR SERVICE
            // =========================
            var serviceExists = await _context.Services
                .AnyAsync(s =>
                    s.Id == dto.ServiceId &&
                    s.IsActive);

            if (!serviceExists)
                throw new Exception("Service not found.");

            // =========================
            // VALIDAR DUPLICADOS
            // =========================
            var exists = await _context.Invoices
                .AnyAsync(i =>
                    i.Id != dto.Id &&
                    i.UserId == userId &&
                    i.ServiceId == dto.ServiceId &&
                    i.Amount == dto.Amount &&
                    i.Date == dto.Date);

            if (exists)
                throw new Exception("Invoice already exists.");

            // =========================
            // UPDATE
            // =========================
            invoice.ServiceId = dto.ServiceId;
            invoice.Amount = dto.Amount;
            invoice.Date = dto.Date;
            invoice.IsPaid = dto.IsPaid;
            invoice.PaymentProofPath = dto.PaymentProofPath;
            invoice.OriginalFilePath = dto.OriginalFilePath;

            await _context.SaveChangesAsync();
        }

        // =========================
        // MAPPING
        // =========================
        private static InvoiceDto MapToDto(Domain.Entities.Invoice invoice)
        {
            return new InvoiceDto
            {
                Id = invoice.Id,
                ServiceId = invoice.ServiceId,
                ServiceName = invoice.Service.Name,
                Amount = invoice.Amount,
                Date = invoice.Date,
                IsPaid = invoice.IsPaid,
                PaymentProofPath = invoice.PaymentProofPath,
                OriginalFilePath = invoice.OriginalFilePath

            };
        }

        // =========================
        // GET BY SERVICE
        // =========================
        public async Task<IEnumerable<InvoiceDto>> GetByServiceAsync(int serviceId, string userId)
        {
            return await _context.Invoices
                .Where(i =>
                    i.UserId == userId &&
                    i.ServiceId == serviceId)
                .OrderByDescending(i => i.Date)
                .Select(s => new InvoiceDto
                {
                    Id = s.Id,
                    ServiceId = s.ServiceId,
                    ServiceName = s.Service.Name,
                    Amount = s.Amount,
                    Date = s.Date,
                    IsPaid = s.IsPaid,
                    PaymentProofPath = s.PaymentProofPath,
                    OriginalFilePath = s.OriginalFilePath

                })
                .ToListAsync();
        }

        // =========================
        // GET USER SERVICES
        // =========================
        public async Task<IEnumerable<InvoiceServiceCardDto>> GetUserServicesAsync(string userId)
        {
            return await _context.Invoices
                .Where(i => i.UserId == userId)
                .GroupBy(i => new
                {
                    i.ServiceId,
                    i.Service.Name,
                    i.Service.Image
                })
                .Select(g => new InvoiceServiceCardDto
                {
                    ServiceId = g.Key.ServiceId,
                    ServiceName = g.Key.Name,
                    ServiceImage = g.Key.Image,
                    InvoiceCount = g.Count(),
                    TotalSpent = g.Sum(i => i.Amount)
                })
                .ToListAsync();
        }

        // =========================
        // GET EXPENSES BY SERVICE
        // =========================
        public async Task<IEnumerable<MonthlyExpensesDto>> GetServiceMonthlyExpensesAsync(string userId, int serviceId)
        {
            return await _context.Invoices
                .Where(i => i.UserId == userId && i.ServiceId == serviceId)
                .OrderBy(i => i.Date)
                .Select(g => new MonthlyExpensesDto
                {
                    Month = g.Date.ToString("MMM yy"),
                    TotalAmount = g.Amount
                })
                .ToListAsync();
        }

        // ========================
        // GET SERVICE STATISTICS
        // ========================

        public async Task<ServiceStatisticsDto> GetServiceStatisticsAsync(string userId, int serviceId)
        {
            var invoices = await _context.Invoices
                .Where(i => i.UserId == userId && i.ServiceId == serviceId)
                .ToListAsync();

            if (!invoices.Any())
            {
                return new ServiceStatisticsDto
                {
                    AverageExpense = 0,
                    TotalSpent = 0,
                    MonthlyChangePercentage = 0,
                    HighestExpense = null!,
                    LowestExpense = null!
                };
            }

            // Highest Expense
            var highestInvoice = invoices
                .OrderByDescending(i => i.Amount)
                .First();

            // Lowest Expense
            var lowestInvoice = invoices
                .OrderBy(i => i.Amount)
                .First();


            var serviceStatistics = new ServiceStatisticsDto
            {
                AverageExpense = invoices.Average(i => i.Amount),

                TotalSpent = invoices.Sum(i => i.Amount),

                HighestExpense = new MonthlyExpensesDto
                {
                    Month = highestInvoice.Date.ToString("MMM yy"),

                    TotalAmount = highestInvoice.Amount
                },


                LowestExpense = new MonthlyExpensesDto
                {
                    Month = lowestInvoice.Date.ToString("MMM yy"),

                    TotalAmount = lowestInvoice.Amount
                },
                
                MonthlyChangePercentage = CalculateMonthlyChangePercentage(invoices)
            };

            return serviceStatistics;
        }

        // ========================
        // HELPER: CALCULATE MONTHLY CHANGE PERCENTAGE
        // ========================

        private decimal CalculateMonthlyChangePercentage(
    List<Invoice> invoices)
        {
            if (invoices.Count < 2)
                return 0;

            // Agrupar por mes/año
            var monthlyTotals = invoices
                .GroupBy(i => new
                {
                    i.Date.Year,
                    i.Date.Month
                })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Total = g.Sum(i => i.Amount)
                })
                .OrderBy(g => g.Year)
                .ThenBy(g => g.Month)
                .ToList();

            // Necesitamos mínimo 2 meses
            if (monthlyTotals.Count < 2)
                return 0;

            var currentMonth =
                monthlyTotals.Last();

            var previousMonth =
                monthlyTotals[^2];

            // Evitar división por 0
            if (previousMonth.Total == 0)
                return 0;

            var percentage =
                ((currentMonth.Total - previousMonth.Total)
                / previousMonth.Total)
                * 100;

            return Math.Round(percentage, 2);
        }
    }
}
