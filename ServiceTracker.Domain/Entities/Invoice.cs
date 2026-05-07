using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTracker.Domain.Entities
{
    public class Invoice
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        [Required]
        public int ServiceId { get; set; }

        [Required]
        [Display(Name = "Service")]
        public Service Service { get; set; } = null!;

        [Required]
        [Display(Name = "Amount")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Invoice Date")]
        public DateTime Date { get; set; }

        [Required]
        [Display(Name = "Is Paid")]
        public bool IsPaid { get; set; }
        [Display(Name = "Payment Proof File Path")]
        public string? PaymentProofPath { get; set; }

        [Required]
        [Display(Name = "Original Invoice File Path")]
        public string? OriginalFilePath { get; set; }
    }
}
