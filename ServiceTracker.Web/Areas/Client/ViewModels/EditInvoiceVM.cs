using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceTracker.Contracts.DTOs.Invoices;

namespace ServiceTracker.Web.Areas.Client.ViewModels
{
    public class EditInvoiceVM
    {
        public UpdateInvoiceDto Invoice { get; set; } = new();

        public IEnumerable<SelectListItem> Services
        { get; set; } = new List<SelectListItem>();
    }
}