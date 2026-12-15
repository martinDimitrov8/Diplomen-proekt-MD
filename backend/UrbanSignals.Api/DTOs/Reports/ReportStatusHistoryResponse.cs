using UrbanSignals.Domain.Entities;

namespace UrbanSignals.Api.DTOs.Reports;

public class ReportStatusHistoryResponse
{
    public Guid Id { get; set; }
    public ReportStatus? OldStatus { get; set; }
    public ReportStatus NewStatus { get; set; }
    public Guid ChangedByUserId { get; set; }
    public ActorType ChangedByType { get; set; }
    public DateTime ChangedAtUtc { get; set; }
    public string? Note { get; set; }
}