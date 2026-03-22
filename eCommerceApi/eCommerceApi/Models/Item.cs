using System.ComponentModel.DataAnnotations;
namespace eCommerceApi.Models;


public class Item
{
    [Key]
    public int ItemID { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string? ImageURL { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; } = true;
}