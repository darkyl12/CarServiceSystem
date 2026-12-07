using CarService.Application.DTOs.Availability;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Interfaces
{
    public interface IAvailabilityService
    {
        Task<AvailabilitySlotDto> CreateSlotAsync(string userId,CreateAvailabilitySlotDto Model);
        Task<IEnumerable<AvailabilitySlotDto>> GetAvailabilitySlotDtosAsync(Guid ShopId);
        Task<bool> UpdateSlotAsync(string userId,Guid slotId,CreateAvailabilitySlotDto model);
        Task<bool> DeleteSlotAsync(string userId,Guid slotId);

    }
}
