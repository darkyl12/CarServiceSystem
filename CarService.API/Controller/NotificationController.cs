using CarService.Application.DTOs.Notification;
using CarService.Application.Interfaces;
using CarService.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarService.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationController :ControllerBase
    {
        private readonly INotificationService _notificationService;

       public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetMyNotifications()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            var notification =await _notificationService.GetMyNotificationsAsync(userId); ;
            return Ok(notification);

        }
        [AllowAnonymous]
        [HttpPut("{notificationId:guid}/read")]
        public async Task<IActionResult> MarkAsRead(Guid notificationId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var result = await _notificationService.MarkAsReadAsync(
                userId, notificationId);

            if (!result)
                return NotFound("Notification not found.");

            return Ok("Notification marked as read.");
        }

        // Mark all notifications as read
        [AllowAnonymous]
        [HttpPut("read-all")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            await _notificationService.MarkAllAsReadAsync(userId);

            return Ok("All notifications marked as read.");
        }

        // Delete one notification
        [HttpDelete("{notificationId:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteNotification(Guid notificationId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var result = await _notificationService.DeleteNotificationAsync(
                userId, notificationId);

            if (!result)
                return NotFound("Notification not found.");

            return Ok("Notification deleted successfully.");
        }
    }
}