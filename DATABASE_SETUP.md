# Personal Finance Tracker - Database Setup

## Phase 1 Week 1: Database Schema Design & Setup ✅

This document describes the database schema, setup process, and migration management for the Personal Finance Tracker application.

## Database Schema Overview

The application uses SQLite with Entity Framework Core 9.0 for data access. SQLite is a file-based database that requires no server setup, making it perfect for development and simple deployments.

### Core Entities

#### Users & Authentication
- **Users**: User accounts with email, password hash, and profile info
  - Primary key: `Id` (Guid)
  - Unique indexed: `Email`
  - Tracks: CreatedAt, UpdatedAt, LastLoginAt, IsActive

#### Household Management
- **Households**: Family/group containers for shared finances
  - Primary key: `Id` (Guid)
  - Contains: Name, CreatedByUserId, timestamps

- **HouseholdMembers**: Junction table for user-household relationships
  - Primary key: `Id` (Guid)
  - Unique constraint: (HouseholdId, UserId)
  - Role: Owner, Admin, Member, Viewer (enum)
  - Tracks: JoinedAt, InvitedByUserId

#### Account Management
- **Accounts**: Bank accounts, credit cards, loans, investments
  - Primary key: `Id` (Guid)
  - AccountType: Checking, Savings, CreditCard, Loan, Investment (enum)
  - Balance tracking: CurrentBalance, AvailableBalance, CreditLimit
  - Account details: Name, Institution, AccountNumber (encrypted), Currency
  - Indexed: (HouseholdId, IsActive)

#### Transaction Management
- **Transactions**: Individual financial transactions
  - Primary key: `Id` (Guid)
  - TransactionType: Debit, Credit, Transfer (enum)
  - Status: Pending, Posted, Reconciled (enum)
  - Amount: decimal(18,2) - Positive=credit, Negative=debit
  - Details: Description, PayeePayor, Notes, CategoryId
  - Indexed: (AccountId, TransactionDate)

- **Categories**: Transaction categorization (system + custom)
  - Primary key: `Id` (Guid)
  - CategoryType: Income, Expense, Transfer (enum)
  - Supports hierarchy: ParentCategoryId
  - Visual: Icon, Color
  - IsSystem: true for pre-defined categories

#### Balance & History
- **BalanceSnapshots**: Historical balance tracking
  - Primary key: `Id` (Guid)
  - Unique constraint: (AccountId, SnapshotDate)
  - Stores daily balance snapshots for trending

- **Transfers**: Links two transactions for account transfers
  - Primary key: `Id` (Guid)
  - Links: FromTransactionId ↔ ToTransactionId

#### Data Import
- **ImportBatches**: File import tracking
  - Primary key: `Id` (Guid)
  - FileFormat: CSV, OFX, Excel (enum)
  - Status: Processing, Completed, Failed (enum)
  - Statistics: RowsProcessed, RowsImported, RowsFailed
  - ErrorLog: JSON error details

#### Future Placeholders
- **Loans**: Loan-specific details (basic structure only)
  - Principal, interest, term, payment schedule

- **InvestmentHoldings**: Investment holdings (basic structure only)
  - Symbol, quantity, cost basis, current value

## System Categories (Pre-seeded)

The database is seeded with the following system categories on creation:

### Income Categories (🟢 Green)
- 💼 Salary
- 💻 Freelance
- 📈 Investment Income
- 💰 Other Income

### Expense Categories (🔴 Red)
- 🏠 Housing
- 🚗 Transportation
- 🍽️ Food & Dining
- 🛒 Groceries
- 💡 Utilities
- 🏥 Healthcare
- 🎬 Entertainment
- 🛍️ Shopping
- 💅 Personal Care
- 📚 Education
- 🛡️ Insurance
- 📱 Subscriptions
- 📦 Other Expenses

### Transfer Category (🔵 Blue)
- 🔄 Transfer

## Database Indexes

Critical indexes for performance:

```sql
-- Transaction lookups by account and date
CREATE INDEX IX_Transactions_Account_Date ON Transactions(AccountId, TransactionDate DESC);

-- Account filtering by household
CREATE INDEX IX_Accounts_Household ON Accounts(HouseholdId, IsActive);

-- Household member lookups
CREATE INDEX IX_HouseholdMembers_User ON HouseholdMembers(UserId);
CREATE UNIQUE INDEX IX_HouseholdMembers_Household_User ON HouseholdMembers(HouseholdId, UserId);

-- Balance history
CREATE INDEX IX_BalanceSnapshots_Account_Date ON BalanceSnapshots(AccountId, SnapshotDate DESC);
CREATE UNIQUE INDEX IX_BalanceSnapshots_Account_Date_Unique ON BalanceSnapshots(AccountId, SnapshotDate);

-- Category filtering
CREATE INDEX IX_Categories_Household ON Categories(HouseholdId, IsActive);
```

## Setup Instructions

### Prerequisites

**No prerequisites!** SQLite is embedded and requires no separate installation. The database is a single file stored in your project directory.

### Configuration

1. **Database Connection String**

   The connection strings are configured in:
   - `appsettings.json` (Production): `PersonalFinance.db`
   - `appsettings.Development.json` (Development): `PersonalFinance_Dev.db`

   Default connection string:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Data Source=PersonalFinance_Dev.db"
   }
   ```

   The database file will be created automatically in the `backend/PersonalFinance.Api/` directory when you run migrations.

   **Optional**: To store the database in a different location:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Data Source=C:/MyData/PersonalFinance_Dev.db"
   }
   ```

2. **Create Database**

   Simply run migrations (no manual setup needed):
   ```bash
   cd backend/PersonalFinance.Api
   dotnet ef database update
   ```

   This creates the `PersonalFinance_Dev.db` file with all tables and seed data.

### Database Migrations

#### Apply Migrations (Create/Update Database)

```bash
cd backend/PersonalFinance.Api
dotnet ef database update
```

This will:
- Create the database if it doesn't exist
- Apply all pending migrations
- Seed system categories

#### Create New Migration

When you modify entity models:

```bash
cd backend/PersonalFinance.Api
dotnet ef migrations add <MigrationName>
```

Examples:
```bash
dotnet ef migrations add AddUserProfilePicture
dotnet ef migrations add UpdateTransactionSchema
```

#### Rollback Migration

```bash
# Rollback to previous migration
dotnet ef database update <PreviousMigrationName>

# Rollback completely
dotnet ef database update 0

# Remove last migration (only if not applied)
dotnet ef migrations remove
```

#### View Migration SQL

```bash
# See what SQL will be executed
dotnet ef migrations script

# Generate SQL for specific migration
dotnet ef migrations script <FromMigration> <ToMigration>
```

### Database Tools

#### DB Browser for SQLite (GUI) - Recommended
- Download from: https://sqlitebrowser.org/
- Free, open-source SQLite database browser
- Open your `.db` file to browse tables, run queries, view data
- Excellent for debugging and data exploration

#### SQLite CLI (Command Line)
Download from: https://sqlite.org/download.html

```bash
# Connect to database
sqlite3 PersonalFinance_Dev.db

# Common commands
.tables              # List tables
.schema Users        # Show Users table structure
.mode column         # Better formatting
.headers on          # Show column headers
SELECT * FROM Users; # Query data
.quit                # Exit
```

#### Visual Studio Code Extensions
- **SQLite Viewer** - View SQLite databases directly in VS Code
- **SQLite** - Run SQL queries from VS Code

## Current Status

### ✅ Completed (Phase 1 Week 1)

- [x] Installed Entity Framework Core 9.0 with SQLite provider
- [x] Created complete domain model (11 entities)
- [x] Defined all enums (AccountType, TransactionType, HouseholdRole, etc.)
- [x] Configured ApplicationDbContext with:
  - All entity configurations
  - Relationships and foreign keys
  - Indexes for performance
  - Constraints (unique, required)
  - Decimal precision for money fields
- [x] Created system category seed data (18 categories with static GUIDs)
- [x] Generated initial migration `InitialCreate`
- [x] Created SQLite database `PersonalFinance_Dev.db`
- [x] Configured Program.cs with:
  - DbContext registration
  - SQLite connection
  - CORS for frontend
  - Controller support
- [x] Build verified (0 errors, 0 warnings)
- [x] Database verified (18 categories seeded successfully)

### 📋 Next Steps (Phase 1 Week 2)

- [ ] Install ASP.NET Core Identity packages
- [ ] Configure JWT authentication
- [ ] Create authentication endpoints (register, login, refresh, logout)
- [ ] Implement password hashing
- [ ] Create AuthService with business logic
- [ ] Add user profile endpoints
- [ ] Write unit tests for AuthService
- [ ] Write integration tests for auth endpoints

## Schema Diagram

```
Users ──┬── HouseholdMembers ──── Households
        │                            │
        │                            ├── Accounts ──┬── Transactions ──┬── Categories
        │                            │              │                  │
        │                            │              ├── BalanceSnapshots
        │                            │              ├── Loans (basic)
        │                            │              └── InvestmentHoldings (basic)
        │                            │
        │                            ├── Categories (custom)
        │                            └── ImportBatches ──── Transactions
        │
        └── Transactions (CreatedBy/UpdatedBy)

Transfer ──┬── FromTransaction (Transaction)
           └── ToTransaction (Transaction)
```

## Troubleshooting

### Migration Errors

**Error: "The model for context 'ApplicationDbContext' changes each time"**
- Caused by dynamic values in seed data (DateTime.UtcNow, Guid.NewGuid())
- Solution: Use static values (already fixed in current implementation)

**Error: "database is locked"**
- Another process has the database file open
- Solution: Close DB Browser for SQLite or any other tool accessing the .db file

**Error: "unable to open database file"**
- Permission issue or invalid path
- Solution: Check file permissions, ensure directory exists

### Build Errors

**Error: "The name 'ApplicationDbContext' could not be found"**
- Namespace issue
- Solution: Ensure `using PersonalFinance.Api.Data;` is at top of Program.cs

### Database File Management

**Starting Fresh**
To completely reset the database:
```bash
cd backend/PersonalFinance.Api
rm PersonalFinance_Dev.db*
dotnet ef database update
```

**Backing Up**
Simply copy the .db file:
```bash
cp PersonalFinance_Dev.db PersonalFinance_Dev_backup_2024-01-01.db
```

## Production Considerations

While SQLite is perfect for development and small-scale deployments, consider migrating to PostgreSQL or SQL Server for production if you need:
- High concurrent user load (100+ simultaneous writes)
- Advanced security features
- Replication and high availability
- Larger databases (>100GB)

The application can easily switch databases by:
1. Installing the appropriate EF Core provider
2. Updating connection string
3. Regenerating migrations

## References

- [EF Core Documentation](https://learn.microsoft.com/en-us/ef/core/)
- [SQLite Documentation](https://www.sqlite.org/docs.html)
- [EF Core SQLite Provider](https://learn.microsoft.com/en-us/ef/core/providers/sqlite/)
- [ASP.NET Core Documentation](https://learn.microsoft.com/en-us/aspnet/core/)
- [Project Plan](./CLAUDE.md)
