namespace PersonalFinance.Api.Models.Entities;

public enum AccountType
{
    Checking,
    Savings,
    CreditCard,
    Loan,
    Investment
}

public enum TransactionType
{
    Debit,
    Credit,
    Transfer
}

public enum TransactionStatus
{
    Pending,
    Posted,
    Reconciled
}

public enum HouseholdRole
{
    Owner,
    Admin,
    Member,
    Viewer
}

public enum CategoryType
{
    Income,
    Expense,
    Transfer
}

public enum FileFormat
{
    CSV,
    OFX,
    Excel
}

public enum ImportStatus
{
    Processing,
    Completed,
    Failed
}

public enum PaymentFrequency
{
    Monthly,
    BiWeekly,
    Weekly,
    Quarterly,
    Yearly
}
