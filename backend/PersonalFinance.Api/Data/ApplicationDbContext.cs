using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Data;

public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets
    public DbSet<Household> Households { get; set; }
    public DbSet<HouseholdMember> HouseholdMembers { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<BalanceSnapshot> BalanceSnapshots { get; set; }
    public DbSet<Transfer> Transfers { get; set; }
    public DbSet<ImportBatch> ImportBatches { get; set; }
    public DbSet<Loan> Loans { get; set; }
    public DbSet<InvestmentHolding> InvestmentHoldings { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureUser(modelBuilder);
        ConfigureRefreshToken(modelBuilder);
        ConfigureHousehold(modelBuilder);
        ConfigureHouseholdMember(modelBuilder);
        ConfigureAccount(modelBuilder);
        ConfigureTransaction(modelBuilder);
        ConfigureCategory(modelBuilder);
        ConfigureBalanceSnapshot(modelBuilder);
        ConfigureTransfer(modelBuilder);
        ConfigureImportBatch(modelBuilder);
        ConfigureLoan(modelBuilder);
        ConfigureInvestmentHolding(modelBuilder);

        SeedData(modelBuilder);
    }

    private void ConfigureUser(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .IsRequired();

            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValue(true);
        });
    }

    private void ConfigureRefreshToken(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Token)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasIndex(e => e.Token)
                .IsUnique();

            entity.Property(e => e.ExpiresAt)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.CreatedByIp)
                .HasMaxLength(50);

            entity.Property(e => e.RevokedByIp)
                .HasMaxLength(50);

            entity.Property(e => e.ReplacedByToken)
                .HasMaxLength(500);

            entity.HasOne(e => e.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private void ConfigureHousehold(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Household>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .IsRequired();

            entity.HasOne(e => e.CreatedBy)
                .WithMany(u => u.CreatedHouseholds)
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private void ConfigureHouseholdMember(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HouseholdMember>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.HouseholdId);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => new { e.HouseholdId, e.UserId })
                .IsUnique();

            entity.Property(e => e.Role)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(e => e.JoinedAt)
                .IsRequired();

            entity.HasOne(e => e.Household)
                .WithMany(h => h.Members)
                .HasForeignKey(e => e.HouseholdId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.User)
                .WithMany(u => u.HouseholdMemberships)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.InvitedBy)
                .WithMany()
                .HasForeignKey(e => e.InvitedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    private void ConfigureAccount(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.HouseholdId, e.IsActive });

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.AccountNumber)
                .HasMaxLength(100); // Will be encrypted

            entity.Property(e => e.Institution)
                .HasMaxLength(200);

            entity.Property(e => e.AccountType)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(e => e.Currency)
                .IsRequired()
                .HasMaxLength(3)
                .HasDefaultValue("USD");

            entity.Property(e => e.CurrentBalance)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.AvailableBalance)
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.CreditLimit)
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.InterestRate)
                .HasColumnType("decimal(5,4)");

            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .IsRequired();

            entity.HasOne(e => e.Household)
                .WithMany(h => h.Accounts)
                .HasForeignKey(e => e.HouseholdId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private void ConfigureTransaction(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.AccountId, e.TransactionDate })
                .HasDatabaseName("IX_Transactions_Account_Date");

            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.ImportBatchId);

            entity.Property(e => e.TransactionDate)
                .IsRequired();

            entity.Property(e => e.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.PayeePayor)
                .HasMaxLength(200);

            entity.Property(e => e.Notes)
                .HasMaxLength(1000);

            entity.Property(e => e.Type)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(e => e.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasDefaultValue(TransactionStatus.Posted);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasOne(e => e.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(e => e.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Category)
                .WithMany(c => c.Transactions)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.ImportBatch)
                .WithMany(ib => ib.ImportedTransactions)
                .HasForeignKey(e => e.ImportBatchId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.CreatedBy)
                .WithMany()
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.UpdatedBy)
                .WithMany()
                .HasForeignKey(e => e.UpdatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    private void ConfigureCategory(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.HouseholdId, e.IsActive });

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Type)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(e => e.Icon)
                .HasMaxLength(50);

            entity.Property(e => e.Color)
                .HasMaxLength(7);

            entity.Property(e => e.IsSystem)
                .IsRequired()
                .HasDefaultValue(false);

            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasOne(e => e.Household)
                .WithMany(h => h.CustomCategories)
                .HasForeignKey(e => e.HouseholdId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(e => e.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private void ConfigureBalanceSnapshot(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BalanceSnapshot>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.AccountId, e.SnapshotDate })
                .HasDatabaseName("IX_BalanceSnapshots_Account_Date");

            entity.HasIndex(e => new { e.AccountId, e.SnapshotDate })
                .IsUnique();

            entity.Property(e => e.SnapshotDate)
                .IsRequired();

            entity.Property(e => e.Balance)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasOne(e => e.Account)
                .WithMany(a => a.BalanceSnapshots)
                .HasForeignKey(e => e.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private void ConfigureTransfer(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transfer>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.TransferDate)
                .IsRequired();

            entity.Property(e => e.Notes)
                .HasMaxLength(1000);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasOne(e => e.FromTransaction)
                .WithOne(t => t.TransferFrom)
                .HasForeignKey<Transfer>(e => e.FromTransactionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ToTransaction)
                .WithOne(t => t.TransferTo)
                .HasForeignKey<Transfer>(e => e.ToTransactionId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private void ConfigureImportBatch(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ImportBatch>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.HouseholdId);

            entity.Property(e => e.FileName)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.FileFormat)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(e => e.Status)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(e => e.ImportedAt)
                .IsRequired();

            entity.HasOne(e => e.Household)
                .WithMany(h => h.ImportBatches)
                .HasForeignKey(e => e.HouseholdId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Account)
                .WithMany()
                .HasForeignKey(e => e.AccountId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.ImportedBy)
                .WithMany()
                .HasForeignKey(e => e.ImportedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private void ConfigureLoan(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Loan>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.PrincipalAmount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.CurrentBalance)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.InterestRate)
                .IsRequired()
                .HasColumnType("decimal(5,4)");

            entity.Property(e => e.MinimumPayment)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.PaymentFrequency)
                .IsRequired()
                .HasConversion<string>();

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .IsRequired();

            entity.HasOne(e => e.Account)
                .WithOne(a => a.Loan)
                .HasForeignKey<Loan>(e => e.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private void ConfigureInvestmentHolding(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InvestmentHolding>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.AccountId);

            entity.Property(e => e.Symbol)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Quantity)
                .IsRequired()
                .HasColumnType("decimal(18,6)");

            entity.Property(e => e.CostBasis)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.CurrentPrice)
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.CurrentValue)
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .IsRequired();

            entity.HasOne(e => e.Account)
                .WithMany(a => a.InvestmentHoldings)
                .HasForeignKey(e => e.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed system categories with static GUIDs and timestamps
        var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var systemCategories = new List<Category>
        {
            // Income categories
            new Category { Id = new Guid("10000000-0000-0000-0000-000000000001"), Name = "Salary", Type = CategoryType.Income, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "💼", Color = "#4CAF50" },
            new Category { Id = new Guid("10000000-0000-0000-0000-000000000002"), Name = "Freelance", Type = CategoryType.Income, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "💻", Color = "#4CAF50" },
            new Category { Id = new Guid("10000000-0000-0000-0000-000000000003"), Name = "Investment Income", Type = CategoryType.Income, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "📈", Color = "#4CAF50" },
            new Category { Id = new Guid("10000000-0000-0000-0000-000000000004"), Name = "Other Income", Type = CategoryType.Income, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "💰", Color = "#4CAF50" },

            // Expense categories
            new Category { Id = new Guid("20000000-0000-0000-0000-000000000001"), Name = "Housing", Type = CategoryType.Expense, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "🏠", Color = "#F44336" },
            new Category { Id = new Guid("20000000-0000-0000-0000-000000000002"), Name = "Transportation", Type = CategoryType.Expense, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "🚗", Color = "#F44336" },
            new Category { Id = new Guid("20000000-0000-0000-0000-000000000003"), Name = "Food & Dining", Type = CategoryType.Expense, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "🍽️", Color = "#F44336" },
            new Category { Id = new Guid("20000000-0000-0000-0000-000000000004"), Name = "Groceries", Type = CategoryType.Expense, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "🛒", Color = "#F44336" },
            new Category { Id = new Guid("20000000-0000-0000-0000-000000000005"), Name = "Utilities", Type = CategoryType.Expense, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "💡", Color = "#F44336" },
            new Category { Id = new Guid("20000000-0000-0000-0000-000000000006"), Name = "Healthcare", Type = CategoryType.Expense, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "🏥", Color = "#F44336" },
            new Category { Id = new Guid("20000000-0000-0000-0000-000000000007"), Name = "Entertainment", Type = CategoryType.Expense, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "🎬", Color = "#F44336" },
            new Category { Id = new Guid("20000000-0000-0000-0000-000000000008"), Name = "Shopping", Type = CategoryType.Expense, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "🛍️", Color = "#F44336" },
            new Category { Id = new Guid("20000000-0000-0000-0000-000000000009"), Name = "Personal Care", Type = CategoryType.Expense, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "💅", Color = "#F44336" },
            new Category { Id = new Guid("20000000-0000-0000-0000-000000000010"), Name = "Education", Type = CategoryType.Expense, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "📚", Color = "#F44336" },
            new Category { Id = new Guid("20000000-0000-0000-0000-000000000011"), Name = "Insurance", Type = CategoryType.Expense, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "🛡️", Color = "#F44336" },
            new Category { Id = new Guid("20000000-0000-0000-0000-000000000012"), Name = "Subscriptions", Type = CategoryType.Expense, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "📱", Color = "#F44336" },
            new Category { Id = new Guid("20000000-0000-0000-0000-000000000013"), Name = "Other Expenses", Type = CategoryType.Expense, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "📦", Color = "#F44336" },

            // Transfer category
            new Category { Id = new Guid("30000000-0000-0000-0000-000000000001"), Name = "Transfer", Type = CategoryType.Transfer, IsSystem = true, IsActive = true, CreatedAt = seedDate, Icon = "🔄", Color = "#2196F3" }
        };

        modelBuilder.Entity<Category>().HasData(systemCategories);
    }
}
