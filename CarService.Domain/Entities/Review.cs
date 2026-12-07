using CarService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Domain.Entities
{
    public class Review :BaseEntity
    {
        public int Rating { get; set; }

        public string? Comment { get; set; }

        // Foreign Keys

        public Guid ServiceRecordId { get; set; }

        public Guid UserId { get; set; }

        // Navigation Properties

        public ServiceRecord ServiceRecord { get; set; } = null!;

        public User User { get; set; } = null!;
    }
}
