using System.ComponentModel.DataAnnotations;

namespace eCommerceApi.DTOs;

public class RegisterDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[69]\d{7}$",
        ErrorMessage = "Mobile must be 8 digits starting with 6 or 9.")]
    public string MobileNumber { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^(?=.*[A-Z])(?=.*\d)(?=.*[!@#\$\*&])[A-Za-z\d!@#\$\*&]{8,12}$",
        ErrorMessage = "Password: 8-12 chars, 1 uppercase, 1 number, 1 symbol (!@#$*&).")]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required]
    [Range(typeof(bool), "true", "true",
        ErrorMessage = "You must accept terms and conditions.")]
    public bool AgreeTerms { get; set; }
}