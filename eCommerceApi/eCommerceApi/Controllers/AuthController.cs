using eCommerceApi.Data;
using eCommerceApi.DTOs;
using eCommerceApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eCommerceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;
    private readonly IPBlockService _ipBlock;

    public AuthController(AppDbContext db, JwtService jwt, IPBlockService ipBlock)
    {
        _db = db;
        _jwt = jwt;
        _ipBlock = ipBlock;
    }

    /// <summary>Sign in with email or mobile + password. Returns JWT.</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        // Get caller IP
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        // Check if this IP is currently blocked
        if (await _ipBlock.IsBlockedAsync(ip))
            return StatusCode(429, ApiResponse<object>.Fail(
                "Too many failed attempts. Please try again in 1 minute."));

        // Find user by email or mobile
        var user = await _db.Users.FirstOrDefaultAsync(u =>
            u.Email == dto.EmailOrMobile ||
            u.MobileNumber == dto.EmailOrMobile);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            await _ipBlock.RecordFailedAttemptAsync(ip);
            return Unauthorized(ApiResponse<object>.Fail("Invalid credentials."));
        }

        // Successful login
        await _ipBlock.RecordSuccessAsync(ip);
        var token = _jwt.GenerateToken(user);

        return Ok(ApiResponse<object>.Ok(new
        {
            token,
            user = new { user.UserID, user.Email, user.MobileNumber }
        }, "Login successful."));
    }
}