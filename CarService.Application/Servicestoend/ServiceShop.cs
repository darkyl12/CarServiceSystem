using CarService.Application.DTOs.Service_Shop;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using CarService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Services
{
    public class ServiceShop : IServiceShop
    {
        private readonly IUnitOfWork _unitOfWork;
       

        public ServiceShop(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ServiceShopDto>> GetAllShopAsync()
        {
            var Shop = await _unitOfWork.Shops.FindAsync(s => s.IsActive);

            return Shop.Select(s => new ServiceShopDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                Address = s.Address,
                State = s.State,
                City = s.City,
                Latitude = s.Latitude,
                Longitude = s.Longitude,
                PhoneNumber = s.PhoneNumber,
                Rating = s.Rating
            });
        }

        public async Task<IEnumerable<ServiceShopDto>> GetNearbyShopsAsync(NearbyShopsDto model)
        {
            var shops = await _unitOfWork.Shops.FindAsync(s => s.IsActive);
            var nearbyShops = shops.Select(s => new { Shop = s, Distance = CalculateDistance(model.latitude, model.longitude, s.Latitude, s.Latitude) }).
                Where(s => s.Distance <= model.RadiusInKm).OrderBy(s => s.Distance).Select(s => new ServiceShopDto
                {
                    Id = s.Shop.Id,
                    Name = s.Shop.Name,
                    Description = s.Shop.Description,
                    Address = s.Shop.Address,
                    State = s.Shop.State,
                    City = s.Shop.City,
                    Latitude = s.Shop.Latitude,
                    Longitude = s.Shop.Longitude,
                    PhoneNumber = s.Shop.PhoneNumber,
                    Rating = s.Shop.Rating
                });

            return nearbyShops;
        }

        public async Task<ServiceShopDto?> GetShopByIdAsync(Guid shopId)
        {
            var shops = await _unitOfWork.Shops.FindAsync(s => s.Id == shopId && s.IsActive);
            var shop = shops.FirstOrDefault();
            if (shop == null)
                return null;

            return new ServiceShopDto
            {
                Id = shop.Id,
                Name = shop.Name,
                Description = shop.Description,
                Address = shop.Address,
                State = shop.State,
                City = shop.City,
                Latitude = shop.Latitude,
                Longitude = shop.Longitude,
                PhoneNumber = shop.PhoneNumber,
                Rating = shop.Rating

            };
        }

        public async Task<IEnumerable<ServiceShopDto>> SearchShopsAsync(string city, string state)
        {
            var shops = await _unitOfWork.Shops.FindAsync(s => s.IsActive && s.State == state && s.City == city);
            return shops.Select(s => new ServiceShopDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                Address = s.Address,
                State = s.State,
                City = s.City,
                Latitude = s.Latitude,
                Longitude = s.Longitude,
                PhoneNumber = s.PhoneNumber,
                Rating = s.Rating

            });
        }

        private static double CalculateDistance(
        double lat1,
        double lon1,
        double lat2,
        double lon2)
        {
            const double earthRadius = 6371;

            double dLat = (lat2 - lat1) * Math.PI / 180;
            double dLon = (lon2 - lon1) * Math.PI / 180;

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) *
                Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return earthRadius * c;


        }

        public async Task<IEnumerable<ShopServiceDto>> GetShopServicesAsync(Guid shopId)
        {
            var shopServices = await _unitOfWork.ShopServices.FindWithIncludeAsync(
          ss => ss.ShopId == shopId &&
                ss.IsAvailable &&
                ss.Service.IsActive,
          ss => ss.Service
            );
            return shopServices.Select(ss=> new ShopServiceDto {
                Id = ss.Id,
                ServiceId = ss.ServiceId,
                ServiceName = ss.Service.Name,
                Description = ss.Service.Description,
                Price = ss.Price,
                DurationMinutes = ss.DurationMinutes
            });
        }

        public async Task<ServiceShopDto?> GetMyShopAsync(string managerId)
        {
            var MangerGuid=Guid.Parse(managerId);
            if (MangerGuid == null)
            {
                return null;
            }
            var shops=await _unitOfWork.Shops.FindAsync(s=>s.ManagerId== MangerGuid&&s.IsActive);
            var shop = shops.FirstOrDefault();
            if (shop == null)
                return null;

            return new ServiceShopDto
            {
                Id = shop.Id,
                Name = shop.Name,
                Description = shop.Description,
                Address = shop.Address,
                State = shop.State,
                City = shop.City,
                Latitude = shop.Latitude,
                Longitude = shop.Longitude,
                PhoneNumber = shop.PhoneNumber,
                Rating = shop.Rating
            };

        }

        public  async Task<bool> UpdateMyShopAsync(string managerId, UpdateShopDto model)
        {
            if (!Guid.TryParse(managerId, out Guid managerGuid))
                return false;

            var shops = await _unitOfWork.Shops.FindAsync(
                s => s.ManagerId == managerGuid && s.IsActive
            );

            var shop = shops.FirstOrDefault();

            if (shop == null)
                return false;

            shop.Name = model.Name;
            shop.Description = model.Description;
            shop.Address = model.Address;
            shop.State = model.State;
            shop.City = model.City;
            shop.Latitude = model.Latitude;
            shop.Longitude = model.Longitude;
            shop.PhoneNumber = model.PhoneNumber;
            shop.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Shops.Update(shop);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> AddServiceToMyShopAsync(string managerId, AddShopServiceDto model)
        {
            if (!Guid.TryParse(managerId, out Guid managerGuid))
                return false;

            var Shops =await _unitOfWork.Shops.FindAsync(s=>s.ManagerId == managerGuid && s.IsActive);
            var shop = Shops.FirstOrDefault();
            if(shop == null) return false;
            var alreadyExists = await _unitOfWork.ShopServices.ExistsAsync(ss=>ss.ShopId==shop.Id&&ss.ServiceId==model.ServiceId);
            if(alreadyExists == false) return false;
            var shopService = new ShopService
            {
                ShopId = shop.Id,
                ServiceId = model.ServiceId,
                Price = model.Price,
                DurationMinutes = model.DurationMinutes,
                IsAvailable=true
            };
            await _unitOfWork.ShopServices.AddAsyn(shopService);
            await _unitOfWork.SaveChangesAsync();
            return true;

        }

        public async Task<bool> UpdateShopServiceAsync(string managerId, Guid shopServiceId, UpdateShopServiceDto model)
        {
    
            if (!Guid.TryParse(managerId, out Guid managerGuid))
                return false;

            var shopServices = await _unitOfWork.ShopServices.FindAsync(
                ss => ss.Id == shopServiceId &&
                      ss.Shop.ManagerId == managerGuid
            );

            var shopService = shopServices.FirstOrDefault();

            if (shopService == null)
                return false;

            if (model.Price <= 0 || model.DurationMinutes <= 0)
                return false;

            shopService.Price = model.Price;
            shopService.DurationMinutes = model.DurationMinutes;

            _unitOfWork.ShopServices.Update(shopService);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateShopServiceAvailabilityAsync(string managerId, Guid shopServiceId, bool isAvailable)
        {
            if (!Guid.TryParse(managerId, out Guid managerGuid))
                return false;

            var shopServices = await _unitOfWork.ShopServices.FindAsync(
                ss => ss.Id == shopServiceId &&
                      ss.Shop.ManagerId == managerGuid
            );

            var shopService = shopServices.FirstOrDefault();

            if (shopService == null)
                return false;

            shopService.IsAvailable = isAvailable;

            _unitOfWork.ShopServices.Update(shopService);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<ShopServiceDto>> GetMyShopServicesAsync( string managerId)
        {
            if (!Guid.TryParse(managerId, out Guid managerGuid))
                return Enumerable.Empty<ShopServiceDto>();

            var shops = await _unitOfWork.Shops.FindAsync(
                s => s.ManagerId == managerGuid && s.IsActive
            );

            var shop = shops.FirstOrDefault();

            if (shop == null)
                return Enumerable.Empty<ShopServiceDto>();

            var shopServices = await _unitOfWork.ShopServices.FindWithIncludeAsync(
                ss => ss.ShopId == shop.Id,
                ss => ss.Service
            );

            return shopServices.Select(ss => new ShopServiceDto
            {
                Id = ss.Id,
                ServiceId = ss.ServiceId,
                ServiceName = ss.Service.Name,
                Description = ss.Service.Description,
                Price = ss.Price,
                DurationMinutes = ss.DurationMinutes
            });
        }
    }
    
}
