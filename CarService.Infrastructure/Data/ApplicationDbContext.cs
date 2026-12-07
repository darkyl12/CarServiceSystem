
using CarService.Domain.Common;
using CarService.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure.Data;

public class ApplicationDbContext :
    IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets

    public DbSet<Car> Cars => Set<Car>();

    public DbSet<ServiceShop> Shops => Set<ServiceShop>();

    public DbSet<CarService.Domain.Entities.Services> Services => Set<CarService.Domain.Entities.Services>();

    public DbSet<ShopService> ShopServices => Set<ShopService>();

    public DbSet<Booking> Bookings => Set<Booking>();

    public DbSet<AvailabilitySlot> AvailabilitySlots => Set<AvailabilitySlot>();

    public DbSet<ServiceRecord> ServiceRecords => Set<ServiceRecord>();

    public DbSet<Review> Reviews => Set<Review>();

    public DbSet<AiDiagnosticLog> AiDiagnoses => Set<AiDiagnosticLog>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Global Configurations

        ConfigureSoftDelete(builder);

        // Car Configuration

        builder.Entity<Car>()
            .HasOne(c => c.User)
            .WithMany(u => u.Cars)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Car>()
            .HasIndex(c => c.LicenseNumber)
            .IsUnique();

        // Shop Configuration

            builder.Entity<ServiceShop>()
         .HasOne(s => s.Manager)
         .WithOne(u => u.ManagedShop)
         .HasForeignKey<ServiceShop>(s => s.ManagerId)
         .OnDelete(DeleteBehavior.Restrict);
        // ShopService Configuration

            builder.Entity<ShopService>()
         .HasOne(ss => ss.Shop)
         .WithMany(s => s.ShopServices)
         .HasForeignKey(ss => ss.ShopId)
         .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ShopService>()
        .HasOne(ss => ss.Service)
        .WithMany(s => s.ShopServices)
        .HasForeignKey(ss => ss.ServiceId)
        .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ShopService>()
        .HasIndex(ss => new { ss.ShopId, ss.ServiceId })
        .IsUnique()
        ;
            builder.Entity<ShopService>()
            .HasOne(ss => ss.Service)
            .WithMany(s => s.ShopServices)
            .HasForeignKey(ss => ss.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ShopService>()
            .HasIndex(ss => new { ss.ShopId, ss.ServiceId })
            .IsUnique();

        builder.Entity<ShopService>()
            .Property(ss => ss.Price)
            .HasPrecision(18, 2);

        // AvailabilitySlot Configuration

        builder.Entity<AvailabilitySlot>()
            .HasOne(a => a.Shop)
            .WithMany(s => s.AvailabilitySlots)
            .HasForeignKey(a => a.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<AvailabilitySlot>()
            .HasOne(a => a.Booking)
            .WithOne(b => b.AvailabilitySlot)
            .HasForeignKey<Booking>(b => b.AvailabilitySlotId)
            .OnDelete(DeleteBehavior.Restrict);

        // Booking Configuration

        builder.Entity<Booking>()
            .HasOne(b => b.User)
            .WithMany(u => u.Bookings)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Booking>()
            .HasOne(b => b.Car)
            .WithMany()
            .HasForeignKey(b => b.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Booking>()
            .HasOne(b => b.ShopService)
            .WithMany(ss => ss.Bookings)
            .HasForeignKey(b => b.ShopServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Booking>()
            .HasIndex(b => b.BookingCode)
            .IsUnique();

        // ServiceRecord Configuration

        builder.Entity<ServiceRecord>()
            .HasOne(sr => sr.Booking)
            .WithOne(b => b.ServiceRecord)
            .HasForeignKey<ServiceRecord>(sr => sr.BookingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ServiceRecord>()
            .HasIndex(sr => sr.BookingId)
            .IsUnique();

        builder.Entity<ServiceRecord>()
            .Property(sr => sr.LaborCost)
            .HasPrecision(18, 2);

        builder.Entity<ServiceRecord>()
            .Property(sr => sr.PartsCost)
            .HasPrecision(18, 2);

        builder.Entity<ServiceRecord>()
            .Property(sr => sr.TotalCost)
            .HasPrecision(18, 2);

        // Review Configuration

        builder.Entity<Review>()
            .HasOne(r => r.ServiceRecord)
            .WithOne(sr => sr.Review)
            .HasForeignKey<Review>(r => r.ServiceRecordId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Review>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Review>()
            .HasIndex(r => r.ServiceRecordId)
            .IsUnique();

        // AI Diagnosis Configuration

        builder.Entity<AiDiagnosticLog>()
            .HasOne(a => a.User)
            .WithMany(u => u.AiDiagnoses)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<AiDiagnosticLog>()
            .HasOne(a => a.Car)
            .WithMany()
            .HasForeignKey(a => a.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        // RefreshToken Configuration

        builder.Entity<RefreshToken>()
            .HasOne(r => r.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<RefreshToken>()
        .HasIndex(r => r.TokenHash)
        .IsUnique();

        // Notification Configuration

        builder.Entity<Notification>()
            .HasOne(n => n.User)
            .WithMany(u => u.Notifications)
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureSoftDelete(ModelBuilder builder)
    {
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(ApplicationDbContext)
                    .GetMethod(
                        nameof(ApplySoftDeleteFilter),
                        System.Reflection.BindingFlags.NonPublic |
                        System.Reflection.BindingFlags.Static)!
                    .MakeGenericMethod(entityType.ClrType);

                method.Invoke(null, new object[] { builder });
            }
        }
    }

    private static void ApplySoftDeleteFilter<T>(ModelBuilder builder)
        where T : BaseEntity
    {
        builder.Entity<T>()
            .HasQueryFilter(e => !e.IsDeleted);
    }
}