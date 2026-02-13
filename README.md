# Property Valuation Request System

A full-stack application for creating and managing property valuation requests, built with .NET 8 Web API and React 18 + TypeScript.

## Architecture

```
backend/                          # .NET 8 Web API (Clean Architecture)
├── src/
│   ├── PropertyValuation.Domain/         # Entities, Enums, Repository Interfaces
│   ├── PropertyValuation.Application/    # DTOs, Services, Validators, Mapping
│   ├── PropertyValuation.Infrastructure/ # EF Core DbContext, Repository Implementations
│   └── PropertyValuation.API/            # Controllers, Middleware, Program.cs
└── tests/
    └── PropertyValuation.Tests/          # xUnit + FluentAssertions unit tests

frontend/                         # React 18 + TypeScript + Tailwind CSS
├── src/
│   ├── api/          # Typed API client
│   ├── components/   # UI components (shadcn-style) and feature components
│   ├── hooks/        # Custom React Query hooks
│   ├── lib/          # Utility functions
│   └── types/        # TypeScript interfaces
```

## How to Run

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/) (v22 recommended)
- (Optional) [Docker](https://www.docker.com/) for containerized deployment

### Backend API

```bash
cd backend
dotnet restore
dotnet run --project src/PropertyValuation.API
```

The API will start on `http://localhost:5229` by default.

To run unit tests:

```bash
cd backend
dotnet test
```

### Frontend Application

```bash
cd frontend
npm install
npm run dev
```

The frontend will start on `http://localhost:5173`. The Vite dev server proxies `/api` requests to the backend automatically.

### Docker (Both Services)

```bash
docker-compose up --build
```

- Frontend: http://localhost:3000
- Backend API: http://localhost:5000

## API Endpoints

| Method | Route                                | Description                      |
|--------|--------------------------------------|----------------------------------|
| GET    | `/api/property-types`                | Get all active property types    |
| GET    | `/api/valuation-requests`            | Get all valuation requests       |
| GET    | `/api/valuation-requests/{id}`       | Get single valuation request     |
| POST   | `/api/valuation-requests`            | Create new valuation request     |
| PUT    | `/api/valuation-requests/{id}/status`| Update request status            |

## Assumptions

1. **Entity naming**: The spec uses "ValidationRequest" as the entity name but all endpoint paths use `/valuation-requests`. Treated as a typo; using "ValuationRequest" consistently.
2. **Default status**: New valuation requests always start as `Draft` with `RequestDate` set server-side to `DateTime.UtcNow`.
3. **Active property types**: `PropertyTypeId` must reference an active property type (not just one that exists in the table).
4. **Status transitions**: Strictly linear — Draft → Submitted → InProgress. No backward movement or skipping.
5. **In-memory database**: Data is ephemeral and resets on application restart. Three property types (Residential, Commercial, Industrial) are seeded on startup.

## What I Would Improve With More Time

1. **Pagination**: Add server-side pagination for the valuation requests endpoint to handle large datasets.
2. **Authentication/Authorization**: Add JWT-based auth with role-based access control.
3. **Real database**: Switch from in-memory to PostgreSQL with EF Core migrations (SQL script provided in `/sql`).
4. **API versioning**: Add URL-based versioning (`/api/v1/`) for future-proofing.
5. **Frontend routing**: Add React Router with dedicated pages for list/detail views.
6. **E2E tests**: Add Playwright or Cypress tests for critical user flows.
7. **Audit trail**: Track who changed the status and when, with a history table.
8. **Real-time updates**: Add SignalR for live status updates across browser tabs.

## Challenges

1. **FluentValidation async rules**: ASP.NET Core's automatic validation filter silently skips async validators (`MustAsync`). Solved by calling `ValidateAsync` manually in the service layer instead of relying on auto-validation.
2. **Status transition validation**: The update status validator only sees the incoming DTO, not the current database state. Solved by splitting validation: sync field rules in FluentValidation, transition logic in the service layer.
3. **Node.js version**: The development machine had Node.js v14 which is incompatible with modern Vite. Upgraded to Node.js v22 to resolve.

## Tech Stack

**Backend**: .NET 8, Entity Framework Core (In-Memory), FluentValidation, AutoMapper, xUnit, FluentAssertions, Moq

**Frontend**: React 18, TypeScript, Vite, Tailwind CSS v4, TanStack Query, React Hook Form, Zod, Lucide Icons
