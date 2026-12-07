using CarService.Application.DTOs.Service_Shop;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Interfaces
{
    public interface IServiceShop
    {
        Task<IEnumerable<ServiceShopDto>> GetAllShopAsync();
        Task<ServiceShopDto?> GetShopByIdAsync(Guid shopId);
        Task<IEnumerable<ServiceShopDto>> SearchShopsAsync(string city, string state);
        Task<IEnumerable<ServiceShopDto>> GetNearbyShopsAsync(NearbyShopsDto model);
        Task<IEnumerable<ShopServiceDto>> GetShopServicesAsync(Guid shopId);
        Task<ServiceShopDto?> GetMyShopAsync(string managerId);
        Task<bool> UpdateMyShopAsync(string managerId,UpdateShopDto model);
        Task<bool> AddServiceToMyShopAsync(string managerId,AddShopServiceDto model);
        Task<bool> UpdateShopServiceAsync(string managerId,Guid shopServiceId,UpdateShopServiceDto model);
        Task<bool> UpdateShopServiceAvailabilityAsync(string managerId,Guid shopServiceId,bool isAvailable);
        Task<IEnumerable<ShopServiceDto>> GetMyShopServicesAsync(string managerId);
    }
}
