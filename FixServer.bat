@echo off
cls
echo ===================================================
echo   Quick Fix - Server Setup
echo ===================================================
echo.
echo This will fix the "CS8802" error
echo.

REM Check if ChatServer exists
if not exist "ChatServer" (
    echo ChatServer directory not found!
    echo Please run RunServer.bat first
    pause
    exit /b 1
)

echo Fixing duplicate Program files...
cd ChatServer

REM Remove all Program files
if exist "Program.cs" (
    del /f /q "Program.cs"
    echo - Deleted old Program.cs
)

if exist "ServerProgram.cs" (
    del /f /q "ServerProgram.cs"
    echo - Deleted ServerProgram.cs
)

REM Copy the correct Program.cs
if exist "..\ServerExample\Program_Server.cs" (
    copy "..\ServerExample\Program_Server.cs" "Program.cs"
    echo - Copied new Program.cs
    echo.
    echo [OK] Fix applied successfully!
) else (
    echo [ERROR] Program_Server.cs not found!
    cd ..
    pause
    exit /b 1
)

echo.
echo Testing build...
dotnet build

if errorlevel 1 (
    echo.
    echo [ERROR] Build failed!
    echo Please check the error messages above
) else (
    echo.
    echo [OK] Build successful!
    echo.
    echo You can now run the server with:
    echo   cd ChatServer
    echo   dotnet run
)

cd ..
echo.
pause
