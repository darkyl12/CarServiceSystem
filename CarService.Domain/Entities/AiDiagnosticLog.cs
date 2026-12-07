using CarService.Domain.Common;
using CarService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CarService.Domain.Entities
{
    public class AiDiagnosticLog :BaseEntity
    {
        public string Question { get; set; } = null!;

        public string? ImageUrl { get; set; }

        public string? AiResponse { get; set; }

        public DiagnosisStatus Status { get; set; }
            = DiagnosisStatus.Pending;

        public string? ErrorMessage { get; set; }

        // Foreign Keys

        public Guid UserId { get; set; }

        public Guid? CarId { get; set; }

        // Navigation Properties

        public User User { get; set; } = null!;

        public Car? Car { get; set; }
    }
}
