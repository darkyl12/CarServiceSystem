using CarService.Application.DTOs.Auth;
using CarService.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarService.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles ="Admin")]
    public class AdminController : ControllerBase
    {
        private readonly UserManager<User> _userManager;    
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;

        public AdminController(UserManager<User> userManager, RoleManager<IdentityRole<Guid>> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users =await _userManager.Users.Select(u => new
            {
                u.Id,
                u.FirstName,
                u.LastName,
                u.Email,
                u.PhoneNumber,
                u.EmailConfirmed


            }) .ToListAsync();

            return Ok(users);
        }
        [HttpGet("roles")]
        public async Task<IActionResult> GetRole()
        {
            var roles = await _roleManager.Roles.Select(r => new
            {
                r.Id,
                r.Name
            }).ToListAsync();

            return Ok(roles);
        }

        [HttpPost("assign-role")]
        public async Task<IActionResult>AssingRoleToUser(AssignRoleDto assignRoleDto)
        {
            var user =  await _userManager.FindByIdAsync(assignRoleDto.userID.ToString());
            if (user == null)
                return NotFound("User Not Found");

            if (string.IsNullOrWhiteSpace(assignRoleDto.roleName))
                return BadRequest("Role name is required");
            var roleExists = await _roleManager.RoleExistsAsync(
                       assignRoleDto.roleName);

            if (!roleExists)
                return NotFound("Role does not exist.");

            var alreadyInRole = await _userManager.IsInRoleAsync(
                user, assignRoleDto.roleName);

            if (alreadyInRole)
                return BadRequest("User already has this role.");

            var result = await _userManager.AddToRoleAsync(
                user, assignRoleDto.roleName);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Role assigned successfully.");
        }

        [HttpPost("remove-role")]
        public async Task<IActionResult>RemoveRole(AssignRoleDto model)
        {
            var currentAdminId = _userManager.GetUserId(User);

            if (currentAdminId == model.userID.ToString() &&
                model.roleName.Equals(
                    "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("You cannot remove your own Admin role.");
            }
            var user = await _userManager.FindByIdAsync(
           model.userID.ToString());

            if (user == null)
                return NotFound("User not found.");

            if (string.IsNullOrWhiteSpace(model.roleName))
                return BadRequest("Role name is required.");

            if (!await _roleManager.RoleExistsAsync(model.roleName))
                return NotFound("Role does not exist.");

            if (!await _userManager.IsInRoleAsync(user, model.roleName))
                return BadRequest("User does not have this role.");

            var result = await _userManager.RemoveFromRoleAsync(
                user, model.roleName);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Role removed successfully.");
        }

    }
}

