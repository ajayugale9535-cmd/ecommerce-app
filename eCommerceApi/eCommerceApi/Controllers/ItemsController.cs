using eCommerceApi.Data;
using eCommerceApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eCommerceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ItemsController(AppDbContext db) => _db = db;

    /// <summary>Get all active items. Public - no auth required.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _db.Items
            .Where(i => i.IsActive)
            .Select(i => new
            {
                i.ItemID,
                i.ItemName,
                i.ImageURL,
                i.UnitPrice
            }).ToListAsync();

        return Ok(ApiResponse<object>.Ok(items));
    }
}