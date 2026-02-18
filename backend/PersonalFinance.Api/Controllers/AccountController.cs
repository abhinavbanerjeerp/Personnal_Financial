using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinance.Api.Models.DTOs.Account;
using PersonalFinance.Api.Services;
using System.Security.Claims;

namespace PersonalFinance.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;
    private readonly ILogger<AccountController> _logger;

    public AccountController(IAccountService accountService, ILogger<AccountController> logger)
    {
        _accountService = accountService;
        _logger = logger;
    }

    /// <summary>
    /// Get all accounts across all user's households
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<AccountDto>>> GetUserAccounts()
    {
        try
        {
            var userId = GetUserId();
            var accounts = await _accountService.GetUserAccountsAsync(userId);
            return Ok(accounts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user accounts");
            return StatusCode(500, new { message = "An error occurred while retrieving accounts" });
        }
    }

    /// <summary>
    /// Get all accounts for a specific household
    /// </summary>
    [HttpGet("household/{householdId}")]
    public async Task<ActionResult<List<AccountDto>>> GetHouseholdAccounts(Guid householdId)
    {
        try
        {
            var userId = GetUserId();
            var accounts = await _accountService.GetHouseholdAccountsAsync(householdId, userId);
            return Ok(accounts);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting household accounts for household {HouseholdId}", householdId);
            return StatusCode(500, new { message = "An error occurred while retrieving accounts" });
        }
    }

    /// <summary>
    /// Get account by ID with detailed information
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<AccountDetailDto>> GetAccountById(Guid id)
    {
        try
        {
            var userId = GetUserId();
            var account = await _accountService.GetAccountByIdAsync(id, userId);
            return Ok(account);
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
            _logger.LogError(ex, "Error getting account {AccountId}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving account" });
        }
    }

    /// <summary>
    /// Create a new account in a household
    /// </summary>
    [HttpPost("household/{householdId}")]
    public async Task<ActionResult<AccountDto>> CreateAccount(Guid householdId, [FromBody] CreateAccountDto createDto)
    {
        try
        {
            var userId = GetUserId();
            var account = await _accountService.CreateAccountAsync(householdId, createDto, userId);
            return CreatedAtAction(nameof(GetAccountById), new { id = account.Id }, account);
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
            _logger.LogError(ex, "Error creating account");
            return StatusCode(500, new { message = "An error occurred while creating account" });
        }
    }

    /// <summary>
    /// Update an existing account
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<AccountDto>> UpdateAccount(Guid id, [FromBody] UpdateAccountDto updateDto)
    {
        try
        {
            var userId = GetUserId();
            var account = await _accountService.UpdateAccountAsync(id, updateDto, userId);
            return Ok(account);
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
            _logger.LogError(ex, "Error updating account {AccountId}", id);
            return StatusCode(500, new { message = "An error occurred while updating account" });
        }
    }

    /// <summary>
    /// Delete (archive) an account
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAccount(Guid id)
    {
        try
        {
            var userId = GetUserId();
            await _accountService.DeleteAccountAsync(id, userId);
            return Ok(new { message = "Account deleted successfully" });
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
            _logger.LogError(ex, "Error deleting account {AccountId}", id);
            return StatusCode(500, new { message = "An error occurred while deleting account" });
        }
    }

    /// <summary>
    /// Get account balance history
    /// </summary>
    [HttpGet("{id}/balance-history")]
    public async Task<ActionResult<List<BalanceSnapshotDto>>> GetAccountBalanceHistory(
        Guid id,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            var userId = GetUserId();
            var history = await _accountService.GetAccountBalanceHistoryAsync(id, userId, startDate, endDate);
            return Ok(history);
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
            _logger.LogError(ex, "Error getting balance history for account {AccountId}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving balance history" });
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
