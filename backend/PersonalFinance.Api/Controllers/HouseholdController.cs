using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinance.Api.Models.DTOs.Household;
using PersonalFinance.Api.Services;
using System.Security.Claims;

namespace PersonalFinance.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class HouseholdController : ControllerBase
{
    private readonly IHouseholdService _householdService;
    private readonly ILogger<HouseholdController> _logger;

    public HouseholdController(IHouseholdService householdService, ILogger<HouseholdController> logger)
    {
        _householdService = householdService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<HouseholdDto>>> GetUserHouseholds()
    {
        try
        {
            var userId = GetUserId();
            var households = await _householdService.GetUserHouseholdsAsync(userId);
            return Ok(households);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user households");
            return StatusCode(500, new { message = "An error occurred while retrieving households" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HouseholdDetailDto>> GetHouseholdById(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var household = await _householdService.GetHouseholdByIdAsync(id, userId);
            return Ok(household);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting household {HouseholdId}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving household" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<HouseholdDto>> CreateHousehold([FromBody] CreateHouseholdDto createDto)
    {
        try
        {
            var userId = GetUserId();
            var household = await _householdService.CreateHouseholdAsync(createDto, userId);
            return CreatedAtAction(nameof(GetHouseholdById), new { id = household.Id }, household);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating household");
            return StatusCode(500, new { message = "An error occurred while creating household" });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<HouseholdDto>> UpdateHousehold(Guid id, [FromBody] UpdateHouseholdDto updateDto)
    {
        try
        {
            var userId = GetUserId();
            var household = await _householdService.UpdateHouseholdAsync(id, updateDto, userId);
            return Ok(household);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating household {HouseholdId}", id);
            return StatusCode(500, new { message = "An error occurred while updating household" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHousehold(Guid id)
    {
        try
        {
            var userId = GetUserId();
            await _householdService.DeleteHouseholdAsync(id, userId);
            return Ok(new { message = "Household deleted successfully" });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting household {HouseholdId}", id);
            return StatusCode(500, new { message = "An error occurred while deleting household" });
        }
    }

    [HttpGet("{id}/members")]
    public async Task<ActionResult<List<HouseholdMemberDto>>> GetHouseholdMembers(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var members = await _householdService.GetHouseholdMembersAsync(id, userId);
            return Ok(members);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting household members for {HouseholdId}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving members" });
        }
    }

    [HttpPost("{id}/members")]
    public async Task<ActionResult<HouseholdMemberDto>> AddHouseholdMember(Guid id, [FromBody] AddHouseholdMemberDto addMemberDto)
    {
        try
        {
            var userId = GetUserId();
            var member = await _householdService.AddHouseholdMemberAsync(id, addMemberDto, userId);
            return CreatedAtAction(nameof(GetHouseholdMembers), new { id }, member);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding member to household {HouseholdId}", id);
            return StatusCode(500, new { message = "An error occurred while adding member" });
        }
    }

    [HttpPut("{id}/members/{memberId}")]
    public async Task<ActionResult<HouseholdMemberDto>> UpdateMemberRole(Guid id, Guid memberId, [FromBody] UpdateMemberRoleDto updateRoleDto)
    {
        try
        {
            var userId = GetUserId();
            var member = await _householdService.UpdateMemberRoleAsync(id, memberId, updateRoleDto, userId);
            return Ok(member);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating member role in household {HouseholdId}", id);
            return StatusCode(500, new { message = "An error occurred while updating member role" });
        }
    }

    [HttpDelete("{id}/members/{memberId}")]
    public async Task<IActionResult> RemoveHouseholdMember(Guid id, Guid memberId)
    {
        try
        {
            var userId = GetUserId();
            await _householdService.RemoveHouseholdMemberAsync(id, memberId, userId);
            return Ok(new { message = "Member removed successfully" });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing member from household {HouseholdId}", id);
            return StatusCode(500, new { message = "An error occurred while removing member" });
        }
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim))
        {
            throw new UnauthorizedAccessException("User ID not found in token");
        }
        return Guid.Parse(userIdClaim);
    }
}
