
using CarService.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace CarService.Domain.Entities
{
    public class User : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public DateOnly DateOfBirth { get; set; }

        public Gender Gender { get; set; }

        public string Address { get; set; } = null!;

        public string State { get; set; } = null!;

        public string City { get; set; } = null!;

        public ICollection<Car> Cars { get; set; } = new List<Car>();

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

        public ICollection<AiDiagnosticLog> AiDiagnoses { get; set; } = new List<AiDiagnosticLog>();

        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

        public ServiceShop? ManagedShop { get; set; } 
    }
}

