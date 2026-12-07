using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.DTOs.Car
{
    public class UpdateCarDto
    {
        public string Brand {get; set;}
        public string Model {get; set;}

        public int Year {get; set;}
        public string LicenceNumber {get; set;}

    }
}
