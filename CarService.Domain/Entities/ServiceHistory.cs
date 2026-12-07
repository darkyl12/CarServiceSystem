using CarService.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CarService.Domain.Entities
{
    public class ServiceHistory : BaseEntity
    {
        [Required]
        public DateTime ServiceDate { get; set; } = DateTime.UtcNow;

        [Required]
        public string WorkDone { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Cost { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        // Foreign Key to Car (Guid)
        [Required]
        [ForeignKey("Car")]
        public Guid CarId { get; set; }
        public Car Car { get; set; } = null!;

        // Optional Foreign Key to ServiceShop (Guid?)
        [ForeignKey("ServiceShop")]
        public Guid ServiceShopId { get; set; }
        public ServiceShop ServiceShop { get; set; }
    }
}
