# Engineering Requirements Management App

Professional engineering requirements management MVP inspired by IBM DOORS.

## Stack

- Frontend: React, TypeScript, Vite, Tailwind CSS, shadcn-style components
- Data/UI: TanStack Query, Zustand, React Hook Form, Zod, Recharts, Lucide
- Backend: ASP.NET Core Web API, JWT authentication
- Data: PostgreSQL, Entity Framework Core, initial migration
- Architecture: Clean Architecture / modular monolith

## Implemented MVP

- JWT login/register with seeded admin user
- Project CRUD
- Requirement module CRUD
- Hierarchical requirement CRUD with generated codes such as `SYS-REQ-001`
- Requirement tree, detail tabs, version history, and approval rule checks
- Requirement links, traceability matrix, orphan/unverified metrics
- Recursive change impact analysis
- Basic reviews, baselines, test cases, and test-case linking
- Dashboard KPI cards and charts
- EF Core PostgreSQL model, migration, and seed data

## Seed Login

```txt
Email: admin@erm.local
Password: Admin123!
```

## Run Locally

Start PostgreSQL with the connection in `backend/src/Requirements.Api/appsettings.json`.

If Docker is available:

```bash
docker compose up -d
```

Backend:

```bash
cd backend
dotnet tool restore
dotnet restore Requirements.slnx --configfile NuGet.Config
dotnet run --project src/Requirements.Api/Requirements.Api.csproj --urls http://localhost:5088
```

Frontend:

```bash
cd frontend
npm install
npm run dev -- --host 127.0.0.1 --port 5175
```

Open [http://127.0.0.1:5175/login](http://127.0.0.1:5175/login).

## Database

The initial migration is in:

```txt
backend/src/Requirements.Infrastructure/Persistence/Migrations
```

The API applies migrations and seeds demo data at startup.

If your local PostgreSQL uses different credentials, update:

```txt
backend/src/Requirements.Api/appsettings.json
```

## Verification

```bash
cd backend
dotnet build Requirements.slnx --no-restore
dotnet test Requirements.slnx --no-build

cd ../frontend
npm run build
```
