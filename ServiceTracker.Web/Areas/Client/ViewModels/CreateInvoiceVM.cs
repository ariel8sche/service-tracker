using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceTracker.Contracts.DTOs.Invoices;
using ServiceTracker.Contracts.Interfaces;

namespace ServiceTracker.Web.Areas.Client.ViewModels
{
    public class CreateInvoiceVM: IHasServices
    {
        public CreateInvoiceDto Invoice { get; set; } = new();

        public IEnumerable<SelectListItem> Services { get; set; } = new List<SelectListItem>();
    }
}