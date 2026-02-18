namespace PersonalFinance.Api.Models.Entities;

public class ImportBatch
{
    public Guid Id { get; set; }
    public Guid HouseholdId { get; set; }
    public Guid? AccountId { get; set; }
    public required string FileName { get; set; }
    public FileFormat FileFormat { get; set; }
    public int RowsProcessed { get; set; }
    public int RowsImported { get; set; }
    public int RowsFailed { get; set; }
    public ImportStatus Status { get; set; }
    public DateTime ImportedAt { get; set; }
    public Guid ImportedByUserId { get; set; }
    public string? ErrorLog { get; set; } // JSON

    // Navigation properties
    public Household Household { get; set; } = null!;
    public Account? Account { get; set; }
    public User ImportedBy { get; set; } = null!;
    public ICollection<Transaction> ImportedTransactions { get; set; } = new List<Transaction>();
}
