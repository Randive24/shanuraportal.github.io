@echo off
cd "c:\Users\vihanga.randive\Documents\My Web Sites\Shanura Cargo Services"
dotnet build > build_output.txt 2>&1
dotnet ef migrations add SQLiteInitial --project ShanuraPortal.Data --startup-project ShanuraPortal.Web --output-dir SqliteMigrations >> build_output.txt 2>&1
