using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.DTOs.Car
{
    public class CarDtoRespones
    {
        public Guid Id { get; set; }
        public string Brand { get; set; } = null!;
        public string Model { get; set; } = null!;
        public int Year { get; set; }
        public string LicenseNumber { get; set; } = null!;
    }
}
