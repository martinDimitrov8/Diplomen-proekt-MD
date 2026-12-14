using System.ComponentModel.DataAnnotations;
using UrbanSignals.Domain.Entities;
using Xunit;

namespace UrbanSignals.Tests;

public class SmokeTests
{
    [Fact]
    public void NewReport_DefaultStatus_IsSubmitted()
    {
        var report = new Report();
        Assert.Equal(ReportStatus.Submitted, report.Status);
    }

    [Fact]
    public void NewAssignment_DefaultStatus_IsPending()
    {
        var assignment = new Assignment();
        Assert.Equal(AssignmentStatus.Pending, assignment.Status);
    }

    [Fact]
    public void NewReport_Collections_AreInitialized()
    {
        var report = new Report();

        Assert.NotNull(report.Images);
        Assert.NotNull(report.StatusHistory);
        Assert.NotNull(report.Assignments);
        Assert.NotNull(report.Comments);
    }

    [Fact]
    public void NewReport_CreatedAtUtc_IsSet()
    {
        var before = DateTime.UtcNow;
        var report = new Report();
        var after = DateTime.UtcNow;

        Assert.InRange(report.CreatedAtUtc, before, after);
    }

    [Fact]
    public void NewCategory_DefaultIsActive_IsTrue()
    {
        var category = new ReportCategory();
        Assert.True(category.IsActive);
    }

    [Fact]
    public void ValidReport_PassesValidation()
    {
        var report = new Report
        {
            Title = "Дупка на улицата",
            Description = "Има голяма дупка на пътното платно, която създава опасност за автомобилите.",
            Address = "гр. София, ул. Витоша"
        };

        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            report,
            new ValidationContext(report),
            results,
            true);

        Assert.True(isValid);
    }

    [Fact]
    public void Report_WithShortDescription_FailsValidation()
    {
        var report = new Report
        {
            Title = "Проблем",
            Description = "Твърде кратко",
            Address = "гр. София"
        };

        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            report,
            new ValidationContext(report),
            results,
            true);

        Assert.False(isValid);
        Assert.Contains(results, result =>
            result.MemberNames.Contains(nameof(Report.Description)));
    }

    [Fact]
    public void Report_WithoutTitle_FailsValidation()
    {
        var report = new Report
        {
            Title = "",
            Description = "Това е достатъчно дълго описание на проблема.",
            Address = "гр. София"
        };

        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            report,
            new ValidationContext(report),
            results,
            true);

        Assert.False(isValid);
    }
}
