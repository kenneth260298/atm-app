# CLAUDE.md

Guidance for Claude Code when working in this repository.

## Overview

Web-based ATM for a single user (no authentication) who manages two bank accounts, Checking and Savings:

- Deposit, withdraw, and transfer between the two accounts
- View balances and transaction history

## Tech stack

- **Backend:** .NET 10, ASP.NET Core Web API (controllers), EF Core 10
- **Database:** MySQL 8 in Docker, with Oracle's provider `MySql.EntityFrameworkCore`
- **Frontend:** Vue 3, TypeScript, Vite, Pinia
- **Tests:** xUnit (backend), Vitest (frontend)

## Repository layout

```
atm-app/
├── backend/
│   ├── Atm.slnx
│   ├── src/Atm.Api/        # ASP.NET Core Web API
│   └── tests/Atm.Tests/    # xUnit tests
├── frontend/               # Vue 3 + TypeScript + Vite
├── docker-compose.yml      # MySQL 8
└── README.md
```

## Architecture

### Backend (`backend/src/Atm.Api/`)

- `Domain/`: entities and business rules. No dependency on EF Core or HTTP.
- `Data/`: `AtmDbContext`, entity configuration, migrations.
- `Services/`: use cases (interface + implementation). They orchestrate the domain and the DbContext.
- `Contracts/`: request/response DTOs as records.
- `Controllers/`: thin. They map HTTP to service calls.
- `Errors/`: global exception handler.
- `Program.cs`: dependency injection, CORS, OpenAPI, middleware.

### Frontend (`frontend/src/`)

- `api/`: the only place that calls `fetch`.
- `types/`: TypeScript types that mirror the backend DTOs.
- `stores/`: Pinia stores.
- `components/`: UI components.

Request flow: Component → Pinia store → `api/` → Controller → Service → Domain → DbContext → MySQL. Each layer only talks to the next one.

## Conventions

### Domain

- Business rules live in the entities. `Account` has private setters, and `Deposit`, `Withdraw` and `TransferTo` return the `Transaction`(s) they create.
- `Transaction` is immutable and only created by `Account` (internal constructor). History is append-only, and each entry stores `BalanceAfter`.
- Amount rules: greater than 0, at most 10,000, at most 2 decimal places.
- All business rule violations inherit from `DomainException`.

### Persistence

- Use migrations, not `EnsureCreated`. Migrations are applied automatically at startup in Development only.
- Money is `decimal` with `HasPrecision(18, 2)`.
- `Account.Version` is a concurrency token (`IsConcurrencyToken`).
- One `SaveChanges` per operation, so each operation is atomic.
- Seed data with `HasData`: Id 1 "Checking" and Id 2 "Savings".
- `Transactions` table: FK to `Account`, index on `(AccountId, CreatedAtUtc)`.
- Services use the DbContext directly. There is no repository layer, because the DbContext already acts as a Unit of Work / repository.
- The connection string lives in `appsettings.Development.json`, with dev-only credentials that match `docker-compose.yml`.

### API

| Method | Route | Body |
|---|---|---|
| GET | `/api/accounts` | |
| GET | `/api/accounts/{id}/transactions` (newest first) | |
| POST | `/api/accounts/{id}/deposits` | `{ amount }` |
| POST | `/api/accounts/{id}/withdrawals` | `{ amount }` |
| POST | `/api/transfers` | `{ fromAccountId, toAccountId, amount }` |

- Write operations return the updated account(s).
- Enums are serialized as strings (`JsonStringEnumConverter`).
- Errors are returned as `ProblemDetails` through a global `IExceptionHandler`:

  | Error | Status |
  |---|---|
  | Invalid amount or any other `DomainException` | 400 |
  | Account not found | 404 |
  | Concurrency conflict (`DbUpdateConcurrencyException`) | 409 |
  | Insufficient funds | 422 |
  | Unhandled exception (no internal details exposed) | 500 |

- CORS allows only the frontend origin, read from configuration.
- OpenAPI via `AddOpenApi`, with an interactive UI in Development only.
- Ports: API at `http://localhost:5080`, frontend at `http://localhost:5173`, MySQL at `3306`.

### Frontend

- Composition API with `<script setup>`.
- No UI component libraries. Simple, responsive CSS.
- The API base URL comes from `VITE_API_BASE_URL`.
- Show the error messages returned in `ProblemDetails`, and disable actions while a request is in flight.

### Testing

- Domain: pure unit tests, no database.
- Services: SQLite in-memory (`Microsoft.EntityFrameworkCore.Sqlite`, only in the test project).
- Frontend: Vitest, testing the Pinia store with the `api/` module mocked.

### General

- Keep it simple. Do not add MediatR, AutoMapper, CQRS, FluentValidation, generic repositories or UI libraries.
- Code, comments and documentation in English.
- Commit messages follow Conventional Commits, one line.

## Non-goals

Authentication, idempotency keys, history pagination, and containerizing the API and frontend.

## Commands

```bash
# Database (from the repo root)
docker compose up -d

# Backend (from backend/)
dotnet build
dotnet test
dotnet run --project src/Atm.Api
# The connection string lives in appsettings.Development.json, hence the environment flag
dotnet ef migrations add <Name> --project src/Atm.Api --output-dir Data/Migrations -- --environment Development

# Frontend (from frontend/)
npm install
npm run dev
npm run test:unit
npm run build
```