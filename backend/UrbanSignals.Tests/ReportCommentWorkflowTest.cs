
using System.ComponentModel.DataAnnotations;
using UrbanSignals.Domain.Entities;
using UrbanSignals.Domain.Services;
using Xunit;

namespace UrbanSignals.Tests;

public class ReportCommentWorkflowTests
{
    [Fact]
    public void Create_ValidData_ReturnsComment()
    {
        var reportId = Guid.NewGuid();
        var authorId = Guid.NewGuid();

        var comment = ReportCommentWorkflow.Create(
            reportId,
            authorId,
            ActorType.Citizen,
            "  Има нова информация.  ");

        Assert.Equal(reportId, comment.ReportId);
        Assert.Equal(authorId, comment.AuthorId);
        Assert.Equal(ActorType.Citizen, comment.AuthorType);
        Assert.Equal("Има нова информация.", comment.Body);
        Assert.True(comment.IsPublic);
    }

    [Fact]
    public void Create_ProvidedDate_UsesProvidedDate()
    {
        var date = new DateTime(2026, 12, 15, 12, 0, 0, DateTimeKind.Utc);

        var comment = ReportCommentWorkflow.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ActorType.Operator,
            "Проверка",
            nowUtc: date);

        Assert.Equal(date, comment.CreatedAtUtc);
    }

    [Fact]
    public void Create_EmptyReportId_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            ReportCommentWorkflow.Create(
                Guid.Empty,
                Guid.NewGuid(),
                ActorType.Citizen,
                "Тест"));
    }

    [Fact]
    public void Create_EmptyAuthorId_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            ReportCommentWorkflow.Create(
                Guid.NewGuid(),
                Guid.Empty,
                ActorType.Citizen,
                "Тест"));
    }

    [Fact]
    public void Create_InvalidAuthorType_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            ReportCommentWorkflow.Create(
                Guid.NewGuid(),
                Guid.NewGuid(),
                (ActorType)999,
                "Тест"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyBody_ThrowsException(string body)
    {
        Assert.Throws<ValidationException>(() =>
            ReportCommentWorkflow.Create(
                Guid.NewGuid(),
                Guid.NewGuid(),
                ActorType.Citizen,
                body));
    }

    [Fact]
    public void Create_BodyTooLong_ThrowsException()
    {
        Assert.Throws<ValidationException>(() =>
            ReportCommentWorkflow.Create(
                Guid.NewGuid(),
                Guid.NewGuid(),
                ActorType.Citizen,
                new string('A', 1501)));
    }

    [Fact]
    public void Create_InternalComment_IsNotPublic()
    {
        var comment = ReportCommentWorkflow.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            ActorType.Worker,
            "Вътрешна информация",
            isPublic: false);

        Assert.False(comment.IsPublic);
    }

    [Fact]
    public void CanBeViewedByCitizen_PublicComment_ReturnsTrue()
    {
        var comment = new ReportComment
        {
            IsPublic = true
        };

        Assert.True(ReportCommentWorkflow.CanBeViewedByCitizen(comment));
    }

    [Fact]
    public void CanBeViewedByCitizen_PrivateComment_ReturnsFalse()
    {
        var comment = new ReportComment
        {
            IsPublic = false
        };

        Assert.False(ReportCommentWorkflow.CanBeViewedByCitizen(comment));
    }

    [Fact]
    public void CanBeViewedByCitizen_NullComment_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            ReportCommentWorkflow.CanBeViewedByCitizen(null!));
    }
}
