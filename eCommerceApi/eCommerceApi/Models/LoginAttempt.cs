using System.ComponentModel.DataAnnotations;

namespace eCommerceApi.Models;

public class LoginAttempt
{
    [Key]
    public int AttemptID { get; set; }
    public string IPAddress { get; set; } = string.Empty;
    public DateTime AttemptTime { get; set; } = DateTime.UtcNow;
    public bool IsSuccess { get; set; }
}

