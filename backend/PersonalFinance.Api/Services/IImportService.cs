using PersonalFinance.Api.Models.DTOs.Import;

namespace PersonalFinance.Api.Services;

public interface IImportService
{
    /// <summary>
    /// Upload and preview a file
    /// </summary>
    Task<ImportPreviewDto> UploadAndPreviewAsync(
        Stream fileStream,
        string fileName,
        Guid householdId,
        Guid userId,
        ImportConfigurationDto? configuration = null);

    /// <summary>
    /// Commit imported transactions to database
    /// </summary>
    Task<ImportBatchDto> CommitImportAsync(
        CommitImportDto commitDto,
        Guid householdId,
        Guid userId,
        string fileName);

    /// <summary>
    /// Get import history for a household
    /// </summary>
    Task<List<ImportBatchDto>> GetImportHistoryAsync(Guid householdId, Guid userId);

    /// <summary>
    /// Get import batch details
    /// </summary>
    Task<ImportBatchDto> GetImportBatchAsync(Guid batchId, Guid userId);

    /// <summary>
    /// Delete an import batch (and optionally its transactions)
    /// </summary>
    Task DeleteImportBatchAsync(Guid batchId, Guid userId, bool deleteTransactions = false);

    /// <summary>
    /// Detect duplicate transactions
    /// </summary>
    Task<List<Guid>> DetectDuplicatesAsync(
        Guid accountId,
        List<ImportTransactionDto> transactions);
}
