using CarService.Domain.Common;
using CarService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Domain.Entities
{
    public class Notification :BaseEntity
    {
        public string Title { get; set; } = null!;

        public string Message { get; set; } = null!;

        public NotificationType Type { get; set; }

        public bool IsRead { get; set; } = false;

        // Foreign Key

        public Guid UserId { get; set; }

        // Navigation Property

        public User User { get; set; } = null!;
    }
}
