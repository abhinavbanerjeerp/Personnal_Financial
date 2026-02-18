using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Models.DTOs.Transaction;

public class TransactionFilterDto
{
    public Guid? AccountId { get; set; }
    public Guid? CategoryId { get; set; }
    public TransactionType? Type { get; set; }
    public TransactionStatus? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
    public string? SearchTerm { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public string SortBy { get; set; } = "TransactionDate";
    public bool SortDescending { get; set; } = true;
}
