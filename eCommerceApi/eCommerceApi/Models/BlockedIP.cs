using System.ComponentModel.DataAnnotations;
namespace eCommerceApi.Models;


public class BlockedIP
{
    [Key]
    public int BlockID { get; set; }
    public string IPAddress { get; set; } = string.Empty;
    public DateTime BlockedAt { get; set; } = DateTime.UtcNow;
    public DateTime UnblockAt { get; set; }
}
