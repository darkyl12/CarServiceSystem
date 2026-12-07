using CarService.Application.DTOs.ServiceRecord;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Interfaces
{
    public interface IServiceRecordService
    {
        Task<bool> CompleteBookingAsync(
              string userId,
              Guid bookingId,
              CompleteServiceDto model);

        Task<IEnumerable<ServiceRecordDto>> GetMyServiceRecordsAsync(
            string userId);

        Task<ServiceRecordDto?> GetServiceRecordByIdAsync(
            string userId,
            Guid recordId);
    }
}
