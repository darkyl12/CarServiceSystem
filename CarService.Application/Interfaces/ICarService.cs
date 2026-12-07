using CarService.Application.DTOs.Car;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Interfaces
{
    public interface ICarService
    {
        Task<CarDtoRespones> AddCarAsync(string userId, CreateCarDtos model);
        Task<CarDtoRespones?> GetCarByIdAsync(string userId, Guid carId);

        Task<IEnumerable<CarDtoRespones?>> GetMyCarsAsync(string userId);
        Task<bool> UpdateCarAsync(string userId, Guid carId, UpdateCarDto model);
        Task<bool> DeleteCarAsync(string userId, Guid carId);
    }
}
