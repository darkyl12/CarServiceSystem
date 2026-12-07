using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.DTOs.ServiceRecord
{
    public class ServiceRecordDto
    {
        public Guid Id { get; set; }

        public Guid BookingId { get; set; }

        public string WorkDescription { get; set; } = null!;

        public decimal LaborCost { get; set; }

        public decimal PartsCost { get; set; }

        public decimal TotalCost { get; set; }

        public DateTime CompletedAt { get; set; }
    }
}
