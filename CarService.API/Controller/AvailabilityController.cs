using CarService.Application.DTOs.Availability;
using CarService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarService.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AvailabilityController : ControllerBase
    {
        private readonly IAvailabilityService _availabilityService;
        public AvailabilityController(IAvailabilityService availabilityService)
        {
            _availabilityService = availabilityService;
        }

        [Authorize(Roles = "ShopManager")]
        [HttpPost("create slot")]
        public async Task<IActionResult> CreateSlot(CreateAvailabilitySlotDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }
            var result = await _availabilityService.CreateSlotAsync(
               userId, model);

            if (result == null)
                return BadRequest(
                    "Unable to create slot. Check the time or existing slots.");

            return Ok(result);

        }
        [AllowAnonymous]
        [HttpGet("shop/{shopId:guid}")]
        public async Task<IActionResult> GetAvailableSlots(Guid shopId)
        {
            var slots = await _availabilityService.GetAvailabilitySlotDtosAsync(
                shopId);

            return Ok(slots);
        }

        [Authorize(Roles = "ShopManager")]
        [HttpPut("{slotId:guid}")]
        public async Task<IActionResult> UpdateSlot(
           Guid slotId,
           CreateAvailabilitySlotDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var result = await _availabilityService.UpdateSlotAsync(
                userId, slotId, model);

            if (!result)
                return BadRequest(
                    "Unable to update slot. Check ownership, time, and availability.");

            return Ok("Slot updated successfully.");
        }

        
        [Authorize(Roles = "ShopManager")]
        [HttpDelete("{slotId:guid}")]
        public async Task<IActionResult> DeleteSlot(Guid slotId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var result = await _availabilityService.DeleteSlotAsync(
                userId, slotId);

            if (!result)
                return BadRequest(
                    "Unable to delete slot. It may not exist or may already be booked.");

            return Ok("Slot deleted successfully.");
        }
    }
}
