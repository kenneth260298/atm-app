# ATM App

A web-based ATM for a single user (no authentication) with two accounts, **Checking** and **Savings**. You can deposit, withdraw, transfer between the accounts, and see balances and transaction history.

- **Backend:** .NET 10, ASP.NET Core Web API (controllers), EF Core 10, MySQL 8
- **Frontend:** Vue 3, TypeScript, Vite, Pinia
- **Tests:** xUnit (domain + service), Vitest (Pinia store)
- **CI:** GitHub Actions builds and tests both projects on every push and pull request

## Screenshots

![Dashboard with accounts, operation form and activity](docs/screenshots/dashboard.png)

| Error handling | API documentation (Swagger UI) |
|---|---|
| ![Insufficient funds error from ProblemDetails](docs/screenshots/error.png) | ![Swagger UI](docs/screenshots/swagger.png) |

## Getting started

Requirements: .NET 10 SDK, Node.js 24, Docker.

```bash
# 1. Database (from the repo root)
docker compose up -d --wait

# 2. API at http://localhost:5080 (Swagger UI at /swagger)
#    Migrations and seed data are applied on startup in Development.
cd backend
dotnet run --project src/Atm.Api

# 3. Frontend at http://localhost:5173 (in another terminal)
cd frontend
npm install
npm run dev
```

The seed creates Checking with $1,000 and Savings with $5,000. To reset the database: `docker compose down -v`.

### Tests

```bash
cd backend && dotnet test        # 34 tests
cd frontend && npm run test:unit # 6 tests
```

## Architecture

```
Component → Pinia store → api/ → Controller → Service → Domain → DbContext → MySQL
```

### Backend (`backend/src/Atm.Api`)

| Folder | Responsibility |
|---|---|
| `Domain/` | `Account` (aggregate root), `Transaction`, domain exceptions. No EF or HTTP dependencies. |
| `Data/` | `AtmDbContext`, entity configuration, seed data, migrations. |
| `Services/` | Use cases: load accounts, call the domain, save once. Returns DTOs. |
| `Contracts/` | Request/response DTOs as records. |
| `Controllers/` | Thin: map HTTP to service calls. |
| `Errors/` | Global `IExceptionHandler` that returns `ProblemDetails`. |

### API

| Method | Route | Body | Returns |
|---|---|---|---|
| GET | `/api/accounts` | | Accounts |
| GET | `/api/accounts/{id}/transactions` | | History, newest first |
| POST | `/api/accounts/{id}/deposits` | `{ amount }` | Updated account |
| POST | `/api/accounts/{id}/withdrawals` | `{ amount }` | Updated account |
| POST | `/api/transfers` | `{ fromAccountId, toAccountId, amount }` | Both updated accounts |

Errors are returned as `ProblemDetails`:

| Error | Status |
|---|---|
| Invalid amount, transfer to the same account | 400 |
| Account not found | 404 |
| Concurrent modification | 409 |
| Insufficient funds | 422 |
| Anything else (no internal details exposed) | 500 |

### Frontend (`frontend/src`)

- `api/`: the only module that calls `fetch`. Turns `ProblemDetails` into an `ApiError` with a user-facing message.
- `stores/`: one Pinia store with the accounts, the selected account, its history, a loading flag and the last error.
- `components/`: `AccountList`, `OperationForm`, `TransactionHistory`. Buttons are disabled while a request is in flight.

## Design decisions and tradeoffs

- **Business rules live in the domain.** `Account` has private setters; balances only change through `Deposit`, `Withdraw` and `TransferTo`, which always record a `Transaction`. `Transaction` is immutable and only `Account` can create it. Rules: amount > 0, ≤ 10,000, at most 2 decimals; no overdraft; no transfer to the same account. Invalid amounts are rejected, never rounded.
- **One `SaveChanges` per operation.** A transfer updates both balances and inserts both transactions in a single database transaction, so it can never be half-applied.
- **Optimistic concurrency.** `Account.Version` is a concurrency token. If two requests modify the same account at the same time, the second one gets a 409 instead of silently overwriting the balance. Simpler than row locks, at the cost of the client having to retry.
- **No repository layer.** The DbContext already is a Unit of Work / repository; wrapping it would add code without adding value at this size.
- **Balance stored, history append-only.** Reading a balance is O(1), and each transaction stores `BalanceAfter`. The balance is duplicated information, but only `Account` can change it.
- **Persistence details.** Money is `decimal(18,2)`. Index on `Transactions (AccountId, CreatedAtUtc)` for the history query. Oracle's `MySql.EntityFrameworkCore` provider, because Pomelo has no EF Core 10 release; EF packages are pinned to the same version to avoid conflicts.
- **Errors in one place.** Services throw domain exceptions; a global handler maps them to status codes. 400 means a malformed request, 422 means a valid request that the current state does not allow.
- **Tests.** Domain tests are pure and fast. Service tests use SQLite in memory, so `SaveChanges`, the seed and the concurrency token are really exercised (not a fake). Frontend tests cover the store with the API module mocked.
- **Simple frontend.** No router or UI library: one screen, plain responsive CSS.

## What I would do with more time

- Idempotency keys on write endpoints, so a retried request is not applied twice.
- Pagination for the transaction history.
- Integration tests against MySQL (Testcontainers) and API tests with `WebApplicationFactory`.
- Inject `TimeProvider` to make timestamps testable, and a correlation id linking both sides of a transfer.
- Containerize the API and the frontend, and run migrations as a deployment step instead of at startup.
- Authentication, if the app ever had more than one user.

## How I used AI

I used Claude Code as a pair programmer. I defined the architecture, the conventions and the key decisions upfront (in `CLAUDE.md`), and asked it to implement one step at a time. I reviewed each step, ran the build and tests, and made the commits myself. It helped catch details such as an EF Core version conflict, MySQL returning `DateTime` values without UTC kind, and enums documented as integers in OpenAPI.
