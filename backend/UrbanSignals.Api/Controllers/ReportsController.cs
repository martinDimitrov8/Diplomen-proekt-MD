using UrbanSignals.Domain.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrbanSignals.Api.DTOs.Reports;
using UrbanSignals.Domain.Entities;
using UrbanSignals.Infrastructure.Persistence;

namespace UrbanSignals.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(ApplicationDbContext db) : ControllerBase
{
    // GET: api/reports
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? status,
        [FromQuery] Guid? categoryId,
        CancellationToken cancellationToken)
    {
        var query = db.Reports
            .AsNoTracking()
            .Include(x => x.Category)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<ReportStatus>(
                    status,
                    true,
                    out var parsedStatus))
            {
                return BadRequest(new
                {
                    message = "Invalid report status."
                });
            }

            query = query.Where(x => x.Status == parsedStatus);
        }

        var reports = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new
            {
                x.Id,
                x.Title,
                x.Address,
                x.Status,
                x.CreatedAtUtc,
                Category = x.Category.Name
            })
            .ToListAsync(cancellationToken);

        return Ok(reports);
    }

    // GET: api/reports/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var report = await db.Reports
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id,
                x.Title,
                x.Description,
                x.Address,
                x.Latitude,
                x.Longitude,
                x.Status,
                x.CreatedAtUtc,
                Category = x.Category.Name
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (report is null)
        {
            return NotFound();
        }

        return Ok(report);
    }

    // POST: api/reports
    [Authorize(Roles = "Citizen")]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateReportRequest request,
        CancellationToken cancellationToken)
    {
        // Get the authenticated user's ID from the JWT token
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
        {
            return Unauthorized(new
            {
                message = "Invalid user identity."
            });
        }

        // Validate coordinates
        if (request.Latitude.HasValue &&
            (request.Latitude.Value < -90 ||
             request.Latitude.Value > 90))
        {
            return BadRequest(new
            {
                message = "Latitude must be between -90 and 90."
            });
        }

        if (request.Longitude.HasValue &&
            (request.Longitude.Value < -180 ||
             request.Longitude.Value > 180))
        {
            return BadRequest(new
            {
                message = "Longitude must be between -180 and 180."
            });
        }

        // Check whether category exists and is active
        var categoryExists = await db.ReportCategories
            .AnyAsync(
                x => x.Id == request.CategoryId && x.IsActive,
                cancellationToken);

        if (!categoryExists)
        {
            return BadRequest(new
            {
                message = "The selected category does not exist or is inactive."
            });
        }

        // Check whether the authenticated user exists
        var userExists = await db.Users
            .AnyAsync(
                x => x.Id == userId,
                cancellationToken);

        if (!userExists)
        {
            return Unauthorized(new
            {
                message = "The authenticated user does not exist."
            });
        }

        var report = new Report
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Address = request.Address.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            CategoryId = request.CategoryId,
            CreatedByUserId = userId,
            Status = ReportStatus.Submitted,
            CreatedAtUtc = DateTime.UtcNow
        };
// Add the report
db.Reports.Add(report);

// Create initial status history
var initialHistory = ReportStatusHistoryWorkflow.Create(
    report.Id,
    oldStatus: null,
    newStatus: ReportStatus.Submitted,
    changedByUserId: userId,
    changedByType: ActorType.Citizen,
    note: "Сигналът е създаден."
);

// Add history to the report
report.StatusHistory.Add(initialHistory);

// Save report and history together
await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(
            nameof(GetById),
            new { id = report.Id },
            new
            {
                report.Id,
                report.Title,
                report.Description,
                report.Address,
                report.Latitude,
                report.Longitude,
                report.CategoryId,
                report.Status,
                report.CreatedAtUtc
            });
    }

    // PATCH: api/reports/{id}/status
    [Authorize(Roles = "Operator,Administrator")]
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        [FromBody] ChangeReportStatusRequest request,
        CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
        {
            return Unauthorized(new
            {
                message = "Invalid user identity."
            });
        }

        var userExists = await db.Users
            .AnyAsync(x => x.Id == userId, cancellationToken);

        if (!userExists)
        {
            return Unauthorized(new
            {
                message = "The authenticated user does not exist."
            });
        }

        var report = await db.Reports
            .Include(x => x.StatusHistory)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (report is null)
        {
            return NotFound(new
            {
                message = "Report not found."
            });
        }

        var oldStatus = report.Status;
        var nowUtc = DateTime.UtcNow;

        var statusChanged = ReportWorkflow.TryChangeStatus(
            report,
            request.NewStatus,
            nowUtc);

        if (!statusChanged)
        {
            return BadRequest(new
            {
                message = "This status transition is not allowed."
            });
        }

        var actorType = User.IsInRole("Administrator")
    ? ActorType.Administrator
    : ActorType.Operator;

    var history = ReportStatusHistoryWorkflow.Create(
        report.Id,
        oldStatus,
        request.NewStatus,
        userId,
        actorType,
        request.Note,
        nowUtc);

        report.StatusHistory.Add(history);

        await db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            message = "Report status updated successfully.",
            report.Id,
            OldStatus = oldStatus,
            NewStatus = report.Status,
            report.UpdatedAtUtc
        });
    }
// GET: api/reports/{id}/history
[HttpGet("{id:guid}/history")]
public async Task<IActionResult> GetHistory(
    Guid id,
    CancellationToken cancellationToken)
{
    var reportExists = await db.Reports
        .AnyAsync(x => x.Id == id, cancellationToken);

    if (!reportExists)
    {
        return NotFound(new
        {
            message = "Report not found."
        });
    }

    var history = await db.Set<ReportStatusHistory>()
        .AsNoTracking()
        .Where(x => x.ReportId == id)
        .OrderBy(x => x.ChangedAtUtc)
        .Select(x => new ReportStatusHistoryResponse
        {
            Id = x.Id,
            OldStatus = x.OldStatus,
            NewStatus = x.NewStatus,
            ChangedByUserId = x.ChangedByUserId,
            ChangedByType = x.ChangedByType,
            ChangedAtUtc = x.ChangedAtUtc,
            Note = x.Note
        })
        .ToListAsync(cancellationToken);

    return Ok(history);
}
}