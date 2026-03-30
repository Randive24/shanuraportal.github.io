@echo off
cd "c:\Users\vihanga.randive\Documents\My Web Sites\Shanura Cargo Services"
dotnet build > ef_log.txt 2>&1
dotnet ef migrations add InvoiceModule --project ShanuraPortal.Data --startup-project ShanuraPortal.Web --output-dir SqliteMigrations >> ef_log.txt 2>&1
dotnet ef database update --project ShanuraPortal.Data --startup-project ShanuraPortal.Web >> ef_log.txt 2>&1
