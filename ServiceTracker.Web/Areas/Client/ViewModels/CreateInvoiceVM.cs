using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceTracker.Contracts.DTOs.Invoices;

namespace ServiceTracker.Web.Areas.Client.ViewModels
{
    public class CreateInvoiceVM
    {
        public CreateInvoiceDto Invoice { get; set; } = new();

        public IEnumerable<SelectListItem> Services{ get; set; } = new List<SelectListItem>();
    }
}
