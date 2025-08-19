# Surescript.AuthServer

## Current Status
![Coverage](docs/coverage-badge.svg)

## Overview
The **Surescript.AuthServer** is the centralized authentication and authorization service for the Surescript Integration Platform. It authenticates **providers/clinic staff only** (no patient logins), issues tokens, and audits every auth-related action for HIPAA and Surescripts compliance.

**Key responsibilities**
- Validate identities (Firebase ID tokens, username/password; Passkeys planned)
- Issue short‑lived JWT access tokens and long‑lived refresh tokens
- Persist/validate/revoke refresh tokens (SQL-backed or distributed with in-memory fallback)
- Publish detailed audit events to Azure Service Bus
- Provide health endpoints for ops readiness

---

## Role in the Solution
- **Surescript.Api** uses AuthServer‑issued JWTs to authorize API calls.
- **Surescript.AuditWorker** consumes AuthServer audit events and writes to the immutable audit store.
- **Surescript.Shared** provides common models like `AuditEvent`, enums, and `IAuditService`.

**Separation of concerns**
- AuthServer state (users, refresh tokens) is isolated from PHI.
- Audit storage is isolated from Auth storage.

---

## Authentication & Token Flows

1) **Login**
- Client sends Firebase ID token or username/password.
- AuthServer validates credentials (e.g., via `FirebaseAuthService`).
- On success, issues:
  - Access token (JWT, short lifetime)
  - Refresh token (opaque, stored hashed if persisted)

2) **Refresh**
- Client submits refresh token.
- AuthServer validates it and returns new access+refresh tokens.
- Old refresh tokens are rotated/revoked per policy.

3) **Revocation**
- Admin or system can revoke a user’s refresh tokens (by user or token).

4) **Verification**
- Downstream services can call verify endpoint or validate JWT locally with configured keys.

**Auditing**
- Every step above (success or failure) publishes an `AuditEvent` with:
  - `TimestampUtc`, `OutcomeCode`, `FailureReason` (if any)
  - `Category` (Auth/Token), `Action` (PasswordLogin, TokenIssue, etc.), `Provider`
  - Request metadata (IP, UserAgent), `CorrelationId`
  - Token metadata (type, expiry)
  - Small `Meta` dictionary (no PHI)

---

## Token Service Options
- `SqlTokenService` → Refresh tokens stored in SQL Server (recommended for prod)
- `DistributedTokenService` → Prefers SQL, falls back to in-memory (dev-friendly)
- `JwtTokenService` → Stateless; no refresh token persistence (revocation by expiry only)

Configure via `TokenServiceType` in settings: `Sql`, `Distributed`, or `Jwt`.

---

## Configuration

**Settings (example)**
    {
      "ConnectionStrings": {
        "TokenDatabase": "Server=...;Database=AuthTokens;User Id=...;Password=...;TrustServerCertificate=True"
      },
      "TokenServiceType": "Sql",
      "Jwt": {
        "Secret": "<your-HS256-secret>",
        "Issuer": "Surescript.AuthServer",
        "Audience": "Surescript.Api",
        "AccessTokenLifetimeMinutes": 15,
        "RefreshTokenLifetimeDays": 30
      },
      "Firebase": {
        "ProjectId": "<firebase-project-id>",
        "CredentialPath": "C:\\secrets\\firebase-admin.json"
      },
      "Cors": {
        "AllowedOrigins": [ "https://your-frontend.example.com" ]
      },
      "Audit": {
        "ServiceBusConnection": "Endpoint=sb://...;",
        "QueueName": "audit-events"
      }
    }

> Use environment‑specific files or environment variables in production. Never commit secrets.

---

## Endpoints (typical)
- POST `/api/auth/password/login` → username/password
- POST `/api/auth/firebase/login` → exchange Firebase ID token
- POST `/api/auth/passkey/*` → passkey registration/login (future-ready stubs)
- POST `/api/auth/tokens/refresh` → refresh tokens
- POST `/api/auth/tokens/revoke` → revoke refresh tokens
- POST `/api/auth/tokens/verify` → validate access token
- GET  `/health/audit` (optional) → audit path liveness (SB send test)
- GET  `/swagger` (dev) → OpenAPI UI

Exact routes may vary with your controller attributes; keep Swagger enabled for discovery in dev.

---

## Running Locally

**Prereqs**
- .NET 9 SDK
- SQL Server (local or Azure SQL)
- Optional: Azure Service Bus (for end‑to‑end audit flow; tests can mock it)

**Migrate DB (tokens)**
    dotnet ef database update --project src/Surescript.AuthServer

**Run**
    dotnet run --project src/Surescript.AuthServer

**Smoke test**
- Hit `/swagger` and exercise login → confirm token issuance
- Check that an audit event was published (if SB configured) or logged via mock in tests

---

## Health, Logging, and Errors
- Global exception middleware logs unhandled errors and publishes a minimal `AuditEvent` (`Category=System`, `Action=UnhandledException`).
- Add a queue health endpoint that attempts a short‑TTL test message to Service Bus to prove end‑to‑end connectivity.
- Prefer structured logs with correlation IDs flowing from ingress through audit.

---

## Security & Compliance Notes
- **No patient accounts** — only providers/clinic staff authenticate here.
- **No PHI in audit** — audit contains metadata only; never payloads with PHI.
- **Least privilege** — AuthServer can *send* to audit queue; cannot write to audit DB.
- **Refresh token hygiene** — store hashed; rotate on use; expire aggressively.
- **Clock & timezones** — always use UTC for timestamps and expiry calculations.

---

## Testing

**Unit tests (examples in Surescript.Tests)**
- Token claim shape and disabled‑user guard
- EF mapping and JSON `Meta` round‑trip (SQLite in‑memory)
- Controller → Audit contract (success and failure paths) via fake `IAuditService`

**GitHub Actions**
- Matrix on Ubuntu/Windows, coverage, HTML report artifact, and auto‑updated badge at `docs/coverage-badge.svg`.

---

## Roadmap
- Passkey (WebAuthn) when .NET 10 APIs are GA
- Enterprise SSO (Entra ID/Okta) adapters
- Advanced anomaly detection and lockout policies
- Key rotation and BYOK (per‑tenant) options
- Hardening for multi‑region and blue/green deployments

---

## Caveats
- `JwtTokenService` has no server‑side revocation; rely on short access token lifetimes.
- `DistributedTokenService` in-memory fallback loses refresh tokens on process restart (dev only).
- Ensure CORS and allowed origins are scoped tightly for production.

---

## Ownership & Contacts
- **Service Owners:** Platform/Identity Team
- **Security/Compliance:** Security Office
- **On‑call:** Refer to internal runbook and incident rotation
