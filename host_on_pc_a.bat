@echo off
title SHANURA PORTAL - HOSTING ON PC A
echo ----------------------------------------------------
echo  MIGRATION CHECKLIST:
echo  1. Port 5099 must be OPEN in Firewall.
echo  2. SQL Server 2014 must be INSTALLED.
echo  3. .NET 8.0 SDK must be INSTALLED.
echo ----------------------------------------------------
echo starting server...
cd /d "%~dp0ShanuraPortal.Web"
dotnet run --urls "http://0.0.0.0:5099" --environment Production
pause
