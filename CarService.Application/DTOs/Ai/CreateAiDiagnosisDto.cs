using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarService.Application.DTOs.Ai
{
    public class CreateAiDiagnosisDto
    {
        
        public Guid CarId { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = null!;
        [Url]
        public string? ImageUrl { get; set; }
    }
}
