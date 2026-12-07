using CarService.Application.DTOs.ServiceRecord;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarService.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ServiceRecordController : ControllerBase
    {
        private readonly IServiceRecordService _serviceRecordService;

        public ServiceRecordController(
            IServiceRecordService serviceRecordService)
        {
            _serviceRecordService = serviceRecordService;
        }

        // Shop Manager: Complete a booking
        [Authorize(Roles = "ShopManager")]
        [HttpPost("complete/{bookingId:guid}")]
        public async Task<IActionResult> CompleteBooking(
            Guid bookingId,
            CompleteServiceDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var result = await _serviceRecordService.CompleteBookingAsync(
                userId, bookingId, model);

            if (!result)
                return BadRequest("Unable to complete this booking.");

            return Ok("Booking completed and service record created.");
        }

        // Customer: Get service history
        [Authorize(Roles = "Customer")]
        [HttpGet("my-history")]
        public async Task<IActionResult> GetMyServiceRecords()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var records =
                await _serviceRecordService.GetMyServiceRecordsAsync(userId);

            return Ok(records);
        }

        // Customer: Get one service record
        [Authorize(Roles = "Customer")]
        [HttpGet("{recordId:guid}")]
        public async Task<IActionResult> GetServiceRecordById(Guid recordId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var record =
                await _serviceRecordService.GetServiceRecordByIdAsync(
                    userId, recordId);

            if (record == null)
                return NotFound("Service record not found.");

            return Ok(record);
        }
    }
}
