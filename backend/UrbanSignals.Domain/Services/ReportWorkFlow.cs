
using UrbanSignals.Domain.Entities;

namespace UrbanSignals.Domain.Services;

public static class ReportWorkflow
{
    public static bool CanTransition(
        ReportStatus currentStatus,
        ReportStatus newStatus)
    {
        return currentStatus switch
        {
            ReportStatus.Submitted =>
                newStatus == ReportStatus.UnderReview ||
                newStatus == ReportStatus.Rejected,

            ReportStatus.UnderReview =>
                newStatus == ReportStatus.Assigned ||
                newStatus == ReportStatus.Rejected,

            ReportStatus.Assigned =>
                newStatus == ReportStatus.InProgress ||
                newStatus == ReportStatus.Rejected,

            ReportStatus.InProgress =>
                newStatus == ReportStatus.Resolved,

            ReportStatus.Resolved => false,
            ReportStatus.Rejected => false,

            _ => false
        };
    }

    public static bool TryChangeStatus(
        Report report,
        ReportStatus newStatus,
        DateTime? nowUtc = null)
    {
        ArgumentNullException.ThrowIfNull(report);

        if (!CanTransition(report.Status, newStatus))
        {
            return false;
        }

        report.Status = newStatus;
        report.UpdatedAtUtc = nowUtc ?? DateTime.UtcNow;

        return true;
    }
}
