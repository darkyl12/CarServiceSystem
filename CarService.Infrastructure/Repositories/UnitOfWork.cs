using CarService.Domain.Interfaces;
using CarService.Domain.Entities;
using CarService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork { 
        private readonly ApplicationDbContext _context;
         
        public IGenericRepository<Car> Cars { get; }
        public IGenericRepository<ServiceShop> Shops { get; }
        public IGenericRepository<CarService.Domain.Entities.Services> Services { get; }
        public IGenericRepository<ShopService> ShopServices { get; }
        public IGenericRepository<Booking> Bookings { get; }
        public IGenericRepository<AvailabilitySlot> AvailabilitySlots { get; }
        public IGenericRepository<ServiceRecord> ServiceRecords { get; }
        public IGenericRepository<Notification> Notifications { get; }
        public IGenericRepository<Review> Reviews { get; }
        public IGenericRepository<AiDiagnosticLog> AiDiagnoses { get; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Cars = new GenericRepository<Car>(_context);
            Shops = new GenericRepository<ServiceShop>(_context);
            Services = new GenericRepository<CarService.Domain.Entities.Services>(_context);
            ShopServices = new GenericRepository<ShopService>(_context);
            Bookings = new GenericRepository<Booking>(_context);
            AvailabilitySlots = new GenericRepository<AvailabilitySlot>(_context);
            ServiceRecords = new GenericRepository<ServiceRecord>(_context);
            Reviews = new GenericRepository<Review>(_context);
            AiDiagnoses = new GenericRepository<AiDiagnosticLog>(_context);
            Notifications = new GenericRepository<Notification>(_context);
        }
    
        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
