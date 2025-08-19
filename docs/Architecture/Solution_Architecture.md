# Surescript Solution Architecture

## Overview
The **Surescript Solution** is a modular, service-oriented architecture designed to securely handle healthcare-related operations while meeting **HIPAA** and **Surescripts** compliance requirements.

The solution consists of several independent projects:

- **Surescript.AuthServer** – Centralized authentication and token issuance.
- **Surescript.API** – Primary application API for business logic and data access.
- **Surescript.AuditWorker** – Background service for immutable audit logging.
- **Surescript.Shared** – Shared models, interfaces, and utilities.
- **Surescript.Seeding** – One-time or ad-hoc database seeding utility.

---

## High-Level Architecture Diagram

```mermaid
flowchart LR
    Client[Client Apps / Browser] -->|Login Request| AuthServer
    Client -->|API Request with Bearer Token| API
    AuthServer -->|Audit Event| AuditWorker
    API -->|Audit Event| AuditWorker
    AuditWorker -->|Store Logs| AuditDB[(SQL Server - Audit Logs)]
    API -->|Read/Write| MainDB[(SQL Server - Business Data)]
    Seeding[Seeding Utility] -->|Insert Seed Data| MainDB
```

---

## Component Responsibilities

### 1. Surescript.AuthServer
- Handles all **user authentication** (doctors, clinics, staff — never patients).
- Supports multiple authentication providers:
  - Firebase (Google, Apple, Microsoft, Facebook, email/password)
  - Passkeys (future, native .NET 10 support)
  - Username/password (local DB)
- Issues and validates **JWT tokens** (access + refresh).
- Publishes **audit events** to Azure Service Bus for every significant authentication action.

### 2. Surescript.API
- Provides the core **business logic endpoints** for the application.
- Validates incoming requests using JWT tokens issued by AuthServer.
- Publishes **audit events** for sensitive operations (data changes, privileged access).
- Connects to the **primary business database**.

### 3. Surescript.AuditWorker
- Runs as a **background worker service**.
- Subscribes to Azure Service Bus **audit events** queue.
- Persists all audit logs to **Azure Immutable SQL Server** or blob storage.
- Implements **change tracking** for dictionary-based metadata via EF Core value converters.
- Can respond to health check requests (future) for Azure monitoring.

### 4. Surescript.Shared
- Contains **shared DTOs**, interfaces, and utility classes.
- Includes `$AuditEvent` model and `$IAuditService` interface for standardized auditing across services.
- Used by both AuthServer and API to ensure **schema consistency**.

### 5. Surescript.Seeding
- Standalone **console application** for inserting initial seed data into databases.
- References only the projects it needs (AuthServer, API, or Shared), avoiding circular dependencies.
- Not deployed in production — run manually when needed.

---

## Data Flow

1. **Authentication**
   - User logs in via AuthServer.
   - AuthServer validates credentials with the chosen provider.
   - On success:
     - Issues access and refresh tokens.
     - Publishes an audit event.

2. **API Request**
   - Client sends request to API with access token.
   - API validates token via AuthServer’s rules.
   - API processes request and may publish its own audit event.

3. **Audit Logging**
   - AuditWorker receives audit events from Service Bus.
   - AuditWorker stores events in immutable SQL Server database (or blob storage).

---

## Security Considerations
- **Separation of Concerns** – Each project handles a single responsibility.
- **Immutable Audit Trail** – Audit logs cannot be altered once stored.
- **Token-based Authentication** – Access tokens are short-lived; refresh tokens are securely hashed.
- **No Patient Authentication** – Only healthcare professionals log in.
- **Encrypted Communication** – All services use HTTPS/TLS.

---

## Future Enhancements
- Enterprise SSO integration via Azure AD B2C or Entra ID.
- Enhanced anomaly detection in AuditWorker.
- Self-healing health checks and Azure alerts.
- Automatic database failover support.
- Role-based access control (RBAC) service for fine-grained permissions.

---

## Related Documentation
- See `$README.md` in each project folder for details on setup, configuration, and usage.
