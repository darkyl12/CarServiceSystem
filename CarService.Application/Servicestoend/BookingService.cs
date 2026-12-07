using CarService.Application.DTOs.Booking;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using CarService.Domain.Enums;
using CarService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly  IUnitOfWork _unitOfWork;
        private readonly INotificationService _notificationService;

        public BookingService(IUnitOfWork unitOfWork, INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
        }

        public async Task<bool> CancelBookingAsync(string userId, Guid bookingId)
        {
            if (!Guid.TryParse(userId, out Guid userGuid))
                return false;

            var bookings = await _unitOfWork.Bookings.FindWithIncludeAsync(
                b => b.Id == bookingId && b.UserId == userGuid,
                b => b.AvailabilitySlot
            );

            var booking = bookings.FirstOrDefault();

            if (booking == null)
                return false;

            if (booking.Status != BookingStatus.Pending &&
                booking.Status != BookingStatus.Confirmed)
                return false;

            // Get the ShopService
            var shopServices = await _unitOfWork.ShopServices.FindAsync(
                ss => ss.Id == booking.ShopServiceId
            );

            var shopService = shopServices.FirstOrDefault();

            if (shopService == null)
                return false;

            // Get the Shop
            var shops = await _unitOfWork.Shops.FindAsync(
                s => s.Id == shopService.ShopId
            );

            var shop = shops.FirstOrDefault();

            if (shop == null || shop.ManagerId == null)
                return false;

            // Cancel booking
            booking.Status = BookingStatus.Cancelled;

            // Release availability slot
            booking.AvailabilitySlot.Status = SlotStatus.Available;

            _unitOfWork.Bookings.Update(booking);
            _unitOfWork.AvailabilitySlots.Update(booking.AvailabilitySlot);

            // Notify shop manager
            await _notificationService.CreateNotificationAsync(
                shop.ManagerId.Value,
                "Booking Cancelled",
                "A customer has cancelled a booking at your shop.",
                NotificationType.BookingCancelled
            );

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ConfirmBookingAsync(string userId, Guid bookingId)
        {

            var MangerGuid = Guid.Parse(userId);
            if (MangerGuid == Guid.Empty)
            {
                return false;
            }
            var booking = await _unitOfWork.Bookings.FindAsync(b=>b.Id == bookingId&&b.ShopService.Shop.ManagerId==MangerGuid&&b.Status==BookingStatus.Pending);
            var book = booking.FirstOrDefault();

            if (book == null)
            {
                return false;
            }

            book.Status = BookingStatus.Confirmed;
            _unitOfWork.Bookings.Update(book);

            await _notificationService.CreateNotificationAsync(
              book.UserId,
              "Booking Confirmed",
              "Your booking has been confirmed by the service shop.",
              NotificationType.BookingConfirmed
                );
            await _unitOfWork.SaveChangesAsync();
            return true; 


        }


        public async Task<BookingDto?> CreateBookingAsync(
            string userId,
            CreateBookingDto model)
        {
            if (!Guid.TryParse(userId, out Guid userGuid))
                return null;

            // Check that the car belongs to the customer
            var car = await _unitOfWork.Cars.Getbyid(model.CarId);

            if (car == null || car.UserId != userGuid)
                return null;

            // Get the shop service offering
            var shopServices = await _unitOfWork.ShopServices.FindAsync(
                ss => ss.Id == model.ShopServiceId &&
                      ss.IsAvailable &&
                      ss.Service.IsActive
            );

            var shopService = shopServices.FirstOrDefault();

            if (shopService == null)
                return null;

            // Get the shop
            var shop = await _unitOfWork.Shops.Getbyid(shopService.ShopId);

            if (shop == null || !shop.IsActive)
                return null;

            // Get the availability slot
            var availableSlot = await _unitOfWork.AvailabilitySlots
                .Getbyid(model.AvailabilitySlotId);

            if (availableSlot == null ||
                availableSlot.Status != SlotStatus.Available ||
                availableSlot.StartTime <= DateTime.UtcNow)
                return null;

            // Make sure the slot belongs to the same shop
            if (availableSlot.ShopId != shopService.ShopId)
                return null;

            // Create booking
            var booking = new Booking
            {
                UserId = userGuid,
                CarId = model.CarId,
                ShopServiceId = model.ShopServiceId,
                AvailabilitySlotId = model.AvailabilitySlotId,
                BookingCode = Guid.NewGuid().ToString("n")[..10]
                    .ToUpperInvariant(),
                Status = BookingStatus.Pending,
                Notes = model.Notes
            };

            // Book the slot
            availableSlot.Status = SlotStatus.booked;

            _unitOfWork.AvailabilitySlots.Update(availableSlot);

            await _unitOfWork.Bookings.AddAsyn(booking);

            try
            {
                await _unitOfWork.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Another request changed the slot first.
                return null;
            }

            // Send the notification only after the booking was saved successfully.
            if (shop.ManagerId.HasValue)
            {
                await _notificationService.CreateNotificationAsync(
                    shop.ManagerId.Value,
                    "New Booking",
                    "A customer has created a new booking at your shop.",
                    NotificationType.NewBooking
                );
            }

            return new BookingDto
            {
                Id = booking.Id,
                BookingCode = booking.BookingCode,
                Status = booking.Status,
                CarId = booking.CarId,
                ShopServiceId = booking.ShopServiceId,
                AvailabilitySlotId = booking.AvailabilitySlotId,
                StartTime = availableSlot.StartTime,
                EndTime = availableSlot.EndTime,
                Notes = booking.Notes,
                CreatedAt = booking.CreatedAt
            };
        }

       

        public async Task<BookingDto?> GetBookingByIdAsync(string userId, Guid BookingId)
        {
            var UserGuid = Guid.Parse(userId);
            if (UserGuid == Guid.Empty)
            {
                return null;
            }

            var booking = await _unitOfWork.Bookings.FindWithIncludeAsync(b => b.Id == BookingId && b.UserId == UserGuid, b => b.AvailabilitySlot);
            var book = booking.FirstOrDefault();
            if (book == null)
            {
                return null;
            }
            return new BookingDto
            {
                Id = book.Id,
                BookingCode = book.BookingCode,
                Status = book.Status,
                CarId = book.CarId,
                ShopServiceId = book.ShopServiceId,
                AvailabilitySlotId = book.AvailabilitySlotId,
                StartTime = book.AvailabilitySlot.StartTime,
                EndTime = book.AvailabilitySlot.EndTime,
                Notes = book.Notes,
                CreatedAt = book.CreatedAt
            };
        }

        public async Task<IEnumerable<BookingDto>> GetMYBookingAsync(string userId)
        {

            var UserGuid = Guid.Parse(userId);
            if (UserGuid == Guid.Empty)
            {
                return null;
            }
            var booking = await _unitOfWork.Bookings.FindWithIncludeAsync(b => b.UserId == UserGuid, b => b.AvailabilitySlot);
            return booking.Select(b => new BookingDto
            {
                Id=b.Id,
                BookingCode=b.BookingCode,
                Status=b.Status,
                CarId=b.CarId,
                ShopServiceId=b.ShopServiceId,
                AvailabilitySlotId=b.AvailabilitySlotId,
                StartTime=b.AvailabilitySlot.StartTime,
                EndTime=b.AvailabilitySlot.EndTime,
                Notes = b.Notes,
                CreatedAt=b.CreatedAt
            });
        }

        public  async Task<IEnumerable<ManagerBookingDto>> GetShopBookingsAsync(string userId)
        {
            var MangerGuid = Guid.Parse(userId);
            if (MangerGuid == Guid.Empty)
            {
                return null;
            }

            var booking = await _unitOfWork.Bookings.FindWithIncludeAsync(b=>b.ShopService.Shop.ManagerId==MangerGuid, b => b.AvailabilitySlot);

            return booking.Select(b => new ManagerBookingDto
            {
                Id = b.Id,
                BookingCode = b.BookingCode,
                Status = b.Status,
                UserId = b.UserId,
                CarId = b.CarId,
                ShopServiceId = b.ShopServiceId,
                AvailabilitySlotId = b.AvailabilitySlotId,
                StartTime = b.AvailabilitySlot.StartTime,
                EndTime = b.AvailabilitySlot.EndTime,
                Notes = b.Notes,
                CreatedAt = b.CreatedAt
            });
        }

        public async Task<bool> RejectBookingAsync(string userId, Guid bookingId)
        {
            var MangerGuid = Guid.Parse(userId);
            if (MangerGuid == Guid.Empty)
            {
                return false;
            }


            var bookings = await _unitOfWork.Bookings.FindWithIncludeAsync(
                b => b.Id == bookingId &&
                     b.ShopService.Shop.ManagerId == MangerGuid &&
                     b.Status == BookingStatus.Pending,
                b => b.AvailabilitySlot
            );

            var book =bookings.FirstOrDefault();
            if (book == null)
            {
                return false;
            }
            book.Status= BookingStatus.Cancelled;
            book.AvailabilitySlot.Status = SlotStatus.Available;
            _unitOfWork.Bookings.Update(book);
            _unitOfWork.AvailabilitySlots.Update(book.AvailabilitySlot);
            await _notificationService.CreateNotificationAsync(
            book.UserId,
            "Booking Cancelled",
            "Your booking has been rejected by the service shop.",
            NotificationType.BookingCancelled
);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
