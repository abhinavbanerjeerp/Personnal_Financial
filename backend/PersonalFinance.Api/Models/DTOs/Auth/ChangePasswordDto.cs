using System.ComponentModel.DataAnnotations;

namespace PersonalFinance.Api.Models.DTOs.Auth;

public class ChangePasswordDto
{
    [Required]
    public required string CurrentPassword { get; set; }

    [Required]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    [MaxLength(100)]
    public required string NewPassword { get; set; }
}
