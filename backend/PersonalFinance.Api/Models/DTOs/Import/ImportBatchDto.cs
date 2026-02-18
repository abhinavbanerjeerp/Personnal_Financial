using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Models.DTOs.Import;

public class ImportBatchDto
{
    public Guid Id { get; set; }
    public Guid HouseholdId { get; set; }
    public Guid? AccountId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public FileFormat FileFormat { get; set; }
    public int RowsProcessed { get; set; }
    public int RowsImported { get; set; }
    public int RowsFailed { get; set; }
    public ImportStatus Status { get; set; }
    public DateTime ImportedAt { get; set; }
    public Guid ImportedByUserId { get; set; }
    public List<string>? Errors { get; set; }
}

public class CreateImportBatchDto
{
    public Guid? AccountId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public FileFormat FileFormat { get; set; }
}

public class ImportPreviewDto
{
    public List<ImportTransactionPreviewDto> Transactions { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public List<string> Errors { get; set; } = new();
    public int TotalRows { get; set; }
    public int ValidRows { get; set; }
    public int InvalidRows { get; set; }
    public List<string> DetectedColumns { get; set; } = new();
}

public class ImportTransactionPreviewDto
{
    public int RowNumber { get; set; }
    public DateTime? TransactionDate { get; set; }
    public decimal? Amount { get; set; }
    public string? Description { get; set; }
    public string? PayeePayor { get; set; }
    public string? Category { get; set; }
    public TransactionType? Type { get; set; }
    public bool IsValid { get; set; }
    public List<string> ValidationErrors { get; set; } = new();
    public bool IsDuplicate { get; set; }
}

public class CommitImportDto
{
    public Guid AccountId { get; set; }
    public List<ImportTransactionDto> Transactions { get; set; } = new();
}

public class ImportTransactionDto
{
    public DateTime TransactionDate { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? PayeePayor { get; set; }
    public string? Category { get; set; }
    public TransactionType Type { get; set; }
}

public class ColumnMappingDto
{
    public string SourceColumn { get; set; } = string.Empty;
    public string TargetField { get; set; } = string.Empty;
}

public class ImportConfigurationDto
{
    public List<ColumnMappingDto> ColumnMappings { get; set; } = new();
    public string? DateFormat { get; set; }
    public bool HasHeaderRow { get; set; } = true;
    public bool AutoDetectType { get; set; } = true;
    public bool SkipDuplicates { get; set; } = true;
}
