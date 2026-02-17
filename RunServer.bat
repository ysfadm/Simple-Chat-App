@echo off
cls
echo ===================================================
echo   SignalR Chat Server - Automatic Setup
echo ===================================================
echo.

REM Check if ChatServer directory exists
if exist "ChatServer" (
    echo ChatServer already exists. Cleaning up...
    cd ChatServer
    
    REM Delete old Program files to avoid conflicts
    if exist "Program.cs" del /f /q "Program.cs"
    if exist "ServerProgram.cs" del /f /q "ServerProgram.cs"
    
    echo.
    echo Copying new Program.cs...
    if exist "..\ServerExample\Program_Server.cs" (
        copy "..\ServerExample\Program_Server.cs" "Program.cs"
        echo - Program.cs updated
    ) else (
        echo X Error: Program_Server.cs not found!
        cd ..
        pause
        exit /b 1
    )
    
    goto START_SERVER
)

echo This script will create and run the SignalR server
echo.

echo.
echo Step 1: Creating ChatServer directory...
mkdir ChatServer
cd ChatServer

echo.
echo Step 2: Creating new web project...
dotnet new web -f net10.0

REM Remove the default Program.cs created by dotnet new
if exist "Program.cs" del /f /q "Program.cs"

echo.
echo Step 3: Adding SignalR package...
dotnet add package Microsoft.AspNetCore.SignalR.Core

echo.
echo Step 4: Creating Hubs directory...
mkdir Hubs

echo.
echo Step 5: Copying server files...

REM Copy ChatHub.cs
if exist "..\ServerExample\Hubs\ChatHub.cs" (
    copy "..\ServerExample\Hubs\ChatHub.cs" "Hubs\ChatHub.cs"
    echo - ChatHub.cs copied
) else (
    echo X Error: ChatHub.cs not found!
    cd ..
    pause
    exit /b 1
)

REM Copy Program.cs (from Program_Server.cs)
if exist "..\ServerExample\Program_Server.cs" (
    copy "..\ServerExample\Program_Server.cs" "Program.cs"
    echo - Program.cs copied
) else (
    echo X Error: Program_Server.cs not found!
    cd ..
    pause
    exit /b 1
)

echo.
echo Setup Complete!
echo.

:START_SERVER
echo ===================================================
echo   Starting SignalR Server...
echo ===================================================
echo.
echo Server will start on: http://localhost:5000
echo Hub endpoint: http://localhost:5000/chathub
echo.

dotnet run

if errorlevel 1 (
    echo.
    echo ===================================================
    echo   Server failed to start!
    echo ===================================================
    echo.
    echo Troubleshooting:
    echo 1. Port 5000 might be in use
    echo 2. Check .NET 10 SDK installation
    echo 3. Run: TestServerConnection.bat
    echo.
)

pause
