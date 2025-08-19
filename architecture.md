# Architecture

Frontend Clients → Surescript.Api → Azure Service Bus → Surescript.AuditWorker → Audit Database
Surescript.Api → Operational Database

This data flow ensures:
- Separation of audit logs from PHI
- Reliable event-driven logging
- Clear role-based access and compliance support
