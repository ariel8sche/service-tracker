using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTracker.Contracts.DTOs.Invoices
{
    public class CreateInvoiceDto
    {
        [Required]
        public int ServiceId { get; set; }

        [Required(ErrorMessage = "Enter the amount.")]
        public decimal? Amount { get; set; }

        [Required(ErrorMessage = "Enter the due date.")]
        public DateTime? Date { get; set; }

        public bool IsPaid { get; set; }

        public string? PaymentProofPath { get; set; }

        public string? OriginalFilePath { get; set; }
    }
}
