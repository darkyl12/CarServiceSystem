using CarService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Domain.Entities
{
    public class ServiceRecord :BaseEntity
    {
        public string WorkDescription { get; set; } = null!;

        public decimal LaborCost { get; set; }

        public decimal PartsCost { get; set; }

        public decimal TotalCost { get; set; }

        public DateTime CompletedAt { get; set; }

        // Foreign Key

        public Guid BookingId { get; set; }

        // Navigation Properties

        public Booking Booking { get; set; } = null!;

        public Review? Review { get; set; }
    }
}
