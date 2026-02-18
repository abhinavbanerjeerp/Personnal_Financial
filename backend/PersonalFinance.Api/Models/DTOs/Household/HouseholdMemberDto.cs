using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Models.DTOs.Household;

public class HouseholdMemberDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public required string Email { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string FullName { get; set; }
    public HouseholdRole Role { get; set; }
    public DateTime JoinedAt { get; set; }
    public Guid? InvitedByUserId { get; set; }
    public string? InvitedByName { get; set; }
}
