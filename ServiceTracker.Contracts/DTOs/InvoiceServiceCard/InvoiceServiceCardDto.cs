using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTracker.Contracts.DTOs.InvoiceServiceCard
{
    public class InvoiceServiceCardDto
    {
        public int ServiceId { get; set; }

        public string ServiceName { get; set; } = null!;

        public string? ServiceImage { get; set; }

        public int InvoiceCount { get; set; }

        public decimal TotalSpent { get; set; }
    }
}
