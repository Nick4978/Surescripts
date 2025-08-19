@echo off
REM Add Surescript.DoctorVerification project
dotnet new webapi -n Surescript.DoctorVerification -o src/Surescript.DoctorVerification --framework net9.0

REM Create folders
mkdir src\Surescript.DoctorVerification\Services
mkdir src\Surescript.DoctorVerification\Models
mkdir src\Surescript.DoctorVerification\Configuration

REM Add project to solution
dotnet sln add src/Surescript.DoctorVerification/Surescript.DoctorVerification.csproj

echo Project Surescript.DoctorVerification created and added to solution.
