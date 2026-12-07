using CarService.Application.DTOs.Profile;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Interfaces
{
    public interface IProfileService
    {
        Task<ProfileDto?> GetMyProfileAsync(string userId);
        Task<bool> UpdateProfileAsync(string userId, UpdateProfileDto model);
    }
}
