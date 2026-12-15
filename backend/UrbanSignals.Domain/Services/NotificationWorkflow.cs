
using System.ComponentModel.DataAnnotations;
using UrbanSignals.Domain.Entities;

namespace UrbanSignals.Domain.Services;

public static class NotificationWorkflow
{
    public static Notification Create(
        Guid userId,
        string title,
        string message,
        DateTime? nowUtc = null)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.", nameof(userId));

        var notification = new Notification
        {
            UserId = userId,
            Title = title?.Trim() ?? string.Empty,
            Message = message?.Trim() ?? string.Empty,
            CreatedAtUtc = nowUtc ?? DateTime.UtcNow,
            IsRead = false
        };

        Validator.ValidateObject(
            notification,
            new ValidationContext(notification),
            validateAllProperties: true);

        return notification;
    }

    public static bool MarkAsRead(Notification notification)
    {
        ArgumentNullException.ThrowIfNull(notification);

        if (notification.IsRead)
            return false;

        notification.IsRead = true;
        return true;
    }
}