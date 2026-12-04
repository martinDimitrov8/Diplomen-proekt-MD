using System.ComponentModel.DataAnnotations;

namespace UrbanSignals.Api.DTOs.Reports;

public class CreateReportRequest
{
    [Required]
    [MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MinLength(20)]
    [MaxLength(3000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    [Required]
    public Guid CategoryId { get; set; }

    [Required]
    public Guid CreatedByUserId { get; set; }
}