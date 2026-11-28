using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTracker.Domain.Entities
{
    public class Service
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Service Name")]
        public string Name { get; set; } = null!;

        [DataType(DataType.ImageUrl)]
        [Display(Name = "Image")]
        public string? Image { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
