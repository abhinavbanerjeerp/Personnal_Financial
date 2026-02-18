using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PersonalFinance.Api.Data;
using PersonalFinance.Api.Models.DTOs.Household;
using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Services;

public class HouseholdService : IHouseholdService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<User> _userManager;
    private readonly ILogger<HouseholdService> _logger;

    public HouseholdService(
        ApplicationDbContext context,
        UserManager<User> userManager,
        ILogger<HouseholdService> logger)
    {
        _context = context;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<List<HouseholdDto>> GetUserHouseholdsAsync(Guid userId)
    {
        var households = await _context.HouseholdMembers
            .Where(hm => hm.UserId == userId)
            .Include(hm => hm.Household)
                .ThenInclude(h => h.CreatedBy)
            .Include(hm => hm.Household)
                .ThenInclude(h => h.Members)
            .Select(hm => new HouseholdDto
            {
                Id = hm.Household.Id,
                Name = hm.Household.Name,
                CreatedAt = hm.Household.CreatedAt,
                UpdatedAt = hm.Household.UpdatedAt,
                CreatedByUserId = hm.Household.CreatedByUserId,
                CreatedByName = $"{hm.Household.CreatedBy.FirstName} {hm.Household.CreatedBy.LastName}",
                MemberCount = hm.Household.Members.Count,
                UserRole = hm.Role.ToString()
            })
            .ToListAsync();

        return households;
    }

    public async Task<HouseholdDetailDto> GetHouseholdByIdAsync(Guid householdId, Guid userId)
    {
        if (!await CanUserAccessHouseholdAsync(householdId, userId))
        {
            throw new UnauthorizedAccessException("You do not have access to this household");
        }

        var household = await _context.Households
            .Include(h => h.CreatedBy)
            .Include(h => h.Members)
                .ThenInclude(m => m.User)
            .Include(h => h.Members)
                .ThenInclude(m => m.InvitedBy)
            .FirstOrDefaultAsync(h => h.Id == householdId);

        if (household == null)
        {
            throw new InvalidOperationException("Household not found");
        }

        var userRole = await GetUserRoleInHouseholdAsync(householdId, userId);

        return new HouseholdDetailDto
        {
            Id = household.Id,
            Name = household.Name,
            CreatedAt = household.CreatedAt,
            UpdatedAt = household.UpdatedAt,
            CreatedByUserId = household.CreatedByUserId,
            CreatedByName = $"{household.CreatedBy.FirstName} {household.CreatedBy.LastName}",
            UserRole = userRole?.ToString() ?? "None",
            Members = household.Members.Select(m => new HouseholdMemberDto
            {
                Id = m.Id,
                UserId = m.UserId,
                Email = m.User.Email ?? "",
                FirstName = m.User.FirstName,
                LastName = m.User.LastName,
                FullName = $"{m.User.FirstName} {m.User.LastName}",
                Role = m.Role,
                JoinedAt = m.JoinedAt,
                InvitedByUserId = m.InvitedByUserId,
                InvitedByName = m.InvitedBy != null ? $"{m.InvitedBy.FirstName} {m.InvitedBy.LastName}" : null
            }).ToList()
        };
    }

    public async Task<HouseholdDto> CreateHouseholdAsync(CreateHouseholdDto createDto, Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            throw new InvalidOperationException("User not found");
        }

        var household = new Household
        {
            Name = createDto.Name,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedByUserId = userId
        };

        _context.Households.Add(household);

        // Add creator as Owner
        var householdMember = new HouseholdMember
        {
            HouseholdId = household.Id,
            UserId = userId,
            Role = HouseholdRole.Owner,
            JoinedAt = DateTime.UtcNow
        };

        _context.HouseholdMembers.Add(householdMember);
        await _context.SaveChangesAsync();

        return new HouseholdDto
        {
            Id = household.Id,
            Name = household.Name,
            CreatedAt = household.CreatedAt,
            UpdatedAt = household.UpdatedAt,
            CreatedByUserId = household.CreatedByUserId,
            CreatedByName = $"{user.FirstName} {user.LastName}",
            MemberCount = 1,
            UserRole = HouseholdRole.Owner.ToString()
        };
    }

    public async Task<HouseholdDto> UpdateHouseholdAsync(Guid householdId, UpdateHouseholdDto updateDto, Guid userId)
    {
        if (!await CanUserModifyHouseholdAsync(householdId, userId))
        {
            throw new UnauthorizedAccessException("You do not have permission to modify this household");
        }

        var household = await _context.Households
            .Include(h => h.CreatedBy)
            .Include(h => h.Members)
            .FirstOrDefaultAsync(h => h.Id == householdId);

        if (household == null)
        {
            throw new InvalidOperationException("Household not found");
        }

        household.Name = updateDto.Name;
        household.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var userRole = await GetUserRoleInHouseholdAsync(householdId, userId);

        return new HouseholdDto
        {
            Id = household.Id,
            Name = household.Name,
            CreatedAt = household.CreatedAt,
            UpdatedAt = household.UpdatedAt,
            CreatedByUserId = household.CreatedByUserId,
            CreatedByName = $"{household.CreatedBy.FirstName} {household.CreatedBy.LastName}",
            MemberCount = household.Members.Count,
            UserRole = userRole?.ToString() ?? "None"
        };
    }

    public async Task DeleteHouseholdAsync(Guid householdId, Guid userId)
    {
        var userRole = await GetUserRoleInHouseholdAsync(householdId, userId);
        if (userRole != HouseholdRole.Owner)
        {
            throw new UnauthorizedAccessException("Only the household owner can delete the household");
        }

        var household = await _context.Households
            .FirstOrDefaultAsync(h => h.Id == householdId);

        if (household == null)
        {
            throw new InvalidOperationException("Household not found");
        }

        _context.Households.Remove(household);
        await _context.SaveChangesAsync();
    }

    public async Task<List<HouseholdMemberDto>> GetHouseholdMembersAsync(Guid householdId, Guid userId)
    {
        if (!await CanUserAccessHouseholdAsync(householdId, userId))
        {
            throw new UnauthorizedAccessException("You do not have access to this household");
        }

        var members = await _context.HouseholdMembers
            .Where(hm => hm.HouseholdId == householdId)
            .Include(hm => hm.User)
            .Include(hm => hm.InvitedBy)
            .Select(hm => new HouseholdMemberDto
            {
                Id = hm.Id,
                UserId = hm.UserId,
                Email = hm.User.Email ?? "",
                FirstName = hm.User.FirstName,
                LastName = hm.User.LastName,
                FullName = $"{hm.User.FirstName} {hm.User.LastName}",
                Role = hm.Role,
                JoinedAt = hm.JoinedAt,
                InvitedByUserId = hm.InvitedByUserId,
                InvitedByName = hm.InvitedBy != null ? $"{hm.InvitedBy.FirstName} {hm.InvitedBy.LastName}" : null
            })
            .ToListAsync();

        return members;
    }

    public async Task<HouseholdMemberDto> AddHouseholdMemberAsync(Guid householdId, AddHouseholdMemberDto addMemberDto, Guid userId)
    {
        if (!await CanUserModifyHouseholdAsync(householdId, userId))
        {
            throw new UnauthorizedAccessException("You do not have permission to add members to this household");
        }

        var newUser = await _userManager.FindByEmailAsync(addMemberDto.Email);
        if (newUser == null)
        {
            throw new InvalidOperationException($"User with email {addMemberDto.Email} not found");
        }

        // Check if user is already a member
        var existingMember = await _context.HouseholdMembers
            .FirstOrDefaultAsync(hm => hm.HouseholdId == householdId && hm.UserId == newUser.Id);

        if (existingMember != null)
        {
            throw new InvalidOperationException("User is already a member of this household");
        }

        var householdMember = new HouseholdMember
        {
            HouseholdId = householdId,
            UserId = newUser.Id,
            Role = addMemberDto.Role,
            JoinedAt = DateTime.UtcNow,
            InvitedByUserId = userId
        };

        _context.HouseholdMembers.Add(householdMember);
        await _context.SaveChangesAsync();

        var invitedBy = await _userManager.FindByIdAsync(userId.ToString());

        return new HouseholdMemberDto
        {
            Id = householdMember.Id,
            UserId = newUser.Id,
            Email = newUser.Email ?? "",
            FirstName = newUser.FirstName,
            LastName = newUser.LastName,
            FullName = $"{newUser.FirstName} {newUser.LastName}",
            Role = householdMember.Role,
            JoinedAt = householdMember.JoinedAt,
            InvitedByUserId = userId,
            InvitedByName = invitedBy != null ? $"{invitedBy.FirstName} {invitedBy.LastName}" : null
        };
    }

    public async Task<HouseholdMemberDto> UpdateMemberRoleAsync(Guid householdId, Guid memberId, UpdateMemberRoleDto updateRoleDto, Guid userId)
    {
        var userRole = await GetUserRoleInHouseholdAsync(householdId, userId);
        if (userRole != HouseholdRole.Owner && userRole != HouseholdRole.Admin)
        {
            throw new UnauthorizedAccessException("Only owners and admins can update member roles");
        }

        var member = await _context.HouseholdMembers
            .Include(hm => hm.User)
            .Include(hm => hm.InvitedBy)
            .FirstOrDefaultAsync(hm => hm.Id == memberId && hm.HouseholdId == householdId);

        if (member == null)
        {
            throw new InvalidOperationException("Household member not found");
        }

        // Cannot change owner role
        if (member.Role == HouseholdRole.Owner && updateRoleDto.Role != HouseholdRole.Owner)
        {
            throw new InvalidOperationException("Cannot change the owner's role");
        }

        // Only owner can assign owner role
        if (updateRoleDto.Role == HouseholdRole.Owner && userRole != HouseholdRole.Owner)
        {
            throw new UnauthorizedAccessException("Only the owner can assign the owner role");
        }

        member.Role = updateRoleDto.Role;
        await _context.SaveChangesAsync();

        return new HouseholdMemberDto
        {
            Id = member.Id,
            UserId = member.UserId,
            Email = member.User.Email ?? "",
            FirstName = member.User.FirstName,
            LastName = member.User.LastName,
            FullName = $"{member.User.FirstName} {member.User.LastName}",
            Role = member.Role,
            JoinedAt = member.JoinedAt,
            InvitedByUserId = member.InvitedByUserId,
            InvitedByName = member.InvitedBy != null ? $"{member.InvitedBy.FirstName} {member.InvitedBy.LastName}" : null
        };
    }

    public async Task RemoveHouseholdMemberAsync(Guid householdId, Guid memberId, Guid userId)
    {
        var userRole = await GetUserRoleInHouseholdAsync(householdId, userId);
        if (userRole != HouseholdRole.Owner && userRole != HouseholdRole.Admin)
        {
            throw new UnauthorizedAccessException("Only owners and admins can remove members");
        }

        var member = await _context.HouseholdMembers
            .FirstOrDefaultAsync(hm => hm.Id == memberId && hm.HouseholdId == householdId);

        if (member == null)
        {
            throw new InvalidOperationException("Household member not found");
        }

        // Cannot remove the owner
        if (member.Role == HouseholdRole.Owner)
        {
            throw new InvalidOperationException("Cannot remove the household owner");
        }

        // Admins can only remove members, not other admins (unless they're the owner)
        if (userRole == HouseholdRole.Admin && member.Role == HouseholdRole.Admin)
        {
            throw new UnauthorizedAccessException("Admins cannot remove other admins");
        }

        _context.HouseholdMembers.Remove(member);
        await _context.SaveChangesAsync();
    }

    public async Task<HouseholdRole?> GetUserRoleInHouseholdAsync(Guid householdId, Guid userId)
    {
        var member = await _context.HouseholdMembers
            .FirstOrDefaultAsync(hm => hm.HouseholdId == householdId && hm.UserId == userId);

        return member?.Role;
    }

    public async Task<bool> CanUserAccessHouseholdAsync(Guid householdId, Guid userId)
    {
        return await _context.HouseholdMembers
            .AnyAsync(hm => hm.HouseholdId == householdId && hm.UserId == userId);
    }

    public async Task<bool> CanUserModifyHouseholdAsync(Guid householdId, Guid userId)
    {
        var role = await GetUserRoleInHouseholdAsync(householdId, userId);
        return role == HouseholdRole.Owner || role == HouseholdRole.Admin;
    }
}
