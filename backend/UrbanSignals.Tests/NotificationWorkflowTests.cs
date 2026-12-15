using System.ComponentModel.DataAnnotations;
using UrbanSignals.Domain.Entities;
using UrbanSignals.Domain.Services;
using Xunit;

namespace UrbanSignals.Tests;

public class NotificationWorkflowTests
{
    [Fact]
    public void Create_ValidData_ReturnsUnreadNotification()
    {
        var userId = Guid.NewGuid();

        var notification = NotificationWorkflow.Create(
            userId,
            " Нов сигнал ",
            "Има нов подаден сигнал.");

        Assert.Equal(userId, notification.UserId);
        Assert.Equal("Нов сигнал", notification.Title);
        Assert.Equal("Има нов подаден сигнал.", notification.Message);
        Assert.False(notification.IsRead);
    }

    [Fact]
    public void Create_ProvidedDate_UsesProvidedDate()
    {
        var date = new DateTime(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc);

        var notification = NotificationWorkflow.Create(
            Guid.NewGuid(),
            "Тест",
            "Тестово съобщение",
            date);

        Assert.Equal(date, notification.CreatedAtUtc);
    }

    [Fact]
    public void Create_EmptyUserId_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            NotificationWorkflow.Create(
                Guid.Empty,
                "Заглавие",
                "Съобщение"));
    }

    [Theory]
    [InlineData("", "Съобщение")]
    [InlineData("Заглавие", "")]
    [InlineData("   ", "Съобщение")]
    [InlineData("Заглавие", "   ")]
    public void Create_EmptyTitleOrMessage_ThrowsException(
        string title,
        string message)
    {
        Assert.Throws<ValidationException>(() =>
            NotificationWorkflow.Create(
                Guid.NewGuid(),
                title,
                message));
    }

    [Fact]
    public void Create_TitleTooLong_ThrowsException()
    {
        Assert.Throws<ValidationException>(() =>
            NotificationWorkflow.Create(
                Guid.NewGuid(),
                new string('A', 121),
                "Съобщение"));
    }

    [Fact]
    public void Create_MessageTooLong_ThrowsException()
    {
        Assert.Throws<ValidationException>(() =>
            NotificationWorkflow.Create(
                Guid.NewGuid(),
                "Заглавие",
                new string('A', 1001)));
    }

    [Fact]
    public void MarkAsRead_UnreadNotification_ReturnsTrue()
    {
        var notification = new Notification
        {
            IsRead = false
        };

        bool result = NotificationWorkflow.MarkAsRead(notification);

        Assert.True(result);
        Assert.True(notification.IsRead);
    }

    [Fact]
    public void MarkAsRead_AlreadyReadNotification_ReturnsFalse()
    {
        var notification = new Notification
        {
            IsRead = true
        };

        bool result = NotificationWorkflow.MarkAsRead(notification);

        Assert.False(result);
        Assert.True(notification.IsRead);
    }

    [Fact]
    public void MarkAsRead_NullNotification_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            NotificationWorkflow.MarkAsRead(null!));
    }
}
