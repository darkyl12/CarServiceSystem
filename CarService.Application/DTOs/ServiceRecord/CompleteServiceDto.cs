using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarService.Application.DTOs.ServiceRecord
{
    public class CompleteServiceDto
    {
        [Required]
        public string WorkDescription { get; set; } = null;
        [Range(0, int.MaxValue)]
        public  decimal LaborCost { get; set;  }
        [Range(0, int.MaxValue)]
        public decimal PartsCost { get; set; }
    }
}
