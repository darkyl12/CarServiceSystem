using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.DTOs.Review
{
    public class ReviewDto
    {
        public Guid Id { get; set; }

        public Guid ServiceRecordId { get; set; }

        public string UserName { get; set; } = null!;

        public int Rating { get; set; }

        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
