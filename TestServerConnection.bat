@echo off
cls
echo ===================================================
echo   Server Connection Test and Fix
echo ===================================================
echo.

echo Checking server connection...
echo.

REM Test if port 5000 is available
netstat -ano | findstr :5000 > nul
if %errorlevel% == 0 (
    echo [!] Port 5000 is already in use!
    echo.
    echo Options:
    echo 1. Stop the process using port 5000
    echo 2. Use a different port
    echo.
    
    echo Current processes using port 5000:
    netstat -ano | findstr :5000
    echo.
    
    set /p kill="Kill the process? (Y/N): "
    if /i "%kill%"=="Y" (
        for /f "tokens=5" %%a in ('netstat -ano ^| findstr :5000') do (
            taskkill /PID %%a /F
        )
        echo Process killed!
    )
) else (
    echo [OK] Port 5000 is available
)

echo.
echo ===================================================
echo   Testing .NET SDK
echo ===================================================
echo.

dotnet --version
if errorlevel 1 (
    echo [X] .NET SDK not found!
    echo Please install .NET 10 SDK
    pause
    exit /b 1
) else (
    echo [OK] .NET SDK is installed
)

echo.
echo ===================================================
echo   Checking Server Files
echo ===================================================
echo.

if exist "ServerExample\Hubs\ChatHub.cs" (
    echo [OK] ChatHub.cs found
) else (
    echo [X] ChatHub.cs NOT found
)

if exist "ServerExample\Program_Server.cs" (
    echo [OK] Program_Server.cs found
) else (
    echo [X] Program_Server.cs NOT found
)

echo.
echo ===================================================
echo   Connection Test Complete
echo ===================================================
echo.
echo If all checks passed, run RunServer.bat to start server
echo.

pause
