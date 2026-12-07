using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarService.Application.DTOs.Ai
{
    internal class CreateAiDiagnosisRequest
    {
        [Required]
        public Guid CarId { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = null!;

        public IFormFile? Image { get; set; }
    }
}
