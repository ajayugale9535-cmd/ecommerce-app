using eCommerceApi.Data;
using eCommerceApi.DTOs;
using eCommerceApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eCommerceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db) => _db = db;

    /// <summary>Register a new user.</summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<object>.Fail(
                string.Join("; ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage))));

        // Check email uniqueness
        if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
            return Conflict(ApiResponse<object>.Fail("Email already registered."));

        // Check mobile uniqueness
        if (await _db.Users.AnyAsync(u => u.MobileNumber == dto.MobileNumber))
            return Conflict(ApiResponse<object>.Fail("Mobile number already registered."));

        var user = new User
        {
            Email = dto.Email,
            MobileNumber = dto.MobileNumber,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok(ApiResponse<object>.Ok(null, "Registration successful."));
    }
}