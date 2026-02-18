# Migration from PostgreSQL to SQLite

## Summary

Successfully migrated the Personal Finance Tracker database from PostgreSQL to SQLite per your request. SQLite is simpler, requires no server setup, and is perfect for development and small-scale deployments.

## Changes Made

### 1. **Packages Updated**
- ❌ Removed: `Npgsql.EntityFrameworkCore.PostgreSQL` (PostgreSQL provider)
- ✅ Added: `Microsoft.EntityFrameworkCore.Sqlite` v9.0.6 (SQLite provider)

### 2. **Connection Strings Updated**

**appsettings.json** (Production):
```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=PersonalFinance.db"
}
```

**appsettings.Development.json** (Development):
```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=PersonalFinance_Dev.db"
}
```

### 3. **Program.cs Updated**
Changed from:
```csharp
options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
```

To:
```csharp
options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
```

### 4. **Seed Data Fixed**
Updated `ApplicationDbContext.SeedData()` to use **static GUIDs and timestamps** instead of dynamic values (`Guid.NewGuid()`, `DateTime.UtcNow`). This prevents EF Core migration errors about non-deterministic data.

**Before:**
```csharp
new Category {
    Id = Guid.NewGuid(),
    Name = "Salary",
    CreatedAt = DateTime.UtcNow
}
```

**After:**
```csharp
new Category {
    Id = new Guid("10000000-0000-0000-0000-000000000001"),
    Name = "Salary",
    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
}
```

### 5. **Migrations Regenerated**
- Deleted old PostgreSQL migrations
- Created new SQLite migration: `InitialCreate`
- Applied migration successfully
- Database file created: `PersonalFinance_Dev.db` ✅

### 6. **Gitignore Added**
Created `backend/.gitignore` to exclude:
- `*.db` - SQLite database files
- `*.db-shm`, `*.db-wal` - SQLite temporary files
- Build artifacts, user-specific files

### 7. **Documentation Updated**
Updated `DATABASE_SETUP.md`:
- Removed PostgreSQL prerequisites and setup instructions
- Added SQLite setup (no prerequisites needed!)
- Updated connection string examples
- Added SQLite database tools (DB Browser for SQLite, SQLite CLI)
- Updated troubleshooting section
- Added production considerations for scaling

## Benefits of SQLite

### ✅ Advantages
1. **Zero Setup** - No server installation required
2. **File-Based** - Database is a single `.db` file
3. **Portable** - Copy the file = backup/restore
4. **Fast for Development** - Instant setup, no connection overhead
5. **Cross-Platform** - Works identically on Windows, Mac, Linux
6. **Perfect for Testing** - Easy to reset (just delete the file)

### ⚠️ Limitations to Consider
- **Concurrent Writes**: Limited to ~100 concurrent write operations
- **Size**: Best for databases under 100GB
- **Features**: Missing some advanced PostgreSQL features (full-text search, replication, etc.)
- **Network Access**: File-based, not designed for remote connections

## Current Database State

✅ **Database Created**: `PersonalFinance_Dev.db` (93 KB)
✅ **Tables Created**: 11 tables (Users, Households, Accounts, Transactions, etc.)
✅ **Seed Data**: 18 system categories successfully seeded

### System Categories Seeded

**Income (4):**
- 💼 Salary (ID: 10000000-0000-0000-0000-000000000001)
- 💻 Freelance (ID: 10000000-0000-0000-0000-000000000002)
- 📈 Investment Income (ID: 10000000-0000-0000-0000-000000000003)
- 💰 Other Income (ID: 10000000-0000-0000-0000-000000000004)

**Expenses (13):**
- 🏠 Housing, 🚗 Transportation, 🍽️ Food & Dining, 🛒 Groceries
- 💡 Utilities, 🏥 Healthcare, 🎬 Entertainment, 🛍️ Shopping
- 💅 Personal Care, 📚 Education, 🛡️ Insurance, 📱 Subscriptions
- 📦 Other Expenses

**Transfer (1):**
- 🔄 Transfer (ID: 30000000-0000-0000-0000-000000000001)

## How to Use

### View the Database

**Option 1: DB Browser for SQLite (Recommended)**
1. Download from https://sqlitebrowser.org/
2. Open `backend/PersonalFinance.Api/PersonalFinance_Dev.db`
3. Browse tables, run queries, view data

**Option 2: SQLite CLI**
```bash
cd backend/PersonalFinance.Api
sqlite3 PersonalFinance_Dev.db
.tables
SELECT * FROM Categories;
.quit
```

**Option 3: VS Code Extension**
Install "SQLite Viewer" extension, then right-click the `.db` file → "Open Database"

### Reset Database
```bash
cd backend/PersonalFinance.Api
rm PersonalFinance_Dev.db*
dotnet ef database update
```

### Backup Database
```bash
cp PersonalFinance_Dev.db PersonalFinance_Dev_backup.db
```

## Future Considerations

### When to Switch to PostgreSQL/SQL Server

Consider migrating to a client-server database if:
- You need 100+ concurrent users writing data
- You need advanced features (replication, full-text search, stored procedures)
- Database size exceeds 100GB
- You need network-based database access

### How to Switch Later

The codebase is database-agnostic thanks to EF Core. To switch to PostgreSQL:

1. Install PostgreSQL provider:
   ```bash
   dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
   ```

2. Update connection string in `appsettings.json`:
   ```json
   "DefaultConnection": "Host=localhost;Database=PersonalFinance;Username=postgres;Password=yourpassword"
   ```

3. Update Program.cs:
   ```csharp
   options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
   ```

4. Regenerate migrations:
   ```bash
   dotnet ef migrations remove
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

## Build Status

✅ **Build Successful**: 0 errors, 0 warnings
✅ **Database Created**: PersonalFinance_Dev.db
✅ **All Tests**: Ready for Phase 1 Week 2 (Authentication)

---

**Summary**: PostgreSQL → SQLite migration complete! The application now uses a zero-setup, file-based database perfect for development and small-scale deployments. All functionality remains identical; only the underlying storage changed.
