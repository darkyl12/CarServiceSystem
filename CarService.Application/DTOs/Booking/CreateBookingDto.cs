
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarService.Application.DTOs.Booking
{
    public class CreateBookingDto
    {
        [Required]

        public Guid CarId {get;set;}
        [Required]
        public Guid ShopServiceId { get;set;}
        [Required]
        public Guid AvailabilitySlotId { get;set;}
        [MaxLength(500)]
        public string? Notes {get;set;}
    }
}
