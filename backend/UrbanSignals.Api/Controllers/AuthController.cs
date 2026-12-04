using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UrbanSignals.Api.DTOs.Auth;
using UrbanSignals.Infrastructure.Identity;

namespace UrbanSignals.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    UserManager<ApplicationUser> userManager) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);

        if (existingUser != null)
        {
            return BadRequest(new
            {
                message = "A user with this email already exists."
            });
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            CreatedAtUtc = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                errors = result.Errors.Select(x => x.Description)
            });
        }

        var roleResult = await userManager.AddToRoleAsync(user, "Citizen");

        if (!roleResult.Succeeded)
        {
            return BadRequest(new
            {
                errors = roleResult.Errors.Select(x => x.Description)
            });
        }

        return Ok(new
        {
            message = "Registration successful.",
            userId = user.Id,
            fullName = user.FullName,
            email = user.Email,
            role = "Citizen"
        });
    }
}