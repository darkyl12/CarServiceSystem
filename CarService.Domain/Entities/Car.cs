using CarService.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CarService.Domain.Entities
{
    public class Car : BaseEntity
    {
        public string Brand { get; set; } = null!;

        public string Model { get; set; } = null!;

        public int Year { get; set; }

        public string LicenseNumber { get; set; } = null!;

        // Foreign Key

        public Guid UserId { get; set; }

        // Navigation Property

        public User User { get; set; } = null!;
    }
}
