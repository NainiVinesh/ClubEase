# ClubEase

A production-minded MVP for managing college **clubs, events, recruitment and attendance**.

- **Backend** — ASP.NET Core 8 Web API, Clean Architecture, EF Core (PostgreSQL), JWT auth, FluentValidation, AutoMapper, Serilog, Swagger.
- **Frontend** — Next.js 14 (App Router), TypeScript, Tailwind CSS, shadcn-style UI, Axios, React Hook Form, Zod, Zustand, Recharts.

```
clubease/
├── backend/                # ASP.NET Core solution (Clean Architecture)
│   └── src/
│       ├── ClubEase.Domain/         # Entities, enums (no dependencies)
│       ├── ClubEase.Application/     # DTOs, interfaces, services, validators, mapping
│       ├── ClubEase.Infrastructure/ # EF Core, repositories, JWT, QR, file storage, seeding
│       └── ClubEase.API/            # Thin controllers, DI, middleware, Swagger
├── frontend/               # Next.js app (src/app, components, features, services, store, ...)
└── docker-compose.yml      # Local PostgreSQL
```

## Features

| Module | Highlights |
| --- | --- |
| **Auth** | JWT access + refresh tokens, role-based authorization, BCrypt password hashing |
| **Clubs** | Create / update / delete, Director approval workflow, faculty & president assignment |
| **Events** | Full approval workflow: `Draft → PendingFacultyApproval → PendingDirectorApproval → Published → Completed` (+ `Rejected`) |
| **Recruitment** | Students apply without an account; president reviews & updates status |
| **Registration** | Guest event registration; duplicate protection on `(Event, RollNumber)` |
| **QR Attendance** | QR generated on publish; members check students in by roll number |
| **Dashboards** | Role-scoped stats & charts for Director, Faculty, President, Member |

### Roles

| Role | Capabilities |
| --- | --- |
| **Director** | View all clubs/events, approve/reject clubs, approve/reject (publish) events, dashboard |
| **Faculty Coordinator** | Review (approve/reject) events for their club, dashboard/reports |
| **Club President** | Create/edit events, submit for approval, review recruitment applications |
| **Club Member** | View events, QR check-in / attendance |
| **Student (guest)** | View public events, register for events, apply for recruitment — **no login** |

## Prerequisites

- [.NET SDK 8.0](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/)
- [Docker](https://www.docker.com/) (for PostgreSQL) — or a local PostgreSQL 16 instance

## 1. Start PostgreSQL

```bash
docker compose up -d
```

This starts PostgreSQL 16 on `localhost:5432` with database `clubease` (user `clubease`, password `clubease_dev_pw`). These match the default connection string in `backend/src/ClubEase.API/appsettings.json`.

## 2. Run the backend

```bash
cd backend
dotnet restore
dotnet run --project src/ClubEase.API
```

- The API applies EF Core migrations and **seeds demo data automatically** on startup.
- API base URL: `http://localhost:5080/api`
- Swagger UI: `http://localhost:5080/swagger`
- Health check: `http://localhost:5080/health`

> To run explicit migration commands you need the EF tools: `dotnet tool install --global dotnet-ef`
> then e.g. `dotnet ef migrations add <Name> --project src/ClubEase.Infrastructure --startup-project src/ClubEase.API`.

## 3. Run the frontend

```bash
cd frontend
npm install
cp .env.example .env.local   # already points at http://localhost:5080/api
npm run dev
```

Open `http://localhost:3000`.

## Demo accounts

All seeded users share the password **`Password123!`**.

| Role | Email |
| --- | --- |
| Director | `director@clubease.dev` |
| Faculty Coordinator | `faculty@clubease.dev` |
| Club President | `president@clubease.dev` |
| Club Member | `member@clubease.dev` |

Seed data also includes an approved "Tech Society" club, a pending "Cultural Committee" club, and a published demo event.

## End-to-end demo flow

1. **Student (no login)** → open `/events`, pick an event, register with a roll number.
2. **President** → sign in, create an event (Draft), then **Submit for approval**.
3. **Faculty** → sign in, **Approve** the event (moves to Pending Director).
4. **Director** → sign in, **Approve & publish** the event.
5. **Member** → open **QR Check-in**, paste the event QR token (from the event page) + a registered roll number to mark attendance.
6. **President** → review recruitment applications under **Applications**.

## Architecture notes

- **Clean Architecture**: dependencies point inward (`API → Infrastructure → Application → Domain`). Domain has no external dependencies.
- **Thin controllers**: controllers only translate HTTP ⇄ services; all business logic lives in `Application/Features/*`.
- **Repository + Unit of Work** over EF Core; **DTOs everywhere** (EF entities are never exposed).
- **Consistent API envelope**: every response is `{ success, message, data, errors }`; pagination via `PagedResult<T>`.
- **Validation** with FluentValidation; **auditing** (`CreatedAt`/`UpdatedAt`), **soft delete**, and **UUID** keys on all entities.
- **Security**: JWT bearer auth, role-based authorization, hashed passwords, validated & size-limited file uploads, duplicate-registration constraints.

## Scripts

**Backend**

```bash
dotnet build backend/ClubEase.sln        # build all projects
dotnet run --project backend/src/ClubEase.API
```

**Frontend**

```bash
npm run dev      # dev server
npm run build    # production build
npm run lint     # eslint
```
