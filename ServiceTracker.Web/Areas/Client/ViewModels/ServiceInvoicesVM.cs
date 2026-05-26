using ServiceTracker.Contracts.DTOs.Invoices;
using ServiceTracker.Contracts.DTOs.MonthlyExpenses;
using ServiceTracker.Contracts.DTOs.Services;
using ServiceTracker.Contracts.DTOs.ServiceStatistics;

namespace ServiceTracker.Web.Areas.Client.ViewModels
{
    public class ServiceInvoicesVM
    {
        public ServiceDto Service { get; set; } = null!;

        public IEnumerable<InvoiceDto> Invoices { get; set; }
            = Enumerable.Empty<InvoiceDto>();

        public IEnumerable<MonthlyExpensesDto> ServiceExpenses { get; set; }
            = Enumerable.Empty<MonthlyExpensesDto>();

        public ServiceStatisticsDto ServiceStatistics { get; set; }
            = new ServiceStatisticsDto();
    }
}
