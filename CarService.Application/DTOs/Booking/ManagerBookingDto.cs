using CarService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.DTOs.Booking
{
    public class ManagerBookingDto
    {
        public Guid Id { get; set; }

        public string BookingCode { get; set; } = null!;

        public BookingStatus Status { get; set; }

        public Guid UserId { get; set; }

        public Guid CarId { get; set; }

        public Guid ShopServiceId { get; set; }

        public Guid AvailabilitySlotId { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
