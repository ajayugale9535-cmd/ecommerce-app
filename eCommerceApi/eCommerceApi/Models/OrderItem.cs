using System.ComponentModel.DataAnnotations;

namespace eCommerceApi.Models;

public class OrderItem
{
    [Key]
    public int OrderItemID { get; set; }
    public int OrderID { get; set; }
    public int ItemID { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }

    // Navigation
    public Order? Order { get; set; }
}