
using UrbanSignals.Domain.Entities;

namespace UrbanSignals.Domain.Services;

public static class AssignmentWorkflow
{
    public static bool CanTransition(
        AssignmentStatus currentStatus,
        AssignmentStatus newStatus)
    {
        return currentStatus switch
        {
            AssignmentStatus.Pending =>
                newStatus == AssignmentStatus.Accepted ||
                newStatus == AssignmentStatus.Cancelled,

            AssignmentStatus.Accepted =>
                newStatus == AssignmentStatus.InProgress ||
                newStatus == AssignmentStatus.Cancelled,

            AssignmentStatus.InProgress =>
                newStatus == AssignmentStatus.Completed ||
                newStatus == AssignmentStatus.Cancelled,

            AssignmentStatus.Completed => false,
            AssignmentStatus.Cancelled => false,

            _ => false
        };
    }

    public static bool TryChangeStatus(
        Assignment assignment,
        AssignmentStatus newStatus,
        DateTime? nowUtc = null)
    {
        ArgumentNullException.ThrowIfNull(assignment);

        if (!CanTransition(assignment.Status, newStatus))
        {
            return false;
        }

        DateTime currentTime = nowUtc ?? DateTime.UtcNow;

        // A task cannot be completed before it was assigned.
        if (newStatus == AssignmentStatus.Completed &&
            currentTime < assignment.AssignedAtUtc)
        {
            return false;
        }

        assignment.Status = newStatus;

        if (newStatus == AssignmentStatus.Completed)
        {
            assignment.CompletedAtUtc = currentTime;
        }

        return true;
    }
}
