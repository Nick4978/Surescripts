# Surescript.AuthServer

## Overview
The **Surescript.AuthServer** is the dedicated authentication and authorization gateway for the Surescript solution.  
It is responsible for verifying user credentials, issuing access tokens, validating incoming requests, and ensuring all authentication activities are **audited** in compliance with **HIPAA** and **Surescripts** security requirements.

Unlike the public API, the AuthServer’s endpoints are restricted to authorized healthcare professionals (doctors, clinics, and staff). **No patient logins are ever supported.**

---

## Responsibilities

- **Authenticate users** via multiple providers:
  - Firebase (Google, Apple, email/password, etc.)
  - Passkeys
  - Future support for enterprise SSO / OAuth providers
- **Issue tokens** (access, refresh, ID) with configurable lifetimes.
- **Validate tokens** for both AuthServer and API requests.
- **Revoke tokens** when necessary.
- **Audit every authentication-related action**, successful or failed.
- **Integrate with Azure Service Bus** to asynchronously send audit events to the `Surescript.AuditWorker`.

---

## How It Works

1. **Login Flow**
   - Client submits credentials (Firebase ID token, passkey, or username/password).
   - AuthServer validates credentials via the configured provider.
   - On success:
     - Issues a JWT access token and optionally a refresh token.
     - Publishes an `AuditEvent` with details (user, method, outcome, token type, expiry).
   - On failure:
     - Publishes an `AuditEvent` with failure reason.
     - Returns a sanitized error to the client.

2. **Token Validation**
   - Incoming API requests provide an `Authorization: Bearer {token}` header.
   - AuthServer validates:
     - Signature
     - Expiration
     - Audience/issuer claims
   - On success, returns user identity for downstream authorization.
   - On failure, audits the failed attempt.

3. **Auditing**
   - All significant actions (login attempts, token refresh, token revocation, password validation, unhandled exceptions) are sent to Azure Service Bus.
   - Audit payload includes:
     - Timestamp
     - User (if any)
     - IP address & user agent
     - Outcome (success/failure)
     - Failure reason (if applicable)
     - Token metadata
     - Correlation ID

---

## Key Components

- `FirebaseAuthService`  
  Handles Firebase token verification and user profile retrieval.

- `JwtTokenService`  
  Issues and validates JWT tokens using the configured signing key.

- `ExceptionHandlingMiddleware`  
  Captures unhandled exceptions, logs them, and publishes system audit events.

- `IAuditService`  
  Abstraction for publishing audit events to the Azure Service Bus.

- `AuditEvent` (Shared)  
  DTO representing the standard audit event schema.

---

## Relationships with Other Projects

- **Surescript.API**  
  Relies on AuthServer for token validation and authentication.  
  Delegates user authentication entirely to AuthServer.

- **Surescript.AuditWorker**  
  Consumes all audit events published by AuthServer (via Service Bus) and stores them in SQL Server.

- **Surescript.Shared**  
  Provides the shared `AuditEvent` model and `IAuditService` interface for consistent logging.

---

## Deployment & Configuration

### Environment Variables / appsettings.json

```json
{
  "Jwt": {
    "Secret": "super-secret-key",
    "Issuer": "Surescript.AuthServer",
    "Audience": "Surescript.API",
    "AccessTokenLifetimeMinutes": 15,
    "RefreshTokenLifetimeDays": 7
  },
  "Firebase": {
    "ProjectId": "your-firebase-project-id"
  },
  "ServiceBus": {
    "ConnectionString": "Endpoint=sb://...;SharedAccessKeyName=...;SharedAccessKey=...",
    "QueueName": "audit-events"
  }
}
```

---

## Security Considerations

- **Immutable Audit Trail**  
  All authentication events must be logged and cannot be deleted or altered.

- **HIPAA/Surescripts Compliance**  
  No PHI is stored in audit events; only metadata needed for security review.

- **Isolation**  
  AuthServer is a separate deployable unit from the API to reduce attack surface.

- **Token Lifetimes**  
  Configurable, with shorter access token validity for enhanced security.

---

## Future Enhancements

- Support for **Azure AD B2C** or **Entra ID** for enterprise login.
- MFA enforcement for high-risk accounts.
- Rate limiting and anomaly detection for login attempts.
- Audit event encryption at rest and in transit.
- Automated detection of suspicious login activity.

---