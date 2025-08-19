# Backend Developer Guide

## API Project (Surescript.Api)

### Endpoints
- POST /api/prescribers/enroll → Enroll prescriber.
- POST /api/prescriptions → Submit prescription.
- GET /api/auditlogs → Compliance-only endpoint (read-only).

### Security
- Role-based authorization:
  - ComplianceOfficer → can read audit logs
  - Prescriber → can submit prescriptions

### Configuration
- Located in /Configuration folder
- Supports easy switch between local and Azure SQL:
  - Database:Provider = SqlServer
  - Database:Active = Default or Azure

### Audit Flow
- API writes audit events → Azure Service Bus queue (audit-logs)
- Surescript.AuditWorker consumes messages → writes to Audit DB.

## Audit Worker

### Responsibilities
- Reads audit events from Service Bus.
- Writes logs to audit database using IAuditLogWriter abstraction.
- Retry + DLQ handling for message safety.

### Key Folders
- /Consumers → Reads from queue
- /Writers → Writes to data stores (DB, blob, etc.)
- /Data → EF Core DbContext
- /Configuration → database config switching (local ↔ Azure)

## Local Development

- Run SQL Server (local or Docker)
- Start both projects:
    dotnet run --project src/Surescript.Api
    dotnet run --project src/Surescript.AuditWorker
- Swagger UI available at:
    https://localhost:5001/swagger
