using CarService.Application.DTOs.Profile;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Services
{
    public class ProfileService : IProfileService
    {
        private readonly UserManager<User> _userManager;

        public ProfileService(UserManager<User> userManager)
        {
            this._userManager = userManager;
        }

        public async Task<ProfileDto?> GetMyProfileAsync(string userId)
        {
           var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return null;
            }

            return new ProfileDto
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                DateOfBirth = user.DateOfBirth,
                Address = user.Address,
                State = user.State,
                City = user.City,
                Email=user.Email,
                PhoneNumber=user.PhoneNumber
            };
        }

        public async Task<bool> UpdateProfileAsync(string userId, UpdateProfileDto model)
        {
            var user =await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.DateOfBirth = model.DateOfBirth;
            user.Gender = model.Gender;
            user.Address = model.Address;
            user.State = model.State;
            user.City = model.City;

            var result = await _userManager.UpdateAsync(user);

            return result.Succeeded;

        }
    }
}
