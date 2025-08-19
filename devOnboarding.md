# Developer Onboarding Checklist

Welcome to the Surescript Integration Platform team!  
Follow this checklist to get your development environment ready and understand the workflow.

---

## 1. Accounts & Access
- [ ] Request GitHub access to the project repository.
- [ ] Request Azure access (Service Bus, SQL Database if applicable).
- [ ] Request role-based credentials for local API testing (JWT or API keys when implemented).

---

## 2. Install Required Tools
- [ ] Install **.NET 9 SDK** (verify with `dotnet --version`).
- [ ] Install **Visual Studio 2022** or **VS Code** with C# extension.
- [ ] Install **SQL Server** (Developer Edition or Docker).
- [ ] Install **Azure CLI** (optional, for cloud interactions).
- [ ] Install **Postman** or **REST Client** for API testing.
- [ ] Install **Git**.

---

## 3. Clone the Repository
- [ ] Run:  
      git clone <repo-url>
- [ ] Open the solution in Visual Studio.

---

## 4. Configure Databases
- [ ] Choose environment:
    - Local SQL Server
    - Azure SQL (if you have access)
- [ ] Edit `appsettings.Development.json`:
    - Database:Provider = SqlServer
    - Database:Active = Default (local) or Azure (cloud)
- [ ] Run migrations:  
      dotnet ef database update --project src/Surescript.AuditWorker

---

## 5. Run Services
- [ ] Run API:  
      dotnet run --project src/Surescript.Api
- [ ] Run Audit Worker:  
      dotnet run --project src/Surescript.AuditWorker
- [ ] Verify Swagger is available at:  
      https://localhost:5001/swagger

---

## 6. Test Audit Flow
- [ ] Make a sample API request (e.g., `POST /api/prescriptions`).
- [ ] Confirm audit log event appears in the Audit database.

---

## 7. Understand Solution Structure
- **Surescript.Api** → Handles API endpoints.
- **Surescript.AuditWorker** → Processes audit events and writes them to a separate DB.
- **Consumers** → Queue readers.
- **Writers** → Audit DB writers.
- **Configuration** → Environment switching for DB connections.

---

## 8. Optional Tools
- [ ] Install **Docker Desktop** (for local SQL container).
- [ ] Install **Azure Data Studio** (for easy DB queries).
- [ ] Install **Visual Studio Code** for lightweight edits.

---

## 9. Questions?
- Contact the lead backend developer for environment issues.
- Contact the frontend team for integration testing.
- Contact the compliance team for role-based access details.
