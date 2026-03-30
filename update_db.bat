@echo off
cd "c:\Users\vihanga.randive\Documents\My Web Sites\Shanura Cargo Services"
dotnet ef migrations add InvoiceModule --project ShanuraPortal.Data --startup-project ShanuraPortal.Web --output-dir SqliteMigrations
