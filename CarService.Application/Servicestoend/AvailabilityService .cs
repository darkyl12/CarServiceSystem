using CarService.Application.DTOs.Availability;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using CarService.Domain.Enums;
using CarService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Services
{
    public class AvailabilityService : IAvailabilityService
    {
        private readonly IUnitOfWork _unitOfWork;
        public AvailabilityService( IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AvailabilitySlotDto> CreateSlotAsync(string userId, CreateAvailabilitySlotDto Model)
        {
            var MangerUserID = Guid.Parse(userId);
            var Shops = await _unitOfWork.Shops.FindAsync(r=>r.ManagerId==MangerUserID&&r.IsActive);
            var Shop  =Shops.FirstOrDefault();
            if (Shop == null)
            {
                return null;
            }
            if (Model.StartTime <= DateTime.UtcNow ||
                Model.EndTime <= Model.StartTime)
                return null;

            var ExistingSlot = await _unitOfWork.AvailabilitySlots.FindAsync(r=>r.ShopId==Shop.Id
            && r.StartTime<Model.EndTime
            && r.EndTime>Model.StartTime);

            if (ExistingSlot.Any())
            {
                return null;
            }

            var slot = new AvailabilitySlot
            {
                ShopId = Shop.Id,
                StartTime = Model.StartTime,
                EndTime = Model.EndTime,
                Status = SlotStatus.Available
            };
            await _unitOfWork.AvailabilitySlots.AddAsyn(slot);
            await _unitOfWork.SaveChangesAsync();

            return new AvailabilitySlotDto
            {
                Id = slot.Id,
                ShopId = Shop.Id,
                StartTime= Model.StartTime,
                EndTime= Model.EndTime,
                Status=slot.Status
            };

        }

        public async Task<bool> DeleteSlotAsync(string userId, Guid slotId)
        {
            var managerId = Guid.Parse(userId);

            var shops = await _unitOfWork.Shops.FindAsync(
                s => s.ManagerId == managerId && s.IsActive);

            var shop = shops.FirstOrDefault();

            if (shop == null)
                return false;

            var slots = await _unitOfWork.AvailabilitySlots.FindAsync(
                s => s.Id == slotId &&
                     s.ShopId == shop.Id &&
                     s.Status == SlotStatus.Available);

            var slot = slots.FirstOrDefault();

            if (slot == null)
                return false;

            _unitOfWork.AvailabilitySlots.DeleteAsyn(slot);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<AvailabilitySlotDto>> GetAvailabilitySlotDtosAsync(Guid ShopId)
        {
            var slot = await _unitOfWork.AvailabilitySlots.FindAsync(s => s.ShopId == ShopId
            && s.Status==SlotStatus.Available
            && s.StartTime>DateTime.UtcNow);
            return slot.Select( s=>new AvailabilitySlotDto
            {
                Id = s.Id,
                ShopId = s.ShopId,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                Status = s.Status

            });
        }

        public async Task<bool> UpdateSlotAsync(string userId, Guid slotId, CreateAvailabilitySlotDto model)
        {
            var MangerID = Guid.Parse(userId);
            var shops =await _unitOfWork.Shops.FindAsync(s=>s.ManagerId == MangerID &&
            s.IsActive );
            var shop = shops.FirstOrDefault();
            if (shop == null)
            {
                return false;
            }

            if (model.StartTime <= DateTime.UtcNow ||
               model.EndTime <= model.StartTime)
                return false;

            var slots = await _unitOfWork.AvailabilitySlots.FindAsync(s=>s.Id ==slotId
            && s.ShopId==shop.Id &&
            s.Status == SlotStatus.Available );

            var slot = slots.FirstOrDefault();
            if (slot == null)
            {
                return false;
            }
            var overlappingSlots =
                await _unitOfWork.AvailabilitySlots.FindAsync(
                    s => s.ShopId == shop.Id &&
                         s.Id != slotId &&
                         s.StartTime < model.EndTime &&
                         s.EndTime > model.StartTime);

            if (overlappingSlots.Any())
                return false;

            slot.StartTime = model.StartTime;
            slot.EndTime = model.EndTime;

            _unitOfWork.AvailabilitySlots.Update(slot);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
