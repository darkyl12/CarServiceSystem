using CarService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Domain.Entities
{
    public class RefreshToken :BaseEntity
    {
        public string TokenHash { get; set; } = null!;

        public DateTime ExpiresAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        public string? ReplacedByTokenHash { get; set; }

        // Foreign Key

        public Guid UserId { get; set; }

        // Navigation Property

        public User User { get; set; } = null!;
    }
}
