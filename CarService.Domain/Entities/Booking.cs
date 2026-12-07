using CarService.Domain.Common;
using CarService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CarService.Domain.Entities
{
    public class Booking :BaseEntity
    {
        public string BookingCode { get; set; } = null!;

        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public string? Notes { get; set; }

        // Foreign Keys

        public Guid UserId { get; set; }

        public Guid CarId { get; set; }

        public Guid ShopServiceId { get; set; }

        public Guid AvailabilitySlotId { get; set; }

        // Navigation Properties

        public User User { get; set; } = null!;

        public Car Car { get; set; } = null!;

        public ShopService ShopService { get; set; } = null!;

        public AvailabilitySlot AvailabilitySlot { get; set; } = null!;

        public ServiceRecord? ServiceRecord { get; set; }
    }
}

