using CarService.Application.DTOs.Car;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarService.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CarController : ControllerBase
    {
        private readonly ICarService _carService;

        public CarController(ICarService carService)
        {
            _carService = carService;
        }
        [AllowAnonymous]
        [HttpPost("Add Car")]
        public async Task<IActionResult> AddCar(CreateCarDtos model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }
            var car = await _carService.AddCarAsync(userId, model);

            return CreatedAtRoute(nameof(GetCarById), new { id = car.Id }, car);
        }
        [AllowAnonymous]
        [HttpGet("{id:guid}", Name = "GetCarById")]
        public async Task<IActionResult> GetCarById(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var car = await _carService.GetCarByIdAsync(userId, id);

            if (car == null)
                return NotFound("Car not found.");

            return Ok(car);
        }
        [AllowAnonymous]
        [HttpGet("Get All Cars")]
        public async Task<IActionResult> GetMycars()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }

            var cars = await _carService.GetMyCarsAsync(userId);
            return Ok(cars);
        }
        [AllowAnonymous]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCar(Guid id, UpdateCarDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }
            var Result = await _carService.UpdateCarAsync(userId, id, model);
            if (!Result)
            {
                return NotFound("Car Not Found");
            }
            return Ok("Car Updated Successfully .");
        }
        [AllowAnonymous]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCar(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized();
            }
            var Result = await _carService.DeleteCarAsync(userId, id);
            if (!Result)
            {
                return NotFound("Car Not Found");
            }
            return Ok("Car Deleted Successfully .");
        }
    }
}
