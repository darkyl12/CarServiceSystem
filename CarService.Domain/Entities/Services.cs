using CarService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Domain.Entities
{
    public class Services : BaseEntity
    {
        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        // Navigation Property

        public ICollection<ShopService> ShopServices { get; set; }
            = new List<ShopService>();
    }
}
