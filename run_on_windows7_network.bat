@echo off
echo ====================================================
echo  SHANURA CARGO SERVICES - NETWORK SERVER (Windows 7)
echo ====================================================
echo.
echo Make sure PC A's firewall has Port 5099 OPEN.
echo.
cd /d "c:\Users\vihanga.randive\Documents\My Web Sites\Shanura Cargo Services\ShanuraPortal.Web"
dotnet run --urls "http://0.0.0.0:5099" --environment Production
pause
