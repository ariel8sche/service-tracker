using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTracker.Contracts.DTOs.Invoices
{
    public class InvoiceDto
    {
        public int Id { get; set; }

        public int ServiceId { get; set; }

        public string ServiceName { get; set; } = null!;

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        public bool IsPaid { get; set; }

        public string? PaymentProofPath { get; set; }

        public string OriginalFilePath { get; set; } = null!;
    }
}
