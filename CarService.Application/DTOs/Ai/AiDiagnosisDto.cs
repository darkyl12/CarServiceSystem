using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.DTOs.Ai
{
    public class AiDiagnosisDto
    {
        public Guid Id { get; set; }
        public Guid CarId { get; set; }
        public string Description { get; set; } = null!;
        public string Diagnosis { get; set; } = null!;
        public string? Recommendations { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
