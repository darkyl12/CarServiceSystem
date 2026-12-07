using CarService.Application.DTOs.Service_Shop;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarService.Api.Controller
{
    [ApiController]
    [Route("api/[Controller]")]
    [Authorize]
    public class ShopController :ControllerBase
    {
        private readonly IServiceShop _serviceShop;
        public ShopController(IServiceShop serviceShop)
        {
            _serviceShop = serviceShop;
        }
        [AllowAnonymous]
        [HttpGet("All Shops")]
        public async Task<IActionResult> GetAllShops()
        {
            var shops = await _serviceShop.GetAllShopAsync();
            return Ok(shops);
        }
        [AllowAnonymous]
        [HttpGet("{id:guid}" ,Name="Get ServiceShop By ID")]
        public async Task<IActionResult> GetShopById(Guid id)
        {
            var shop = await _serviceShop.GetShopByIdAsync(id);

            if (shop == null)
                return NotFound("Shop not found.");

            return Ok(shop);
        }
        [AllowAnonymous]
        [HttpGet("search")]
        public async Task<IActionResult> SearchShops([FromQuery] string city,[FromQuery] string state)
        {
            var shops = await _serviceShop.SearchShopsAsync(city, state);

            return Ok(shops);
        }
        [AllowAnonymous]
        [HttpGet("nearby")]
        public async Task<IActionResult> GetNearbyShops([FromQuery] NearbyShopsDto model)
        {
            if (model.RadiusInKm <= 0)
                return BadRequest("Radius must be greater than zero.");

            if (model.latitude < -90 || model.longitude > 90)
                return BadRequest("Invalid latitude.");

            if (model.latitude < -180 || model.longitude > 180)
                return BadRequest("Invalid longitude.");

            var shops = await _serviceShop.GetNearbyShopsAsync(model);

            return Ok(shops);
        }
        [AllowAnonymous]
        [HttpGet("{shopId:guid}/services")]
        public async Task<IActionResult> GetShopServices(Guid shopId)
        {
            var services = await _serviceShop.GetShopServicesAsync(shopId);
            return Ok(services);
        }

        [Authorize(Roles = "ShopManager")]
        [HttpGet("my-shop")]
        public async Task<IActionResult> GetMyShop()
        {
            var managerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (managerId == null)
                return Unauthorized();

            var shop = await _serviceShop.GetMyShopAsync(managerId);

            if (shop == null)
                return NotFound("Shop not found.");

            return Ok(shop);
        }

        [Authorize(Roles = "ShopManager")]
        [HttpPut("my-shop-Update")]
        public async Task<IActionResult> UpdateMyShop(UpdateShopDto model)
        {
            var managerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (managerId == null)
                return Unauthorized();

            var result = await _serviceShop.UpdateMyShopAsync(managerId, model);

            if (!result)
                return NotFound("Shop not found.");

            return Ok("Shop updated successfully.");
        }

        [Authorize(Roles = "ShopManager")]
        [HttpPost("my-shop/services")]
        public async Task<IActionResult> AddServiceToMyShop(
    AddShopServiceDto model)
        {
            var managerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (managerId == null)
                return Unauthorized();

            var result = await _serviceShop.AddServiceToMyShopAsync(
                managerId, model);

            if (!result)
                return BadRequest("Could not add service. Check the service ID or whether it already exists.");

            return Ok("Service added to your shop successfully.");
        }

        [Authorize(Roles = "ShopManager")]
        [HttpPut("my-shop/services/{shopServiceId:guid}")]
        public async Task<IActionResult> UpdateShopService(
    Guid shopServiceId,
    UpdateShopServiceDto model)
        {
            var managerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (managerId == null)
                return Unauthorized();

            var result = await _serviceShop.UpdateShopServiceAsync(
                managerId, shopServiceId, model);

            if (!result)
                return NotFound("Service not found in your shop.");

            return Ok("Service updated successfully.");
        }


        [Authorize(Roles = "ShopManager")]
        [HttpPut("my-shop/services/{shopServiceId:guid}/availability")]
        public async Task<IActionResult> UpdateServiceAvailability(
        Guid shopServiceId,
        [FromQuery] bool isAvailable)
        {
            var managerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (managerId == null)
                return Unauthorized();

            var result = await _serviceShop.UpdateShopServiceAvailabilityAsync(
                managerId,
                shopServiceId,
                isAvailable
            );

            if (!result)
                return NotFound("Service not found in your shop.");

            return Ok("Service availability updated successfully.");
        }

        [Authorize(Roles = "ShopManager")]
        [HttpGet("my-shop/services")]
        public async Task<IActionResult> GetMyShopServices()
        {
            var managerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (managerId == null)
                return Unauthorized();

            var services = await _serviceShop.GetMyShopServicesAsync(managerId);

            return Ok(services);
        }
    }
}
