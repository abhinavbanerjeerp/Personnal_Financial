using System.ComponentModel.DataAnnotations;

namespace PersonalFinance.Api.Models.DTOs.Auth;

public class RefreshTokenDto
{
    [Required]
    public required string RefreshToken { get; set; }
}
