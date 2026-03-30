@echo off
cd "c:\Users\vihanga.randive\Documents\My Web Sites\Shanura Cargo Services"
rmdir /s /q "ShanuraPortal.Data\Migrations"
dotnet clean
dotnet build
dotnet ef migrations add SQLiteInitial --project "ShanuraPortal.Data" --startup-project "ShanuraPortal.Web"
