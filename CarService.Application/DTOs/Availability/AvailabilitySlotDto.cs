using CarService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.DTOs.Availability
{
    public class AvailabilitySlotDto
    {
        public Guid Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public SlotStatus Status { get; set; }
        public Guid ShopId { get; set; }
    }
}
