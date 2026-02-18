namespace PersonalFinance.Api.Models.Entities;

public class HouseholdMember
{
    public Guid Id { get; set; }
    public Guid HouseholdId { get; set; }
    public Guid UserId { get; set; }
    public HouseholdRole Role { get; set; }
    public DateTime JoinedAt { get; set; }
    public Guid? InvitedByUserId { get; set; }

    // Navigation properties
    public Household Household { get; set; } = null!;
    public User User { get; set; } = null!;
    public User? InvitedBy { get; set; }
}
