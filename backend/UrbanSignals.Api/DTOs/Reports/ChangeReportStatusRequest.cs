
using System.ComponentModel.DataAnnotations;
using UrbanSignals.Domain.Entities;
using UrbanSignals.Domain.Services;

namespace UrbanSignals.Api.DTOs.Reports;

public class ChangeReportStatusRequest
{
    [Required]
    public ReportStatus NewStatus { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }
}
