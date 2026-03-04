# PayFlow – Payment Processing Platform (3‑Tier)

**Frontend:** React (Vite)  
**Backend:** ASP.NET Core Web API (.NET 8)  
**Database:** PostgreSQL (Docker)

## Quick start

### 1) Start Postgres
```bash
docker compose up -d db
```

### 2) Backend
Requirements: .NET SDK 8.x

```bash
cd backend/PayFlow.Api
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

API: `http://localhost:5199`  
Swagger: `http://localhost:5199/swagger`

### 3) Frontend
Requirements: Node 18+

```bash
cd frontend
npm install
npm run dev
```

UI: `http://localhost:5174`

## Default config
- Postgres: `localhost:5432`
- DB name: `payflow`
- User/Pass: `postgres/postgres`

## Features
- JWT auth (Register/Login)
- Create payments (idempotency key supported)
- List payments (per user)
- Payment details (includes transactions + refunds)
- Request refunds (demo logic)
- Transactions log (Charge/Refund)

## Structure
```
PayFlow
├── backend/PayFlow.Api
└── frontend
```
