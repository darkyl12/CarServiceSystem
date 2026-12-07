using CarService.Domain.Common;
using CarService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarService.Domain.Entities
{
    public class AvailabilitySlot :BaseEntity
    {
        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public SlotStatus Status { get; set; } = SlotStatus.Available;

        // Foreign Key

        public Guid ShopId { get; set; }

        // Navigation Properties

        public ServiceShop Shop { get; set; } = null!;

        public Booking? Booking { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;
    }
}
