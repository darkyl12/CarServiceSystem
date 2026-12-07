using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarService.Application.DTOs.Car
{
    public class CreateCarDtos
    {
        [Required]
        [MaxLength(50)]
        public string Brand { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string Model { get; set; } = null!;

        [Range(1900, 2026)]
        public int Year { get; set; }

        [Required]
        [MaxLength(20)]
        public string LicenseNumber { get; set; } = null!;
    }
}
