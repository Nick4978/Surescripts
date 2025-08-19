# Surescript Integration Platform

## Current Status
![Coverage](docs/coverage-badge.svg)

## Overview
The **Surescript Integration Platform** is a secure, HIPAA-compliant backend ecosystem designed to integrate with the Surescripts network for:
- **Electronic Prescription Management**
- **Prescriber Verification**
- **Immutable Audit Logging** for compliance

The platform is designed for healthcare organizations (clinics, pharmacies, hospitals) and **does not allow patient logins**.  
All activity is logged, audited, and stored according to **Surescripts** and **HIPAA** guidelines.

## Architecture Summary
This solution is built around **modular, isolated projects** that communicate via **Azure Service Bus**.  
Two primary data stores are maintained:
- **Operational Database** → Stores PHI and system data for the API
- **Immutable Audit Database** → Stores all audit events separately, preventing modification or deletion

### Core Technologies
- **.NET 9** — Core runtime for all services
- **Entity Framework Core** — ORM for database access
- **Azure Service Bus** — Event transport between services
- **SQL Server** (Azure or on-prem) — Operational and Audit databases
- **Azure Blob Storage** (planned) — Immutable storage for audit payloads

## Projects

### `Surescript.Api`
- Primary **Web API** for clinic and prescriber systems.
- Handles prescription submissions, provider verifications, and status checks.
- Validates requests, issues tokens (AuthServer integration), and enqueues audit events.
- Exposes **read-only** audit query endpoints for authorized compliance staff.

### `Surescript.AuthServer`
- Dedicated authentication and token issuance service.
- Integrates with **Firebase Authentication** for identity verification.
- Issues and validates JWT tokens for secure API access.
- All authentication attempts (success/failure) are fully audited.

### `Surescript.AuditWorker`
- Background service that consumes **audit events** from Azure Service Bus.
- Writes to **immutable audit database** (no update/delete operations allowed).
- Performs health checks for queue connectivity and database availability.
- Supports future **Azure Blob Storage** writes for offsite immutable archiving.

### `Surescript.Infrastructure` (Planned)
- Will contain shared integrations such as:
  - Surescripts API SDK
  - Drug database queries
  - CAQH and LexisNexis provider verification
  - Secure storage clients

### `Surescript.Shared`
- Contains cross-service DTOs, constants, enums, and validation logic.
- Defines `AuditEvent` and `IAuditService` interfaces used in all services.

### `Surescript.Seeding`
- Console application for seeding development/test data into the operational database.
- Not referenced by services to avoid circular dependencies.
- Reads connection strings from local configuration.

## Data Flow
1. Client sends request → `Surescript.Api`
2. Request validated, processed, and **audit event created**
3. Audit event sent to **Azure Service Bus**
4. `Surescript.AuditWorker` receives message
5. Event written to **audit database** (and future Blob archive)

## Security & Compliance
- **Authentication** — Handled exclusively by `Surescript.AuthServer`
- **Authorization** — Role-based, API-specific permissions
- **Audit Logging** — Every request, token issuance, and failure is logged
- **Data Separation** — PHI stored separately from audit logs
- **Immutable Audit Store** — No delete/update allowed in audit DB

## Getting Started

### 1. Clone the repository
    git clone <repo-url>

### 2. Install dependencies
- [.NET 9 SDK](https://dotnet.microsoft.com/)
- SQL Server (local or Azure)
- Azure Service Bus namespace

### 3. Configure settings
Edit `appsettings.json` in each project to set:
- Database:Provider → SqlServer
- Database:Active → Default or Azure
- ConnectionStrings:Default → Local SQL string
- ConnectionStrings:Azure → Azure SQL string

### 4. Run database migrations
    dotnet ef database update --project src/Surescript.AuditWorker

### 5. Start services
    dotnet run --project src/Surescript.AuditWorker
    dotnet run --project src/Surescript.Api
    dotnet run --project src/Surescript.AuthServer

## Health Checks
- `Surescript.AuditWorker` exposes `/health` for queue & DB monitoring
- Can be polled by Azure or container orchestration for liveness probes

## Future Roadmap
- **Azure Blob Immutable Storage** for offsite archiving
- **Extended provider verification** integrations
- **Multi-region failover** for API and audit services
- **Centralized configuration service**
- **Kubernetes deployment** with auto-scaling

## Caveats
- **No PHI** should be stored in audit payload metadata
- The operational and audit databases **must never** share hosting resources
- Audit logs are **write-once** — once inserted, cannot be modified or removed
