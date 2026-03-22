using System.Security.Claims;
using eCommerceApi.Data;
using eCommerceApi.DTOs;
using eCommerceApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eCommerceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]   // All order endpoints require JWT
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;
    private const decimal GstRate = 0.08m;

    public OrdersController(AppDbContext db) => _db = db;

    /// <summary>Place a new order. Calculates GST and records all line items.</summary>
    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] OrderCreateDto dto)
    {
        // Extract UserID from JWT claims
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out int userId))
            return Unauthorized();

        if (dto.Items == null || !dto.Items.Any())
            return BadRequest(ApiResponse<object>.Fail("Cart is empty."));

        // Build order items with item snapshots
        var orderItems = new List<OrderItem>();
        decimal orderTotal = 0;

        foreach (var cartItem in dto.Items)
        {
            var item = await _db.Items.FindAsync(cartItem.ItemID);
            if (item == null)
                return BadRequest(ApiResponse<object>.Fail($"Item {cartItem.ItemID} not found."));

            var lineTotal = item.UnitPrice * cartItem.Quantity;
            orderTotal += lineTotal;

            orderItems.Add(new OrderItem
            {
                ItemID = item.ItemID,
                ItemName = item.ItemName,    // snapshot at order time
                Quantity = cartItem.Quantity,
                UnitPrice = item.UnitPrice,
                TotalPrice = lineTotal
            });
        }

        // Calculate 8% GST
        var gst = Math.Round(orderTotal * GstRate, 2);
        var payable = orderTotal + gst;

        // Generate unique order reference number
        var refNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";

        var order = new Order
        {
            OrderRefNumber = refNumber,
            UserID = userId,
            OrderTotalAmount = Math.Round(orderTotal, 2),
            GSTAmount = gst,
            PayableAmount = Math.Round(payable, 2),
            OrderItems = orderItems
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return Ok(ApiResponse<object>.Ok(new { order.OrderID }, "Order placed successfully."));
    }

    /// <summary>Get all orders for the signed-in user.</summary>
    [HttpGet]
    public async Task<IActionResult> GetMyOrders()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var orders = await _db.Orders
            .Where(o => o.UserID == userId)
            .OrderByDescending(o => o.OrderDate)
            .Select(o => new
            {
                o.OrderID,
                o.OrderRefNumber,
                o.OrderTotalAmount,
                o.GSTAmount,
                o.PayableAmount,
                o.OrderDate,
                o.Status
            }).ToListAsync();

        return Ok(ApiResponse<object>.Ok(orders));
    }

    /// <summary>Get full detail of a single order including line items.</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var order = await _db.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.OrderID == id && o.UserID == userId);

        if (order == null)
            return NotFound(ApiResponse<object>.Fail("Order not found."));

        return Ok(ApiResponse<object>.Ok(new
        {
            order.OrderID,
            order.OrderRefNumber,
            order.OrderDate,
            order.Status,
            order.OrderTotalAmount,
            order.GSTAmount,
            order.PayableAmount,
            Items = order.OrderItems.Select(oi => new
            {
                oi.ItemID,
                oi.ItemName,
                oi.Quantity,
                oi.UnitPrice,
                oi.TotalPrice
            })
        }));
    }
}