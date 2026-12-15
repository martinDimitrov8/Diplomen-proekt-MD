
using System.ComponentModel.DataAnnotations;
using UrbanSignals.Domain.Entities;
using UrbanSignals.Domain.Services;
using Xunit;

namespace UrbanSignals.Tests;

public class ReportStatusHistoryWorkflowTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateHistory()
    {
        var reportId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var history = ReportStatusHistoryWorkflow.Create(
            reportId,
            ReportStatus.Submitted,
            ReportStatus.UnderReview,
            userId,
            ActorType.Operator,
            " Status changed ");

        Assert.Equal(reportId, history.ReportId);
        Assert.Equal(userId, history.ChangedByUserId);
        Assert.Equal(ReportStatus.Submitted, history.OldStatus);
        Assert.Equal(ReportStatus.UnderReview, history.NewStatus);
        Assert.Equal("Status changed", history.Note);
    }

    [Fact]
    public void Create_WithNullOldStatus_ShouldAllowInitialStatus()
    {
        var history = ReportStatusHistoryWorkflow.Create(
            Guid.NewGuid(),
            null,
            ReportStatus.Submitted,
            Guid.NewGuid(),
            ActorType.Citizen);

        Assert.Null(history.OldStatus);
        Assert.Equal(ReportStatus.Submitted, history.NewStatus);
    }

    [Fact]
    public void Create_WithProvidedDate_ShouldUseProvidedDate()
    {
        var date = new DateTime(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc);

        var history = ReportStatusHistoryWorkflow.Create(
            Guid.NewGuid(),
            ReportStatus.Submitted,
            ReportStatus.UnderReview,
            Guid.NewGuid(),
            ActorType.Operator,
            changedAtUtc: date);

        Assert.Equal(date, history.ChangedAtUtc);
    }

    [Fact]
    public void Create_WithEmptyReportId_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            ReportStatusHistoryWorkflow.Create(
                Guid.Empty,
                null,
                ReportStatus.Submitted,
                Guid.NewGuid(),
                ActorType.Citizen));
    }

    [Fact]
    public void Create_WithInvalidNewStatus_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            ReportStatusHistoryWorkflow.Create(
                Guid.NewGuid(),
                null,
                (ReportStatus)999,
                Guid.NewGuid(),
                ActorType.Citizen));
    }

    [Fact]
    public void Create_WithInvalidOldStatus_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            ReportStatusHistoryWorkflow.Create(
                Guid.NewGuid(),
                (ReportStatus)999,
                ReportStatus.UnderReview,
                Guid.NewGuid(),
                ActorType.Operator));
    }

    [Fact]
    public void Create_WithEmptyUserId_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            ReportStatusHistoryWorkflow.Create(
                Guid.NewGuid(),
                null,
                ReportStatus.Submitted,
                Guid.Empty,
                ActorType.Citizen));
    }

    [Fact]
    public void Create_WithInvalidActorType_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            ReportStatusHistoryWorkflow.Create(
                Guid.NewGuid(),
                null,
                ReportStatus.Submitted,
                Guid.NewGuid(),
                (ActorType)999));
    }

    [Fact]
    public void Create_WithNoteLongerThan500Characters_ShouldThrow()
    {
        var note = new string('a', 501);

        Assert.Throws<ValidationException>(() =>
            ReportStatusHistoryWorkflow.Create(
                Guid.NewGuid(),
                null,
                ReportStatus.Submitted,
                Guid.NewGuid(),
                ActorType.Citizen,
                note));
    }

    [Fact]
    public void Create_ShouldUseUtcDateByDefault()
    {
        var before = DateTime.UtcNow;

        var history = ReportStatusHistoryWorkflow.Create(
            Guid.NewGuid(),
            null,
            ReportStatus.Submitted,
            Guid.NewGuid(),
            ActorType.Citizen);

        var after = DateTime.UtcNow;

        Assert.InRange(history.ChangedAtUtc, before, after);
    }
}
