using System.ComponentModel.DataAnnotations;
using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Models.DTOs.Household;

public class AddHouseholdMemberDto
{
    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    public HouseholdRole Role { get; set; } = HouseholdRole.Member;
}
