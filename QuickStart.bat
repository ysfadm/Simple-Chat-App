@echo off
color 0E
echo ================================================
echo   QUICK START - AUTOMATIC SERVER + CLIENT
echo ================================================
echo.
echo This will:
echo   1. Clean port 5000 if needed
echo   2. Start server and wait until ready
echo   3. Automatically start client
echo.
echo Starting in 3 seconds... (Press Ctrl+C to cancel)
timeout /t 3

REM Clean port if in use
netstat -ano | findstr :5000 >nul
if %ERRORLEVEL% EQU 0 (
    echo Cleaning port 5000...
    for /f "tokens=5" %%a in ('netstat -ano ^| findstr :5000') do taskkill /F /PID %%a 2>nul
    timeout /t 1 >nul
)

REM Start server
echo Starting server...
start "Chat Server" cmd /k "color 0B && cd ServerExample && dotnet run"

REM Wait for server to be ready
set /a counter=0
:WAIT
netstat -ano | findstr :5000 >nul
if %ERRORLEVEL% EQU 0 goto READY
set /a counter+=1
if %counter% GEQ 30 (
    echo Server failed to start!
    pause
    exit
)
timeout /t 1 >nul
goto WAIT

:READY
echo Server ready! Starting client...
timeout /t 2 >nul
dotnet run

echo.
echo All done! Press any key to close...
pause >nul
