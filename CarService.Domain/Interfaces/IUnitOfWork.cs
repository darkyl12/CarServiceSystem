
using CarService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable { 
        IGenericRepository<Car> Cars { get; }
        IGenericRepository<ServiceShop> Shops { get; }
        IGenericRepository<Services> Services { get; }
        IGenericRepository<ShopService> ShopServices { get; }
        IGenericRepository<Booking> Bookings { get; }
        IGenericRepository<AvailabilitySlot> AvailabilitySlots { get; }
        IGenericRepository<ServiceRecord> ServiceRecords { get; }
        IGenericRepository<Review> Reviews { get; }
        IGenericRepository<AiDiagnosticLog> AiDiagnoses { get; }
        IGenericRepository<Notification> Notifications { get; }

        Task<int> SaveChangesAsync();

    }
}
