using Microsoft.EntityFrameworkCore;
using PersonalFinance.Api.Data;
using PersonalFinance.Api.Models.DTOs.Import;
using PersonalFinance.Api.Models.Entities;
using System.Text.Json;

namespace PersonalFinance.Api.Services;

public class ImportService : IImportService
{
    private readonly ApplicationDbContext _context;
    private readonly IFileParserService _fileParserService;
    private readonly ILogger<ImportService> _logger;

    public ImportService(
        ApplicationDbContext context,
        IFileParserService fileParserService,
        ILogger<ImportService> logger)
    {
        _context = context;
        _fileParserService = fileParserService;
        _logger = logger;
    }

    public async Task<ImportPreviewDto> UploadAndPreviewAsync(
        Stream fileStream,
        string fileName,
        Guid householdId,
        Guid userId,
        ImportConfigurationDto? configuration = null)
    {
        // Verify user has access to household
        var hasAccess = await _context.HouseholdMembers
            .AnyAsync(hm => hm.HouseholdId == householdId && hm.UserId == userId);

        if (!hasAccess)
        {
            throw new UnauthorizedAccessException("User does not have access to this household");
        }

        // Detect file format
        var fileFormat = _fileParserService.DetectFileFormat(fileName, fileStream);
        if (fileFormat == null)
        {
            throw new InvalidOperationException($"Unable to detect file format for: {fileName}");
        }

        // Reset stream position
        fileStream.Position = 0;

        // Validate file
        var (isValid, errors) = _fileParserService.ValidateFile(fileStream, fileName, fileStream.Length);
        if (!isValid)
        {
            throw new InvalidOperationException($"File validation failed: {string.Join(", ", errors)}");
        }

        // Reset stream position
        fileStream.Position = 0;

        // Parse file
        var preview = await _fileParserService.ParseFileAsync(fileStream, fileName, fileFormat.Value, configuration);

        return preview;
    }

    public async Task<ImportBatchDto> CommitImportAsync(
        CommitImportDto commitDto,
        Guid householdId,
        Guid userId,
        string fileName)
    {
        // Verify account belongs to household
        var account = await _context.Accounts
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.Id == commitDto.AccountId && a.HouseholdId == householdId);

        if (account == null)
        {
            throw new InvalidOperationException("Account not found or does not belong to household");
        }

        // Verify user has access
        var membership = await _context.HouseholdMembers
            .FirstOrDefaultAsync(hm => hm.HouseholdId == householdId && hm.UserId == userId);

        if (membership == null)
        {
            throw new UnauthorizedAccessException("User does not have access to this household");
        }

        if (membership.Role == HouseholdRole.Viewer)
        {
            throw new UnauthorizedAccessException("Viewers cannot import transactions");
        }

        // Detect duplicates
        var duplicateIds = await DetectDuplicatesAsync(commitDto.AccountId, commitDto.Transactions);

        // Create import batch
        var importBatch = new ImportBatch
        {
            Id = Guid.NewGuid(),
            HouseholdId = householdId,
            AccountId = commitDto.AccountId,
            FileName = fileName,
            FileFormat = FileFormat.CSV, // TODO: Detect from filename
            RowsProcessed = commitDto.Transactions.Count,
            RowsImported = 0,
            RowsFailed = 0,
            Status = ImportStatus.Processing,
            ImportedAt = DateTime.UtcNow,
            ImportedByUserId = userId
        };

        _context.ImportBatches.Add(importBatch);

        var errors = new List<string>();
        var importedCount = 0;
        var failedCount = 0;

        try
        {
            // Import transactions
            foreach (var txnDto in commitDto.Transactions)
            {
                try
                {
                    // Check if duplicate
                    var isDuplicate = duplicateIds.Contains(Guid.Empty); // Placeholder for now

                    if (!isDuplicate)
                    {
                        var transaction = new Transaction
                        {
                            Id = Guid.NewGuid(),
                            AccountId = commitDto.AccountId,
                            TransactionDate = txnDto.TransactionDate,
                            Amount = txnDto.Amount,
                            Description = txnDto.Description,
                            PayeePayor = txnDto.PayeePayor,
                            Type = txnDto.Type,
                            Status = TransactionStatus.Posted,
                            ImportBatchId = importBatch.Id,
                            CreatedAt = DateTime.UtcNow,
                            CreatedByUserId = userId
                        };

                        _context.Transactions.Add(transaction);

                        // Update account balance
                        account.CurrentBalance += txnDto.Amount;
                        account.AvailableBalance += txnDto.Amount;

                        importedCount++;
                    }
                }
                catch (Exception ex)
                {
                    failedCount++;
                    errors.Add($"Transaction '{txnDto.Description}': {ex.Message}");
                    _logger.LogError(ex, "Failed to import transaction: {Description}", txnDto.Description);
                }
            }

            // Update account
            account.UpdatedAt = DateTime.UtcNow;

            // Update import batch
            importBatch.RowsImported = importedCount;
            importBatch.RowsFailed = failedCount;
            importBatch.Status = failedCount == 0 ? ImportStatus.Completed : ImportStatus.Completed;
            importBatch.ErrorLog = errors.Any() ? JsonSerializer.Serialize(errors) : null;

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Import completed: {Imported} imported, {Failed} failed for batch {BatchId}",
                importedCount, failedCount, importBatch.Id);

            return new ImportBatchDto
            {
                Id = importBatch.Id,
                HouseholdId = importBatch.HouseholdId,
                AccountId = importBatch.AccountId,
                FileName = importBatch.FileName,
                FileFormat = importBatch.FileFormat,
                RowsProcessed = importBatch.RowsProcessed,
                RowsImported = importBatch.RowsImported,
                RowsFailed = importBatch.RowsFailed,
                Status = importBatch.Status,
                ImportedAt = importBatch.ImportedAt,
                ImportedByUserId = importBatch.ImportedByUserId,
                Errors = errors
            };
        }
        catch (Exception ex)
        {
            importBatch.Status = ImportStatus.Failed;
            importBatch.ErrorLog = JsonSerializer.Serialize(new[] { ex.Message });
            await _context.SaveChangesAsync();

            _logger.LogError(ex, "Import batch {BatchId} failed", importBatch.Id);
            throw;
        }
    }

    public async Task<List<ImportBatchDto>> GetImportHistoryAsync(Guid householdId, Guid userId)
    {
        // Verify user has access
        var hasAccess = await _context.HouseholdMembers
            .AnyAsync(hm => hm.HouseholdId == householdId && hm.UserId == userId);

        if (!hasAccess)
        {
            throw new UnauthorizedAccessException("User does not have access to this household");
        }

        var batches = await _context.ImportBatches
            .Where(ib => ib.HouseholdId == householdId)
            .OrderByDescending(ib => ib.ImportedAt)
            .Select(ib => new ImportBatchDto
            {
                Id = ib.Id,
                HouseholdId = ib.HouseholdId,
                AccountId = ib.AccountId,
                FileName = ib.FileName,
                FileFormat = ib.FileFormat,
                RowsProcessed = ib.RowsProcessed,
                RowsImported = ib.RowsImported,
                RowsFailed = ib.RowsFailed,
                Status = ib.Status,
                ImportedAt = ib.ImportedAt,
                ImportedByUserId = ib.ImportedByUserId
            })
            .ToListAsync();

        return batches;
    }

    public async Task<ImportBatchDto> GetImportBatchAsync(Guid batchId, Guid userId)
    {
        var batch = await _context.ImportBatches
            .FirstOrDefaultAsync(ib => ib.Id == batchId);

        if (batch == null)
        {
            throw new InvalidOperationException("Import batch not found");
        }

        // Verify user has access
        var hasAccess = await _context.HouseholdMembers
            .AnyAsync(hm => hm.HouseholdId == batch.HouseholdId && hm.UserId == userId);

        if (!hasAccess)
        {
            throw new UnauthorizedAccessException("User does not have access to this import batch");
        }

        var errors = string.IsNullOrEmpty(batch.ErrorLog)
            ? new List<string>()
            : JsonSerializer.Deserialize<List<string>>(batch.ErrorLog) ?? new List<string>();

        return new ImportBatchDto
        {
            Id = batch.Id,
            HouseholdId = batch.HouseholdId,
            AccountId = batch.AccountId,
            FileName = batch.FileName,
            FileFormat = batch.FileFormat,
            RowsProcessed = batch.RowsProcessed,
            RowsImported = batch.RowsImported,
            RowsFailed = batch.RowsFailed,
            Status = batch.Status,
            ImportedAt = batch.ImportedAt,
            ImportedByUserId = batch.ImportedByUserId,
            Errors = errors
        };
    }

    public async Task DeleteImportBatchAsync(Guid batchId, Guid userId, bool deleteTransactions = false)
    {
        var batch = await _context.ImportBatches
            .Include(ib => ib.ImportedTransactions)
            .FirstOrDefaultAsync(ib => ib.Id == batchId);

        if (batch == null)
        {
            throw new InvalidOperationException("Import batch not found");
        }

        // Verify user has access and appropriate role
        var membership = await _context.HouseholdMembers
            .FirstOrDefaultAsync(hm => hm.HouseholdId == batch.HouseholdId && hm.UserId == userId);

        if (membership == null)
        {
            throw new UnauthorizedAccessException("User does not have access to this import batch");
        }

        if (membership.Role == HouseholdRole.Viewer || membership.Role == HouseholdRole.Member)
        {
            throw new UnauthorizedAccessException("Only Owners and Admins can delete import batches");
        }

        if (deleteTransactions)
        {
            // Delete all transactions from this batch
            _context.Transactions.RemoveRange(batch.ImportedTransactions);
        }
        else
        {
            // Just unlink transactions from batch
            foreach (var transaction in batch.ImportedTransactions)
            {
                transaction.ImportBatchId = null;
            }
        }

        _context.ImportBatches.Remove(batch);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted import batch {BatchId}, deleteTransactions: {DeleteTxns}",
            batchId, deleteTransactions);
    }

    public async Task<List<Guid>> DetectDuplicatesAsync(
        Guid accountId,
        List<ImportTransactionDto> transactions)
    {
        var duplicates = new List<Guid>();

        // Get existing transactions for this account
        var existingTransactions = await _context.Transactions
            .Where(t => t.AccountId == accountId && t.Status == TransactionStatus.Posted)
            .Select(t => new
            {
                t.Id,
                t.TransactionDate,
                t.Amount,
                t.Description
            })
            .ToListAsync();

        // Check for duplicates (same date, amount, and similar description)
        foreach (var txn in transactions)
        {
            var isDuplicate = existingTransactions.Any(et =>
                et.TransactionDate.Date == txn.TransactionDate.Date &&
                et.Amount == txn.Amount &&
                (et.Description ?? "").Equals(txn.Description, StringComparison.OrdinalIgnoreCase));

            if (isDuplicate)
            {
                // For now, we return empty GUIDs to indicate duplicates
                // In a real implementation, we'd return the actual IDs
                duplicates.Add(Guid.Empty);
            }
        }

        return duplicates;
    }
}
