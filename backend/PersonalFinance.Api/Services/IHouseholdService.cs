using PersonalFinance.Api.Models.DTOs.Household;
using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Services;

public interface IHouseholdService
{
    Task<List<HouseholdDto>> GetUserHouseholdsAsync(Guid userId);
    Task<HouseholdDetailDto> GetHouseholdByIdAsync(Guid householdId, Guid userId);
    Task<HouseholdDto> CreateHouseholdAsync(CreateHouseholdDto createDto, Guid userId);
    Task<HouseholdDto> UpdateHouseholdAsync(Guid householdId, UpdateHouseholdDto updateDto, Guid userId);
    Task DeleteHouseholdAsync(Guid householdId, Guid userId);

    Task<List<HouseholdMemberDto>> GetHouseholdMembersAsync(Guid householdId, Guid userId);
    Task<HouseholdMemberDto> AddHouseholdMemberAsync(Guid householdId, AddHouseholdMemberDto addMemberDto, Guid userId);
    Task<HouseholdMemberDto> UpdateMemberRoleAsync(Guid householdId, Guid memberId, UpdateMemberRoleDto updateRoleDto, Guid userId);
    Task RemoveHouseholdMemberAsync(Guid householdId, Guid memberId, Guid userId);

    Task<HouseholdRole?> GetUserRoleInHouseholdAsync(Guid householdId, Guid userId);
    Task<bool> CanUserAccessHouseholdAsync(Guid householdId, Guid userId);
    Task<bool> CanUserModifyHouseholdAsync(Guid householdId, Guid userId);
}
