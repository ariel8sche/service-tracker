using ServiceTracker.Contracts.DTOs.Invoices;
using ServiceTracker.Contracts.DTOs.InvoiceServiceCard;
using ServiceTracker.Contracts.DTOs.MonthlyExpenses;
using ServiceTracker.Contracts.DTOs.ServiceStatistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTracker.Contracts.Interfaces
{
    public interface IInvoiceService
    {
        Task<InvoiceDto> CreateAsync(CreateInvoiceDto dto, string userId);
        Task<InvoiceDto> GetByIdAsync(int id, string userId);
        Task<IEnumerable<InvoiceDto>> GetAllAsync(string userId);
        Task UpdateAsync(UpdateInvoiceDto dto, string userId);
        Task DeleteAsync(int id, string userId);
        Task<IEnumerable<InvoiceDto>> GetByServiceAsync(int serviceId, string userId);
        Task<IEnumerable<InvoiceServiceCardDto>> GetUserServicesAsync(string userId);
        Task<IEnumerable<MonthlyExpensesDto>> GetServiceMonthlyExpensesAsync(string userId, int serviceId);
        Task<ServiceStatisticsDto> GetServiceStatisticsAsync(string userId, int serviceId);
    }
}
