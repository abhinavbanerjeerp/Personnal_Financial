using System.ComponentModel.DataAnnotations;

namespace PersonalFinance.Api.Models.DTOs.Household;

public class UpdateHouseholdDto
{
    [Required]
    [MaxLength(200)]
    public required string Name { get; set; }
}
