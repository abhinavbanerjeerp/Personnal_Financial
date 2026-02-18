using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinance.Api.Models.DTOs.Account;
using PersonalFinance.Api.Services;
using System.Security.Claims;

namespace PersonalFinance.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class BalanceController : ControllerBase
{
    private readonly IBalanceService _balanceService;
    private readonly ILogger<BalanceController> _logger;

    public BalanceController(IBalanceService balanceService, ILogger<BalanceController> logger)
    {
        _balanceService = balanceService;
        _logger = logger;
    }

    /// <summary>
    /// Create a balance snapshot for an account
    /// </summary>
    [HttpPost("account/{accountId}/snapshot")]
    public async Task<ActionResult<BalanceSnapshotDto>> CreateBalanceSnapshot(Guid accountId)
    {
        try
        {
            var userId = GetUserId();
            var snapshot = await _balanceService.CreateBalanceSnapshotAsync(accountId, userId);
            return Ok(snapshot);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating balance snapshot for account {AccountId}", accountId);
            return StatusCode(500, new { message = "An error occurred while creating balance snapshot" });
        }
    }

    /// <summary>
    /// Get balance history for an account
    /// </summary>
    [HttpGet("account/{accountId}/history")]
    public async Task<ActionResult<List<BalanceSnapshotDto>>> GetBalanceHistory(
        Guid accountId,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            var userId = GetUserId();
            var history = await _balanceService.GetBalanceHistoryAsync(accountId, userId, startDate, endDate);
            return Ok(history);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting balance history for account {AccountId}", accountId);
            return StatusCode(500, new { message = "An error occurred while retrieving balance history" });
        }
    }

    /// <summary>
    /// Recalculate account balance from transactions
    /// </summary>
    [HttpPost("account/{accountId}/recalculate")]
    public async Task<ActionResult<object>> RecalculateAccountBalance(Guid accountId)
    {
        try
        {
            var userId = GetUserId();
            var newBalance = await _balanceService.RecalculateAccountBalanceAsync(accountId, userId);
            return Ok(new { accountId, newBalance, message = "Balance recalculated successfully" });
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
            _logger.LogError(ex, "Error recalculating balance for account {AccountId}", accountId);
            return StatusCode(500, new { message = "An error occurred while recalculating balance" });
        }
    }

    /// <summary>
    /// Verify account balance matches transaction sum
    /// </summary>
    [HttpGet("account/{accountId}/verify")]
    public async Task<ActionResult<BalanceVerificationDto>> VerifyAccountBalance(Guid accountId)
    {
        try
        {
            var userId = GetUserId();
            var verification = await _balanceService.VerifyAccountBalanceAsync(accountId, userId);
            return Ok(verification);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying balance for account {AccountId}", accountId);
            return StatusCode(500, new { message = "An error occurred while verifying balance" });
        }
    }

    /// <summary>
    /// Create daily balance snapshots for all household accounts
    /// </summary>
    [HttpPost("household/{householdId}/daily-snapshots")]
    public async Task<ActionResult> CreateDailySnapshots(Guid householdId)
    {
        try
        {
            var userId = GetUserId();
            await _balanceService.CreateDailySnapshotsAsync(householdId, userId);
            return Ok(new { message = "Daily snapshots created successfully" });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating daily snapshots for household {HouseholdId}", householdId);
            return StatusCode(500, new { message = "An error occurred while creating daily snapshots" });
        }
    }

    /// <summary>
    /// Get balance trend data for charts
    /// </summary>
    [HttpGet("account/{accountId}/trend")]
    public async Task<ActionResult<List<BalanceTrendDto>>> GetBalanceTrend(
        Guid accountId,
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] TrendInterval interval = TrendInterval.Daily)
    {
        try
        {
            var userId = GetUserId();
            var trend = await _balanceService.GetBalanceTrendAsync(accountId, userId, startDate, endDate, interval);
            return Ok(trend);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting balance trend for account {AccountId}", accountId);
            return StatusCode(500, new { message = "An error occurred while retrieving balance trend" });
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
