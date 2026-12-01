# Work Order Tracker

A work-order tracking app for manufacturing-style maintenance and production tasks. ASP.NET Core REST API with JWT authentication and EF Core, plus a React (Vite) client.

## Stack

- **API:** ASP.NET Core (.NET 10), controllers, EF Core, JWT bearer auth, OpenAPI + Scalar docs, health check
- **Data:** SQLite by default (no setup); SQL Server supported via config
- **Client:** React 19 + Vite
- **Tests:** xUnit — service tests (in-memory SQLite) and HTTP integration tests (`WebApplicationFactory`)

## Layout

```
WorkOrderTracker.slnx
src/
  WorkOrderTracker.Core/            Entities, enums, service interfaces, query/paging models (no dependencies)
  WorkOrderTracker.Infrastructure/  EF Core DbContext, service implementations, DI registration
  WorkOrderTracker.Api/             Controllers, DTOs + validation, JWT issuing, Program.cs
tests/
  WorkOrderTracker.Tests/
client/                             React app
```

Dependencies point inward: `Api → Infrastructure → Core`. Controllers talk to interfaces defined in `Core`, so the data layer can be swapped or faked in tests.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Node.js 20+

## Run it

API (terminal 1):

```bash
dotnet run --project src/WorkOrderTracker.Api
```

- API: http://localhost:5080
- Interactive docs: http://localhost:5080/scalar/v1
- Health: http://localhost:5080/health

Client (terminal 2):

```bash
cd client
npm install
npm run dev
```

Open http://localhost:5173, register an account, and create work orders. Vite proxies `/api` to the API in dev.

In Development the schema is created on startup with `EnsureCreated()` and the JWT signing key comes from `appsettings.Development.json` (a dev-only value).

## Endpoints

| Method | Route | Auth | Notes |
|---|---|---|---|
| POST | `/api/auth/register` | – | Returns a JWT. 409 if the email exists. |
| POST | `/api/auth/login` | – | Returns a JWT. 401 on bad credentials. |
| GET | `/api/work-orders` | ✓ | Query: `status`, `priority`, `search`, `page`, `pageSize` (max 100) |
| GET | `/api/work-orders/{id}` | ✓ | |
| POST | `/api/work-orders` | ✓ | |
| PUT | `/api/work-orders/{id}` | ✓ | Includes `status` |
| DELETE | `/api/work-orders/{id}` | ✓ | |

Send the token as `Authorization: Bearer <token>`.

## Tests

```bash
dotnet test
```

## Migrations (replace `EnsureCreated`)

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add Initial \
  --project src/WorkOrderTracker.Infrastructure \
  --startup-project src/WorkOrderTracker.Api
```

Then in `Program.cs` swap `Database.EnsureCreated()` for `Database.Migrate()`.

## Switch to SQL Server

In `appsettings.json` (or environment variables):

```json
"Database": { "Provider": "SqlServer" },
"ConnectionStrings": { "Default": "Server=(localdb)\\MSSQLLocalDB;Database=WorkOrderTracker;Trusted_Connection=True;TrustServerCertificate=True" }
```

Generate migrations against the provider you deploy with.

## Configuration outside Development

Set `Jwt__Key` (32+ random characters) as an environment variable or with `dotnet user-secrets`. The app refuses to start without it. Set `Cors__AllowedOrigins__0` to the deployed client origin.

## Ideas for next steps

- Declare the JWT bearer scheme in the OpenAPI document so Scalar can send tokens
- Roles (e.g. technician vs. supervisor) and per-user assignment of work orders
- Optimistic concurrency (`rowversion`) on updates
- Dockerfile + GitHub Actions workflow (build, test, publish)
- Deploy API to Azure App Service and client to Static Web Apps
