using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinance.Api.Models.DTOs.Import;
using PersonalFinance.Api.Services;
using System.Security.Claims;

namespace PersonalFinance.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class ImportController : ControllerBase
{
    private readonly IImportService _importService;
    private readonly ILogger<ImportController> _logger;
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

    public ImportController(IImportService importService, ILogger<ImportController> logger)
    {
        _importService = importService;
        _logger = logger;
    }

    /// <summary>
    /// Upload and preview a file
    /// </summary>
    [HttpPost("preview")]
    [RequestSizeLimit(MaxFileSizeBytes)]
    public async Task<ActionResult<ImportPreviewDto>> PreviewImport(
        [FromForm] IFormFile file,
        [FromQuery] Guid householdId,
        [FromQuery] bool hasHeaderRow = true)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "No file uploaded" });
            }

            var userId = GetUserId();

            // Create configuration
            var configuration = new ImportConfigurationDto
            {
                HasHeaderRow = hasHeaderRow,
                AutoDetectType = true,
                SkipDuplicates = true
            };

            using var stream = file.OpenReadStream();
            var preview = await _importService.UploadAndPreviewAsync(
                stream,
                file.FileName,
                householdId,
                userId,
                configuration);

            return Ok(preview);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error previewing import file");
            return StatusCode(500, new { message = "An error occurred while previewing the file" });
        }
    }

    /// <summary>
    /// Commit imported transactions
    /// </summary>
    [HttpPost("commit")]
    public async Task<ActionResult<ImportBatchDto>> CommitImport(
        [FromBody] CommitImportDto commitDto,
        [FromQuery] Guid householdId,
        [FromQuery] string fileName)
    {
        try
        {
            var userId = GetUserId();

            var batch = await _importService.CommitImportAsync(commitDto, householdId, userId, fileName);

            return Ok(batch);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error committing import");
            return StatusCode(500, new { message = "An error occurred while committing the import" });
        }
    }

    /// <summary>
    /// Get import history for a household
    /// </summary>
    [HttpGet("history")]
    public async Task<ActionResult<List<ImportBatchDto>>> GetImportHistory([FromQuery] Guid householdId)
    {
        try
        {
            var userId = GetUserId();

            var history = await _importService.GetImportHistoryAsync(householdId, userId);

            return Ok(history);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting import history for household {HouseholdId}", householdId);
            return StatusCode(500, new { message = "An error occurred while retrieving import history" });
        }
    }

    /// <summary>
    /// Get import batch details
    /// </summary>
    [HttpGet("{batchId}")]
    public async Task<ActionResult<ImportBatchDto>> GetImportBatch(Guid batchId)
    {
        try
        {
            var userId = GetUserId();

            var batch = await _importService.GetImportBatchAsync(batchId, userId);

            return Ok(batch);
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
            _logger.LogError(ex, "Error getting import batch {BatchId}", batchId);
            return StatusCode(500, new { message = "An error occurred while retrieving the import batch" });
        }
    }

    /// <summary>
    /// Delete an import batch
    /// </summary>
    [HttpDelete("{batchId}")]
    public async Task<ActionResult> DeleteImportBatch(
        Guid batchId,
        [FromQuery] bool deleteTransactions = false)
    {
        try
        {
            var userId = GetUserId();

            await _importService.DeleteImportBatchAsync(batchId, userId, deleteTransactions);

            return Ok(new { message = "Import batch deleted successfully" });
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
            _logger.LogError(ex, "Error deleting import batch {BatchId}", batchId);
            return StatusCode(500, new { message = "An error occurred while deleting the import batch" });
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
