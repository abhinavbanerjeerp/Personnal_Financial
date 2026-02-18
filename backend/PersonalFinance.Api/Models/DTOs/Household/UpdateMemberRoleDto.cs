using System.ComponentModel.DataAnnotations;
using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Models.DTOs.Household;

public class UpdateMemberRoleDto
{
    [Required]
    public HouseholdRole Role { get; set; }
}
