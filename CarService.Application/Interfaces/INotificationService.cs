using CarService.Application.DTOs.Notification;
using CarService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Application.Interfaces
{
    public interface INotificationService
    {
        Task<IEnumerable<NotificationDto>> GetMyNotificationsAsync(string userId);

        Task<bool> MarkAsReadAsync(string userId, Guid notificationId);

        Task<bool> MarkAllAsReadAsync(string userId);

        Task<bool> DeleteNotificationAsync(string userId, Guid notificationId);
        Task CreateNotificationAsync(Guid userId, string title, string message, NotificationType type);
    }
}
