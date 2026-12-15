
using System.ComponentModel.DataAnnotations;
using UrbanSignals.Domain.Entities;
using UrbanSignals.Domain.Services;
using Xunit;

namespace UrbanSignals.Tests;

public class ReportImageWorkflowTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateImage()
    {
        var reportId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var image = ReportImageWorkflow.Create(
            reportId,
            userId,
            ActorType.Citizen,
            " https://example.com/image.jpg ");

        Assert.Equal(reportId, image.ReportId);
        Assert.Equal(userId, image.UploadedByUserId);
        Assert.Equal("https://example.com/image.jpg", image.ImageUrl);
    }

    [Fact]
    public void Create_WithProvidedDate_ShouldUseProvidedDate()
    {
        var date = new DateTime(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc);

        var image = ReportImageWorkflow.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ActorType.Citizen,
            "https://example.com/image.jpg",
            date);

        Assert.Equal(date, image.UploadedAtUtc);
    }

    [Fact]
    public void Create_WithEmptyReportId_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            ReportImageWorkflow.Create(
                Guid.Empty,
                Guid.NewGuid(),
                ActorType.Citizen,
                "https://example.com/image.jpg"));
    }

    [Fact]
    public void Create_WithEmptyUploaderId_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            ReportImageWorkflow.Create(
                Guid.NewGuid(),
                Guid.Empty,
                ActorType.Citizen,
                "https://example.com/image.jpg"));
    }

    [Fact]
    public void Create_WithInvalidActorType_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            ReportImageWorkflow.Create(
                Guid.NewGuid(),
                Guid.NewGuid(),
                (ActorType)999,
                "https://example.com/image.jpg"));
    }

    [Fact]
    public void Create_WithEmptyUrl_ShouldThrow()
    {
        Assert.Throws<ValidationException>(() =>
            ReportImageWorkflow.Create(
                Guid.NewGuid(),
                Guid.NewGuid(),
                ActorType.Citizen,
                " "));
    }

    [Fact]
    public void Create_WithUrlLongerThan500Characters_ShouldThrow()
    {
        var longUrl = new string('a', 501);

        Assert.Throws<ValidationException>(() =>
            ReportImageWorkflow.Create(
                Guid.NewGuid(),
                Guid.NewGuid(),
                ActorType.Citizen,
                longUrl));
    }

    [Fact]
    public void Create_ShouldUseUtcDateByDefault()
    {
        var before = DateTime.UtcNow;

        var image = ReportImageWorkflow.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ActorType.Citizen,
            "https://example.com/image.jpg");

        var after = DateTime.UtcNow;

        Assert.InRange(image.UploadedAtUtc, before, after);
    }
}
