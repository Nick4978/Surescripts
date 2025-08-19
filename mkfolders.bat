@echo off
REM Create root solution folders
mkdir src
mkdir tests
mkdir docs
mkdir scripts
mkdir scripts\build
mkdir scripts\deploy

REM API project folders
mkdir src\Surescript.Api
mkdir src\Surescript.Api\Controllers
mkdir src\Surescript.Api\Filters
mkdir src\Surescript.Api\Configuration
mkdir src\Surescript.Api\Models
mkdir src\Surescript.Api\Audit

REM Azure Functions project folders
mkdir src\Surescript.Functions
mkdir src\Surescript.Functions\Functions
mkdir src\Surescript.Functions\Models
mkdir src\Surescript.Functions\Bindings

REM Core project folders
mkdir src\Surescript.Core
mkdir src\Surescript.Core\Entities
mkdir src\Surescript.Core\ValueObjects
mkdir src\Surescript.Core\Services
mkdir src\Surescript.Core\Interfaces
mkdir src\Surescript.Core\Exceptions

REM Infrastructure project folders
mkdir src\Surescript.Infrastructure
mkdir src\Surescript.Infrastructure\Surescripts
mkdir src\Surescript.Infrastructure\DrugDatabases
mkdir src\Surescript.Infrastructure\Persistence
mkdir src\Surescript.Infrastructure\Messaging
mkdir src\Surescript.Infrastructure\Configuration

REM Shared project folders
mkdir src\Surescript.Shared
mkdir src\Surescript.Shared\DTOs
mkdir src\Surescript.Shared\AuditEvents
mkdir src\Surescript.Shared\Constants
mkdir src\Surescript.Shared\Extensions

REM Audit Worker project folders
mkdir src\Surescript.AuditWorker
mkdir src\Surescript.AuditWorker\Consumers
mkdir src\Surescript.AuditWorker\Writers
mkdir src\Surescript.AuditWorker\Configuration

REM Seeding & Scripts project folders
mkdir src\Surescript.Seeding
mkdir src\Surescript.Seeding\SeedData
mkdir src\Surescript.Seeding\Scripts

REM Tests project folders
mkdir tests\Surescript.Tests
mkdir tests\Surescript.Tests\Unit
mkdir tests\Surescript.Tests\Integration
mkdir tests\Surescript.Tests\AuditPipelineTests

REM Docs folders
mkdir docs\OpenAPI
mkdir docs\Architecture

echo Folder structure created successfully.
pause
