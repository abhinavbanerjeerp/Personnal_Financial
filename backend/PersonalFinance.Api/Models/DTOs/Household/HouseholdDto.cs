namespace PersonalFinance.Api.Models.DTOs.Household;

public class HouseholdDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Guid CreatedByUserId { get; set; }
    public required string CreatedByName { get; set; }
    public int MemberCount { get; set; }
    public required string UserRole { get; set; }
}
