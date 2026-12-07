using CarService.Application.DTOs.ServiceRecord;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using CarService.Domain.Enums;
using CarService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Services
{
    public class ServiceRecordService : IServiceRecordService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationService _notificationService;
        public ServiceRecordService(IUnitOfWork unitOfWork, INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
        }

        public async Task<bool> CompleteBookingAsync(string userId,Guid bookingId,CompleteServiceDto model)
        {
            if (!Guid.TryParse(userId, out Guid managerId))
                return false;

            if (model.LaborCost < 0 || model.PartsCost < 0)
                return false;

            var bookings = await _unitOfWork.Bookings.FindAsync(
                b => b.Id == bookingId &&
                     b.ShopService.Shop.ManagerId == managerId &&
                     b.Status == BookingStatus.Confirmed
            );

            var booking = bookings.FirstOrDefault();

            if (booking == null)
                return false;

            var recordExists = await _unitOfWork.ServiceRecords.ExistsAsync(
                r => r.BookingId == bookingId
            );

            if (recordExists)
                return false;

            var serviceRecord = new ServiceRecord
            {
                BookingId = bookingId,
                WorkDescription = model.WorkDescription,
                LaborCost = model.LaborCost,
                PartsCost = model.PartsCost,
                TotalCost = model.LaborCost + model.PartsCost,
                CompletedAt = DateTime.UtcNow
            };

            booking.Status = BookingStatus.Completed;

            await _unitOfWork.ServiceRecords.AddAsyn(serviceRecord);

            _unitOfWork.Bookings.Update(booking);

            await _notificationService.CreateNotificationAsync(
                booking.UserId,
                "Service Completed",
                "Your car service has been completed. You can now view your service history.",
                NotificationType.ServiceCompleted
            );

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<ServiceRecordDto>> GetMyServiceRecordsAsync(string userId)
        {
            var UserIdGuid = Guid.Parse(userId);
            if (UserIdGuid == Guid.Empty)
            {
                return null;
            }
            var records= await _unitOfWork.ServiceRecords.FindAsync(r=>r.Booking.UserId==UserIdGuid);

            return records.Select(r => new ServiceRecordDto
            {
                Id = r.Id,
                BookingId=r.BookingId,
                WorkDescription=r.WorkDescription,
                LaborCost=r.LaborCost,
                PartsCost=r.PartsCost,
                TotalCost=r.TotalCost,
                CompletedAt=r.CompletedAt
            });
        }

        public async Task<ServiceRecordDto?> GetServiceRecordByIdAsync(string userId, Guid recordId)
        {
            var UserIdGuid = Guid.Parse(userId);
            if (UserIdGuid == Guid.Empty)
            {
                return null;
            }
            var records = await _unitOfWork.ServiceRecords.FindAsync(
              r => r.Id == recordId &&
                   r.Booking.UserId == UserIdGuid
          );

            var record = records.FirstOrDefault();

            if (record == null)
                return null;

            return new ServiceRecordDto
            {
                Id = record.Id,
                BookingId = record.BookingId,
                WorkDescription = record.WorkDescription,
                LaborCost = record.LaborCost,
                PartsCost = record.PartsCost,
                TotalCost = record.TotalCost,
                CompletedAt = record.CompletedAt
            };
        }
    }
}
