
using System.ComponentModel.DataAnnotations;
using UrbanSignals.Domain.Entities;

namespace UrbanSignals.Domain.Services;

public static class ReportCommentWorkflow
{
    public static ReportComment Create(
        Guid reportId,
        Guid authorId,
        ActorType authorType,
        string body,
        bool isPublic = true,
        DateTime? nowUtc = null)
    {
        if (reportId == Guid.Empty)
            throw new ArgumentException("Report ID is required.", nameof(reportId));

        if (authorId == Guid.Empty)
            throw new ArgumentException("Author ID is required.", nameof(authorId));

        if (!Enum.IsDefined(typeof(ActorType), authorType))
            throw new ArgumentException("Invalid author type.", nameof(authorType));

        var comment = new ReportComment
        {
            ReportId = reportId,
            AuthorId = authorId,
            AuthorType = authorType,
            Body = body?.Trim() ?? string.Empty,
            IsPublic = isPublic,
            CreatedAtUtc = nowUtc ?? DateTime.UtcNow
        };

        Validator.ValidateObject(
            comment,
            new ValidationContext(comment),
            validateAllProperties: true);

        return comment;
    }

    public static bool CanBeViewedByCitizen(ReportComment comment)
    {
        ArgumentNullException.ThrowIfNull(comment);

        return comment.IsPublic;
    }
}
