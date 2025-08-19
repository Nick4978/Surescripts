# Ensure script stops on error
$ErrorActionPreference = "Stop"

# Always start in the folder where this script is located
Set-Location $PSScriptRoot

# Define root solution name
$solutionName = "SurescriptsIntegration"
$srcDir = "src"
$testsDir = "tests"
$docsDir = "docs"
$scriptsDir = "scripts"

Write-Host "Creating folder structure..."
New-Item -ItemType Directory -Force -Path $srcDir
New-Item -ItemType Directory -Force -Path $testsDir
New-Item -ItemType Directory -Force -Path "$docsDir/OpenAPI"
New-Item -ItemType Directory -Force -Path "$docsDir/Architecture"
New-Item -ItemType Directory -Force -Path "$scriptsDir/build"
New-Item -ItemType Directory -Force -Path "$scriptsDir/deploy"

Write-Host "Creating solution (forcing overwrite if exists)..."
dotnet new sln -n $solutionName --force

Write-Host "Creating main projects..."
dotnet new webapi    -n "$solutionName.Api"            -o "$srcDir/$solutionName.Api" --force
dotnet new classlib  -n "$solutionName.Core"           -o "$srcDir/$solutionName.Core" --force
dotnet new classlib  -n "$solutionName.Infrastructure" -o "$srcDir/$solutionName.Infrastructure" --force
dotnet new classlib  -n "$solutionName.Shared"         -o "$srcDir/$solutionName.Shared" --force
dotnet new worker    -n "$solutionName.AuditWorker"    -o "$srcDir/$solutionName.AuditWorker" --force
dotnet new console   -n "$solutionName.Seeding"        -o "$srcDir/$solutionName.Seeding" --force
dotnet new xunit     -n "$solutionName.Tests"          -o "$testsDir/$solutionName.Tests" --force

Write-Host "Checking for Azure Functions template..."
$templateList = dotnet new list func | Out-String

if ($templateList -match "Azure Functions") {
    Write-Host "Azure Functions template found. Creating Functions project..."
    dotnet new func -n "$solutionName.Functions" -o "$srcDir/$solutionName.Functions" --worker-runtime dotnet-isolated --force
} else {
    Write-Warning "Azure Functions template not found. Creating Worker Service placeholder instead..."
    dotnet new worker -n "$solutionName.Functions" -o "$srcDir/$solutionName.Functions" --force
    Write-Warning "To use Azure Functions later, run:"
    Write-Warning "  dotnet new install Microsoft.Azure.Functions.Templates"
    Write-Warning "Then delete src/$solutionName.Functions and recreate with dotnet new func."
}

Write-Host "Adding projects to solution..."
dotnet sln "$solutionName.sln" add `
    "$srcDir/$solutionName.Api/$solutionName.Api.csproj" `
    "$srcDir/$solutionName.Core/$solutionName.Core.csproj" `
    "$srcDir/$solutionName.Infrastructure/$solutionName.Infrastructure.csproj" `
    "$srcDir/$solutionName.Shared/$solutionName.Shared.csproj" `
    "$srcDir/$solutionName.AuditWorker/$solutionName.AuditWorker.csproj" `
    "$srcDir/$solutionName.Seeding/$solutionName.Seeding.csproj" `
    "$testsDir/$solutionName.Tests/$solutionName.Tests.csproj" `
    "$srcDir/$solutionName.Functions/$solutionName.Functions.csproj"

Write-Host "Adding project references..."
dotnet add "$srcDir/$solutionName.Api/$solutionName.Api.csproj" reference `
    "$srcDir/$solutionName.Core/$solutionName.Core.csproj" `
    "$srcDir/$solutionName.Infrastructure/$solutionName.Infrastructure.csproj"

dotnet add "$srcDir/$solutionName.Functions/$solutionName.Functions.csproj" reference `
    "$srcDir/$solutionName.Core/$solutionName.Core.csproj" `
    "$srcDir/$solutionName.Infrastructure/$solutionName.Infrastructure.csproj"

dotnet add "$srcDir/$solutionName.AuditWorker/$solutionName.AuditWorker.csproj" reference `
    "$srcDir/$solutionName.Shared/$solutionName.Shared.csproj"

dotnet add "$srcDir/$solutionName.Infrastructure/$solutionName.Infrastructure.csproj" reference `
    "$srcDir/$solutionName.Shared/$solutionName.Shared.csproj"

Write-Host ""
Write-Host "====================================="
Write-Host "Scaffolding complete!"
Write-Host "Solution: $solutionName.sln"
Write-Host "====================================="
Write-Host "If you want full Azure Functions support later, run:"
Write-Host "  dotnet new install Microsoft.Azure.Functions.Templates"
Write-Host "Then delete src/$solutionName.Functions and recreate with dotnet new func."
