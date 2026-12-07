using CarService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Domain.Entities
{
    public class ShopService : BaseEntity
    {
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
        public bool IsAvailable { get; set; } = true;

        // Foreign Keys
        public Guid ShopId { get; set; }
        public Guid ServiceId { get; set; }

        // Navigation Properties
        public ServiceShop Shop { get; set; } = null!;
        public Services Service { get; set; } = null!;

        public ICollection<Booking> Bookings { get; set; }
            = new List<Booking>();
    }
}
