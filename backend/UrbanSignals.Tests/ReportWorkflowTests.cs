
using UrbanSignals.Domain.Entities;
using UrbanSignals.Domain.Services;
using Xunit;

namespace UrbanSignals.Tests;

public class ReportWorkflowTests
{
    [Theory]
    [InlineData(ReportStatus.Submitted, ReportStatus.UnderReview)]
    [InlineData(ReportStatus.Submitted, ReportStatus.Rejected)]
    [InlineData(ReportStatus.UnderReview, ReportStatus.Assigned)]
    [InlineData(ReportStatus.UnderReview, ReportStatus.Rejected)]
    [InlineData(ReportStatus.Assigned, ReportStatus.InProgress)]
    [InlineData(ReportStatus.Assigned, ReportStatus.Rejected)]
    [InlineData(ReportStatus.InProgress, ReportStatus.Resolved)]
    public void CanTransition_ValidTransition_ReturnsTrue(
        ReportStatus current,
        ReportStatus next)
    {
        Assert.True(ReportWorkflow.CanTransition(current, next));
    }

    [Theory]
    [InlineData(ReportStatus.Submitted, ReportStatus.Resolved)]
    [InlineData(ReportStatus.UnderReview, ReportStatus.Submitted)]
    [InlineData(ReportStatus.Assigned, ReportStatus.UnderReview)]
    [InlineData(ReportStatus.InProgress, ReportStatus.Assigned)]
    [InlineData(ReportStatus.Resolved, ReportStatus.InProgress)]
    [InlineData(ReportStatus.Rejected, ReportStatus.UnderReview)]
    public void CanTransition_InvalidTransition_ReturnsFalse(
        ReportStatus current,
        ReportStatus next)
    {
        Assert.False(ReportWorkflow.CanTransition(current, next));
    }

    [Fact]
    public void TryChangeStatus_ValidTransition_UpdatesStatus()
    {
        var report = new Report
        {
            Status = ReportStatus.Submitted
        };

        var result = ReportWorkflow.TryChangeStatus(
            report,
            ReportStatus.UnderReview);

        Assert.True(result);
        Assert.Equal(ReportStatus.UnderReview, report.Status);
        Assert.NotNull(report.UpdatedAtUtc);
    }

    [Fact]
    public void TryChangeStatus_InvalidTransition_DoesNotUpdateStatus()
    {
        var report = new Report
        {
            Status = ReportStatus.Submitted
        };

        var result = ReportWorkflow.TryChangeStatus(
            report,
            ReportStatus.Resolved);

        Assert.False(result);
        Assert.Equal(ReportStatus.Submitted, report.Status);
        Assert.Null(report.UpdatedAtUtc);
    }

    [Fact]
    public void TryChangeStatus_UsesProvidedDate()
    {
        var report = new Report
        {
            Status = ReportStatus.Submitted
        };

        var expectedDate = new DateTime(
            2026, 12, 14, 12, 0, 0, DateTimeKind.Utc);

        ReportWorkflow.TryChangeStatus(
            report,
            ReportStatus.UnderReview,
            expectedDate);

        Assert.Equal(expectedDate, report.UpdatedAtUtc);
    }

    [Fact]
    public void TryChangeStatus_NullReport_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            ReportWorkflow.TryChangeStatus(
                null!,
                ReportStatus.UnderReview));
    }
}
