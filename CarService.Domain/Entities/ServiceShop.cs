using CarService.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarService.Domain.Entities
{
    public class ServiceShop : BaseEntity
    {
        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string Address { get; set; } = null!;

        public string State { get; set; } = null!;

        public string City { get; set; } = null!;

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public string PhoneNumber { get; set; } = null!;

        public double Rating { get; set; }

        public bool IsActive { get; set; } = true;

        // Foreign Key

        public Guid? ManagerId { get; set; }
        public User? Manager { get; set; }

        public ICollection<ShopService> ShopServices { get; set; }
            = new List<ShopService>();

        public ICollection<AvailabilitySlot> AvailabilitySlots { get; set; }
            = new List<AvailabilitySlot>();
    }
}