using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.DTOs.Service_Shop
{
    public class ServiceShopDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string Address { get; set; } = null!;

        public string State { get; set; } = null!;

        public string City { get; set; } = null!;

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public string PhoneNumber { get; set; } = null!;

        public double Rating { get; set; }

    }
}
