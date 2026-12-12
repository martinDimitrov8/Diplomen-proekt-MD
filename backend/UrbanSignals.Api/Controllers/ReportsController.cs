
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

        db.Reports.Add(report);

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
}
