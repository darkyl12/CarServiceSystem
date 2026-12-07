using CarService.Application.DTOs.Notification;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using CarService.Domain.Enums;
using CarService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        public NotificationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> DeleteNotificationAsync(string userId, Guid notificationId)
        {
            var userGuid = Guid.Parse(userId);

            var notifications = await _unitOfWork.Notifications.FindAsync(
                n => n.Id == notificationId && n.UserId == userGuid
            );

            var notification = notifications.FirstOrDefault();

            if (notification == null)
                return false;

            _unitOfWork.Notifications.DeleteAsyn(notification);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task CreateNotificationAsync(Guid userId, string title, string message, NotificationType type)
        {
            var notifications = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type
            };
            await _unitOfWork.Notifications.AddAsyn(notifications);
        }

        public async Task<IEnumerable<NotificationDto>> GetMyNotificationsAsync(string userId)
        {
            var userGuid= Guid.Parse(userId);
            var notifications= await _unitOfWork.Notifications.FindAsync(n=>n.UserId == userGuid);
            return notifications.Select(n => new NotificationDto
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt,
            });
        }

        public async Task<bool> MarkAllAsReadAsync(string userId)
        {
            var userGuid = Guid.Parse(userId);
            var notifications = await _unitOfWork.Notifications.FindAsync(n => n.UserId == userGuid&&!n.IsRead);
            foreach (var notification in notifications)
            {
                notification.IsRead = true;
            }
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarkAsReadAsync(string userId, Guid notificationId)
        {
            var userGuid = Guid.Parse(userId);
            var notifications= await _unitOfWork.Notifications.FindAsync(n=> n.UserId == userGuid&&n.Id==notificationId);
            var notification=notifications.FirstOrDefault(n=>n.UserId == userGuid);
            if (notification != null)
            {
                return false;
            }
            notification.IsRead = true;
            await _unitOfWork.SaveChangesAsync();
            return true;

        }
    }
}
