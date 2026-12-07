using CarService.Application.DTOs.Car;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using CarService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Services
{
    public class CarServiceFuntions : ICarService
    {
        private readonly IUnitOfWork _unitOfWork;
        public CarServiceFuntions(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CarDtoRespones> AddCarAsync(string userId, CreateCarDtos model)
        {

            var car = new Car
            {
                Brand = model.Brand,
                Model = model.Model,
                Year = model.Year,
                LicenseNumber = model.LicenseNumber,
                UserId = Guid.Parse(userId),

            };

            await _unitOfWork.Cars.AddAsyn(car);
            await _unitOfWork.SaveChangesAsync();

            return new CarDtoRespones
            {
                Id = car.Id,
                Brand = car.Brand,
                Year = car.Year,
                LicenseNumber = car.LicenseNumber,
                Model = model.Model,
            };
        }

        public async Task<bool> DeleteCarAsync(string userId, Guid carId)
        {
            var userGuid = Guid.Parse(userId);
            var Cars = await _unitOfWork.Cars.FindAsync(
            c => c.Id == carId && c.UserId == userGuid);
            var car = Cars.FirstOrDefault();
            if (car == null)
            {
                return false;
            }
            _unitOfWork.Cars.DeleteAsyn(car);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<CarDtoRespones?> GetCarByIdAsync(string userId, Guid carId)
        {
            var userGuid = Guid.Parse(userId);
            var cars = await _unitOfWork.Cars.FindAsync(
                c => c.UserId == userGuid && c.Id == carId);

            var car = cars.FirstOrDefault();

            if (car == null)
            {
                return null;
            }

            return new CarDtoRespones
            {
                Id = car.Id,
                Brand = car.Brand,
                Model = car.Model,
                Year = car.Year,
                LicenseNumber = car.LicenseNumber,
            };
        }

        public async Task<IEnumerable<CarDtoRespones?>> GetMyCarsAsync(string userId)
        {
            var userGuid = Guid.Parse(userId);
            var Cars = await _unitOfWork.Cars.FindAsync(c => c.UserId == userGuid);

            return Cars.Select(c => new CarDtoRespones
            {
                Id = c.Id,
                Brand = c.Brand,
                Model = c.Model,
                Year = c.Year,
                LicenseNumber = c.LicenseNumber
            });
        }

        public async Task<bool> UpdateCarAsync(string userId, Guid carId, UpdateCarDto model)
        {
            var userGuid = Guid.Parse(userId);
            var Cars = await _unitOfWork.Cars.FindAsync(c => c.Id == carId && c.UserId == userGuid);
            var Car = Cars.FirstOrDefault();

            if (Car == null)
            {
                return false;
            }
            Car.Brand = model.Brand;
            Car.Model = model.Model;
            Car.Year = model.Year;
            Car.LicenseNumber = model.LicenceNumber;

            _unitOfWork.Cars.Update(Car);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
