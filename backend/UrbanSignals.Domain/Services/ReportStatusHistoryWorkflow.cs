
using System.ComponentModel.DataAnnotations;
using UrbanSignals.Domain.Entities;

namespace UrbanSignals.Domain.Services;

public static class ReportStatusHistoryWorkflow
{
    public static ReportStatusHistory Create(
        Guid reportId,
        ReportStatus? oldStatus,
        ReportStatus newStatus,
        Guid changedByUserId,
        ActorType changedByType,
        string? note = null,
        DateTime? changedAtUtc = null)
    {
        if (reportId == Guid.Empty)
            throw new ArgumentException("Report ID is required.", nameof(reportId));

        if (!Enum.IsDefined(typeof(ReportStatus), newStatus))
            throw new ArgumentException("Invalid new status.", nameof(newStatus));

        if (oldStatus.HasValue &&
            !Enum.IsDefined(typeof(ReportStatus), oldStatus.Value))
            throw new ArgumentException("Invalid old status.", nameof(oldStatus));

        if (changedByUserId == Guid.Empty)
            throw new ArgumentException("User ID is required.", nameof(changedByUserId));

        if (!Enum.IsDefined(typeof(ActorType), changedByType))
            throw new ArgumentException("Invalid user type.", nameof(changedByType));

        var history = new ReportStatusHistory
        {
            ReportId = reportId,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            ChangedByUserId = changedByUserId,
            ChangedByType = changedByType,
            Note = note?.Trim(),
            ChangedAtUtc = changedAtUtc ?? DateTime.UtcNow
        };

        Validator.ValidateObject(
            history,
            new ValidationContext(history),
            validateAllProperties: true);

        return history;
    }
}
