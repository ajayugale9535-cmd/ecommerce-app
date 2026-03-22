namespace eCommerceApi.DTOs;

public class LoginDto
{
    // Accepts email OR mobile number
    public string EmailOrMobile { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}