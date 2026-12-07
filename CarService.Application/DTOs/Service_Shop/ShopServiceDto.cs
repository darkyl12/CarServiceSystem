using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.DTOs.Service_Shop
{
    public class ShopServiceDto
    {
        public Guid Id { get; set; }

        public Guid ServiceId { get; set; }

        public string ServiceName { get; set; } = null!;

        public string Description { get; set; } = null!;

        public decimal Price { get; set; }

        public int DurationMinutes { get; set; }

    }
}
