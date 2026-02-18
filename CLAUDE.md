# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a full-stack personal finance tracker application with a C# backend API and TypeScript React frontend. The application tracks credit, debit, loans, and investments across multiple accounts, displaying financial health dashboards.

## Project Structure

```
.
├── backend/
│   └── PersonalFinance.Api/          # ASP.NET Core Web API
│       ├── Controllers/               # API endpoints
│       ├── Models/                    # Data models and DTOs
│       ├── Services/                  # Business logic layer
│       ├── Data/                      # Database context and repositories
│       └── Program.cs                 # Application entry point
├── frontend/                          # React + TypeScript (Vite)
│   ├── src/
│   │   ├── components/               # Reusable UI components
│   │   ├── pages/                    # Page components
│   │   ├── services/                 # API client services
│   │   ├── hooks/                    # Custom React hooks
│   │   ├── types/                    # TypeScript type definitions
│   │   └── App.tsx                   # Main application component
│   └── package.json
└── PersonalFinance.sln               # .NET solution file
```

## Development Commands

### Backend (C# API)

**Navigate to backend:**
```bash
cd backend/PersonalFinance.Api
```

**Run the API (development):**
```bash
dotnet run
```

**Run with hot reload (watch mode):**
```bash
dotnet watch run
```

**Build the project:**
```bash
dotnet build
```

**Run tests:**
```bash
cd backend/PersonalFinance.Api.Tests  # When tests are added
dotnet test
```

**Run a single test:**
```bash
dotnet test --filter "FullyQualifiedName~NameOfTest"
```

**Add a NuGet package:**
```bash
dotnet add package PackageName
```

**Database migrations (when EF Core is configured):**
```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

**API runs on:** http://localhost:5000 (or port specified in launchSettings.json)

### Frontend (React + TypeScript)

**Navigate to frontend:**
```bash
cd frontend
```

**Install dependencies:**
```bash
npm install
```

**Run development server:**
```bash
npm run dev
```

**Build for production:**
```bash
npm run build
```

**Preview production build:**
```bash
npm run preview
```

**Lint code:**
```bash
npm run lint
```

**Type check:**
```bash
npx tsc --noEmit
```

**Dev server runs on:** http://localhost:5173

### Full Stack Development

To run both backend and frontend simultaneously, open two terminal windows:
- Terminal 1: `cd backend/PersonalFinance.Api && dotnet watch run`
- Terminal 2: `cd frontend && npm run dev`

## Architecture Notes

### Backend Architecture

- **Controllers**: Handle HTTP requests and responses, delegate to services
- **Services**: Contain business logic, orchestrate data operations
- **Data Layer**: Entity Framework Core for database access (to be configured)
- **Models**: Domain entities and Data Transfer Objects (DTOs)
- Use dependency injection for service registration in Program.cs
- API follows RESTful conventions

### Frontend Architecture

- **Component-based**: React functional components with hooks
- **State Management**: Start with React Context/hooks, consider Zustand/Redux if complexity grows
- **API Communication**: Use fetch or axios from services layer
- **Routing**: React Router for navigation (to be added)
- **Styling**: Configure CSS modules, Tailwind, or styled-components as needed

### Data Flow

1. Frontend makes HTTP requests to backend API
2. API controllers validate requests and call services
3. Services execute business logic and interact with database
4. Results flow back through services → controllers → frontend
5. Frontend updates UI based on response data

### Key Domain Entities

The application will track:
- **Accounts**: Bank accounts, credit cards, investment accounts, loan accounts
- **Transactions**: Individual financial transactions (debits/credits)
- **Categories**: Transaction categorization for analysis
- **Balances**: Current and historical balance snapshots
- **Investments**: Holdings, performance metrics, allocations
- **Loans**: Principal, interest, payment schedules
- **Dashboards**: Aggregated views of financial health

## Configuration

### Backend Configuration

- `appsettings.json`: Production configuration
- `appsettings.Development.json`: Development overrides (gitignored)
- Connection strings, API keys, and secrets should be in user secrets or environment variables
- Use `dotnet user-secrets` for local development secrets

### Frontend Configuration

- `.env`: Environment variables for frontend
- `.env.local`: Local overrides (gitignored)
- API base URL should be configurable via environment variable

## Testing Strategy

### Backend Testing
- Unit tests for services with mocked dependencies
- Integration tests for API endpoints with test database
- Use xUnit or NUnit testing framework
- Create test project: `dotnet new xunit -n PersonalFinance.Api.Tests`

### Frontend Testing
- Unit tests for utility functions and hooks
- Component tests with React Testing Library
- E2E tests with Playwright or Cypress (future consideration)

## Database

Plan to use Entity Framework Core for data access:
- Define entities in Models/
- Create DbContext in Data/
- Use migrations for schema versioning
- Consider PostgreSQL or SQL Server for production
- SQLite acceptable for local development

## API Conventions

- Use standard HTTP methods: GET, POST, PUT, PATCH, DELETE
- Return appropriate status codes (200, 201, 400, 404, 500, etc.)
- Use DTOs for request/response to decouple from domain models
- Implement proper error handling and validation
- Version the API if needed (e.g., /api/v1/)

## Common Workflows

### Adding a New API Endpoint
1. Create/update model in Models/
2. Add method to service interface and implementation
3. Create controller action with appropriate routing
4. Register service in Program.cs if new
5. Test endpoint manually or with integration test

### Adding a New Frontend Feature
1. Create types in types/
2. Create API service function in services/
3. Build component in components/ or pages/
4. Add routing if it's a new page
5. Integrate with existing navigation/layout

### Adding Database Entity
1. Create entity class in Models/
2. Add DbSet to DbContext
3. Create and run migration
4. Update repository/service layer
5. Update DTOs and API contracts

## Current Status (as of Feb 18, 2026)

### ✅ Completed Features
- Phase 1: Core backend API (auth, accounts, transactions, categories, balances)
- Phase 2 Week 4: Category management, balance tracking
- Phase 2 Week 7: Frontend foundation (React + TypeScript + Vite)
- Phase 3 Week 8: CSV/Excel import with ClosedXML (all tests passing)

### 🔄 Deferred for Future
- **OFX Import Support**: Postponed - CSV/Excel import working well
- **Investment Planning**: Add financial modeling, goal tracking, projection algorithms
- **Analysis Features**: Implement spending analysis, trend detection, budget recommendations
- **Bank API Integration**: Direct connection to financial institutions
- **Advanced Security**: Data encryption at rest, additional auth methods
- **Multi-tenancy Optimization**: Performance tuning for scale

## Future Considerations

- **Data Sources**: Integrate with bank APIs, import OFX files, automated sync
- **Security Enhancements**: Implement data encryption, 2FA, audit logging
- **Analytics**: Advanced reporting, predictive insights, budget recommendations
