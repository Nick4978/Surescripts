# Compliance Guide

## Audit Logging
- Every API request triggers an audit event.
- Events are sent to Azure Service Bus queue audit-logs.
- Surescript.AuditWorker persists events in audit database (separate from operational DB).

## Access Control
- /api/auditlogs endpoint:
  - Restricted to users with ComplianceOfficer role.
- Audit log database:
  - Append-only design (no UPDATE/DELETE).
  - Access separated from PHI database.

## Retention
- Audit logs retained for 6 years (configurable).
- Retention policy to be reviewed with compliance team.

## HIPAA Considerations
- Audit database and operational database are separate to minimize unauthorized PHI access.
- All data encrypted at rest and in transit.
- All access to audit logs is itself audited.
