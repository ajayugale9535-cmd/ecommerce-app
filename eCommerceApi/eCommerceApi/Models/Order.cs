using System.ComponentModel.DataAnnotations;

namespace eCommerceApi.Models;

public class Order
{
    [Key]
    public int OrderID { get; set; }
    public string OrderRefNumber { get; set; } = string.Empty;
    public int UserID { get; set; }
    public decimal OrderTotalAmount { get; set; }
    public decimal GSTAmount { get; set; }
    public decimal PayableAmount { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Placed";

    // Navigation
    public User? User { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}