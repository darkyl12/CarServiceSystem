using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarService.Application.DTOs.Service_Shop
{
    public class AddShopServiceDto
    {
        public Guid ServiceId { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(1, 1440)]
        public int DurationMinutes { get; set; }
    }
}
