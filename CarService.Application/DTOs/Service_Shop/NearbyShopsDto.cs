using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.DTOs.Service_Shop
{
    public class NearbyShopsDto
    {
        public double latitude { get; set;}
        public double longitude { get; set;}
        public double RadiusInKm { get; set;}
    }
}
