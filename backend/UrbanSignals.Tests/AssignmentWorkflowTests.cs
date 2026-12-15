
using UrbanSignals.Domain.Entities;
using UrbanSignals.Domain.Services;
using Xunit;

namespace UrbanSignals.Tests;

public class AssignmentWorkflowTests
{
    [Theory]
    [InlineData(AssignmentStatus.Pending, AssignmentStatus.Accepted)]
    [InlineData(AssignmentStatus.Pending, AssignmentStatus.Cancelled)]
    [InlineData(AssignmentStatus.Accepted, AssignmentStatus.InProgress)]
    [InlineData(AssignmentStatus.Accepted, AssignmentStatus.Cancelled)]
    [InlineData(AssignmentStatus.InProgress, AssignmentStatus.Completed)]
    [InlineData(AssignmentStatus.InProgress, AssignmentStatus.Cancelled)]
    public void CanTransition_ValidTransition_ReturnsTrue(
        AssignmentStatus current,
        AssignmentStatus next)
    {
        Assert.True(AssignmentWorkflow.CanTransition(current, next));
    }

    [Theory]
    [InlineData(AssignmentStatus.Pending, AssignmentStatus.InProgress)]
    [InlineData(AssignmentStatus.Pending, AssignmentStatus.Completed)]
    [InlineData(AssignmentStatus.Accepted, AssignmentStatus.Pending)]
    [InlineData(AssignmentStatus.Accepted, AssignmentStatus.Completed)]
    [InlineData(AssignmentStatus.InProgress, AssignmentStatus.Accepted)]
    [InlineData(AssignmentStatus.Completed, AssignmentStatus.Pending)]
    [InlineData(AssignmentStatus.Completed, AssignmentStatus.Cancelled)]
    [InlineData(AssignmentStatus.Cancelled, AssignmentStatus.Accepted)]
    [InlineData(AssignmentStatus.Cancelled, AssignmentStatus.Pending)]
    public void CanTransition_InvalidTransition_ReturnsFalse(
        AssignmentStatus current,
        AssignmentStatus next)
    {
        Assert.False(AssignmentWorkflow.CanTransition(current, next));
    }

    [Fact]
    public void TryChangeStatus_ValidTransition_UpdatesStatus()
    {
        var assignment = new Assignment
        {
            Status = AssignmentStatus.Pending
        };

        bool result = AssignmentWorkflow.TryChangeStatus(
            assignment,
            AssignmentStatus.Accepted);

        Assert.True(result);
        Assert.Equal(AssignmentStatus.Accepted, assignment.Status);
    }

    [Fact]
    public void TryChangeStatus_Completed_SetsCompletedAtUtc()
    {
        var assignedAt = new DateTime(2026, 12, 10, 10, 0, 0, DateTimeKind.Utc);
        var completedAt = new DateTime(2026, 12, 12, 12, 0, 0, DateTimeKind.Utc);

        var assignment = new Assignment
        {
            Status = AssignmentStatus.InProgress,
            AssignedAtUtc = assignedAt
        };

        bool result = AssignmentWorkflow.TryChangeStatus(
            assignment,
            AssignmentStatus.Completed,
            completedAt);

        Assert.True(result);
        Assert.Equal(AssignmentStatus.Completed, assignment.Status);
        Assert.Equal(completedAt, assignment.CompletedAtUtc);
    }

    [Fact]
    public void TryChangeStatus_InvalidTransition_DoesNotChangeAssignment()
    {
        var assignment = new Assignment
        {
            Status = AssignmentStatus.Pending
        };

        bool result = AssignmentWorkflow.TryChangeStatus(
            assignment,
            AssignmentStatus.Completed);

        Assert.False(result);
        Assert.Equal(AssignmentStatus.Pending, assignment.Status);
        Assert.Null(assignment.CompletedAtUtc);
    }

    [Fact]
    public void TryChangeStatus_CompletionBeforeAssignment_ReturnsFalse()
    {
        var assignedAt = new DateTime(2026, 12, 12, 10, 0, 0, DateTimeKind.Utc);
        var earlierTime = new DateTime(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc);

        var assignment = new Assignment
        {
            Status = AssignmentStatus.InProgress,
            AssignedAtUtc = assignedAt
        };

        bool result = AssignmentWorkflow.TryChangeStatus(
            assignment,
            AssignmentStatus.Completed,
            earlierTime);

        Assert.False(result);
        Assert.Equal(AssignmentStatus.InProgress, assignment.Status);
        Assert.Null(assignment.CompletedAtUtc);
    }

    [Fact]
    public void TryChangeStatus_NullAssignment_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            AssignmentWorkflow.TryChangeStatus(
                null!,
                AssignmentStatus.Accepted));
    }

    [Fact]
    public void TryChangeStatus_Cancelled_DoesNotSetCompletedAtUtc()
    {
        var assignment = new Assignment
        {
            Status = AssignmentStatus.Pending
        };

        bool result = AssignmentWorkflow.TryChangeStatus(
            assignment,
            AssignmentStatus.Cancelled);

        Assert.True(result);
        Assert.Equal(AssignmentStatus.Cancelled, assignment.Status);
        Assert.Null(assignment.CompletedAtUtc);
    }
}
