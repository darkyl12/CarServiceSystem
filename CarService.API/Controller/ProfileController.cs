using CarService.Application.DTOs.Profile;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarService.Api.Controller
{
    [ApiController]
    [Route("api/[Controller]")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;
        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }
        [AllowAnonymous]
        [HttpGet("MY-Profile")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }

            var profile = await _profileService.GetMyProfileAsync(userID);

            if (profile == null)
            {
                return NotFound("User not Found");
            }

            return Ok(profile);
        }
        [AllowAnonymous]
        [HttpPut("UpDate-Profile")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            var result = await _profileService.UpdateProfileAsync(userId, model);

            if (!result)                                                                                                                          
                return NotFound("User not found or update failed.");

            return Ok("Profile updated successfully.");

        }
    }
}
