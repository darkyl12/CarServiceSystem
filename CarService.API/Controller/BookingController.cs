using CarService.Application.DTOs.Booking;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using CarService.Infrastructure.Servicetodo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarService.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Customer")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }
        [AllowAnonymous]
        [HttpPost("create booking")]
        public async Task<IActionResult> CreateBooking(CreateBookingDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            try
            {
                var booking = await _bookingService.CreateBookingAsync(userId, model);

                if (booking == null)
                    return BadRequest(
                        "Unable to create booking. Check your car, service, and availability slot.");

                return Ok(booking);
            }
            catch (BookingConflictException ex)
            {
                return Conflict(ex.Message);
            }
        }
        [AllowAnonymous]
        [HttpGet("get my booking")]
        public async Task<IActionResult> GetMyBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var bookings = await _bookingService.GetMYBookingAsync(userId);

            return Ok(bookings);
        }
        [AllowAnonymous]
        [HttpGet("{bookingId:guid}")]
        public async Task<IActionResult> GetBookingById(Guid bookingId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var booking = await _bookingService.GetBookingByIdAsync(
                userId, bookingId);

            if (booking == null)
                return NotFound("Booking not found.");

            return Ok(booking);
        }
        [AllowAnonymous]
        [HttpPut("{bookingId:guid}/cancel")]
        public async Task<IActionResult> CancelBooking(Guid bookingId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var result = await _bookingService.CancelBookingAsync(
                userId, bookingId);

            if (!result)
                return BadRequest(
                    "Unable to cancel booking.");

            return Ok("Booking cancelled successfully.");
        }


        // Shop Manager: Get bookings for their shop
        [Authorize(Roles = "ShopManager")]
        [HttpGet("shop")]
        public async Task<IActionResult> GetShopBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var bookings = await _bookingService.GetShopBookingsAsync(userId);

            return Ok(bookings);
        }

        // Shop Manager: Confirm a booking
        [Authorize(Roles = "ShopManager")]
        [HttpPut("{bookingId:guid}/confirm")]
        public async Task<IActionResult> ConfirmBooking(Guid bookingId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var result = await _bookingService.ConfirmBookingAsync(
                userId, bookingId);

            if (!result)
                return BadRequest("Unable to confirm this booking.");

            return Ok("Booking confirmed successfully.");
        }

        // Shop Manager: Reject a booking
        [Authorize(Roles = "ShopManager")]
        [HttpPut("{bookingId:guid}/reject")]
        public async Task<IActionResult> RejectBooking(Guid bookingId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var result = await _bookingService.RejectBookingAsync(
                userId, bookingId);

            if (!result)
                return BadRequest("Unable to reject this booking.");

            return Ok("Booking rejected successfully.");
        }





    }
}
    
