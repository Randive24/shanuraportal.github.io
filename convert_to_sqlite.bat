@echo off
echo ====================================================
echo  SHANURA PORTAL - CONVERTING TO SQLITE
echo ====================================================
echo.
echo 1. Cleaning up old migrations...
if exist "ShanuraPortal.Data\Migrations" rmdir /S /Q "ShanuraPortal.Data\Migrations"

echo.
echo 2. Building project...
dotnet build

echo.
echo 3. Creating NEW SQLite Migration...
dotnet ef migrations add InitialSQLite --project ShanuraPortal.Data --startup-project ShanuraPortal.Web

echo.
echo 4. Creating the database file (shanuraportal.db)...
dotnet ef database update --project ShanuraPortal.Data --startup-project ShanuraPortal.Web

echo.
echo DONE! You should now see 'shanuraportal.db' in your project.
pause
