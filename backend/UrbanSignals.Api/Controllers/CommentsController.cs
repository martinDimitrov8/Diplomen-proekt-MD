
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrbanSignals.Api.DTOs.Comments;
using UrbanSignals.Domain.Entities;
using UrbanSignals.Infrastructure.Persistence;

namespace UrbanSignals.Api.Controllers;

[ApiController]
[Route("api/reports/{reportId:guid}/comments")]
public class CommentsController(ApplicationDbContext db) : ControllerBase
{
    // GET: api/reports/{reportId}/comments
    [HttpGet]
    public async Task<IActionResult> GetPublicComments(
        Guid reportId,
        CancellationToken cancellationToken)
    {
        var exists = await db.Reports.AnyAsync(
            x => x.Id == reportId,
            cancellationToken);

        if (!exists)
            return NotFound(new { message = "Сигналът не е намерен." });

        var comments = await db.ReportComments
            .AsNoTracking()
            .Where(x => x.ReportId == reportId && x.IsPublic)
            .OrderBy(x => x.CreatedAtUtc)
            .Select(x => new
            {
                x.Id,
                x.Body,
                x.CreatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return Ok(comments);
    }

    // POST: api/reports/{reportId}/comments
    [Authorize(Roles = "Citizen")]
    [HttpPost]
    public async Task<IActionResult> CreateComment(
        Guid reportId,
        CreateCommentRequest request,
        CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var reportExists = await db.Reports.AnyAsync(
            x => x.Id == reportId,
            cancellationToken);

        if (!reportExists)
            return NotFound(new { message = "Сигналът не е намерен." });

        var userExists = await db.Users.AnyAsync(
            x => x.Id == userId,
            cancellationToken);

        if (!userExists)
            return Unauthorized();

        var comment = new ReportComment
        {
            Id = Guid.NewGuid(),
            ReportId = reportId,
            AuthorId = userId,
            AuthorType = ActorType.Citizen,
            Body = request.Body.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            IsPublic = true
        };

        db.ReportComments.Add(comment);
        await db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            message = "Коментарът е добавен успешно.",
            comment.Id,
            comment.Body,
            comment.CreatedAtUtc
        });
    }
}
