
using System.ComponentModel.DataAnnotations;
using UrbanSignals.Domain.Entities;

namespace UrbanSignals.Domain.Services;

public static class ReportImageWorkflow
{
    public static ReportImage Create(
        Guid reportId,
        Guid uploadedByUserId,
        ActorType uploadedByType,
        string imageUrl,
        DateTime? uploadedAtUtc = null)
    {
        if (reportId == Guid.Empty)
            throw new ArgumentException("Report ID is required.", nameof(reportId));

        if (uploadedByUserId == Guid.Empty)
            throw new ArgumentException("Uploader ID is required.", nameof(uploadedByUserId));

        if (!Enum.IsDefined(typeof(ActorType), uploadedByType))
            throw new ArgumentException("Invalid uploader type.", nameof(uploadedByType));

        var image = new ReportImage
        {
            ReportId = reportId,
            UploadedByUserId = uploadedByUserId,
            UploadedByType = uploadedByType,
            ImageUrl = imageUrl?.Trim() ?? string.Empty,
            UploadedAtUtc = uploadedAtUtc ?? DateTime.UtcNow
        };

        Validator.ValidateObject(
            image,
            new ValidationContext(image),
            validateAllProperties: true);

        return image;
    }
}
