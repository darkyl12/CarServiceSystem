using CarService.Application.DTOs.Booking;
using CarService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Interfaces
{
    public interface IBookingService
    {
        Task<BookingDto?> CreateBookingAsync(string userId, CreateBookingDto model);
        Task<IEnumerable<BookingDto>> GetMYBookingAsync(string userId);
        Task<BookingDto?>GetBookingByIdAsync(string userId,Guid BookingId);
        Task<bool>CancelBookingAsync(string userId,Guid BookingId);
        Task<IEnumerable<ManagerBookingDto>> GetShopBookingsAsync(string userId);
        Task<bool> ConfirmBookingAsync(string userId,Guid bookingId);
        Task<bool> RejectBookingAsync(string userId,Guid bookingId);
       


    }
}
