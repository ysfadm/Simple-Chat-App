@echo off
color 0A
cls
echo.
echo    ╔════════════════════════════════════════════════════════╗
echo    ║                                                        ║
echo    ║     REAL-TIME CHAT APPLICATION - QUICK START          ║
echo    ║                                                        ║
echo    ╚════════════════════════════════════════════════════════╝
echo.
echo.
echo    Choose an option:
echo.
echo    1. Test Server Connection
echo    2. Start Server (New Window)
echo    3. Start Client
echo    4. Start Both (Recommended)
echo    5. Fix Port Issues
echo    6. Exit
echo.
set /p choice="    Enter your choice (1-6): "

if "%choice%"=="1" goto TEST
if "%choice%"=="2" goto SERVER
if "%choice%"=="3" goto CLIENT
if "%choice%"=="4" goto BOTH
if "%choice%"=="5" goto FIXPORT
if "%choice%"=="6" goto EXIT

echo    Invalid choice!
pause
goto START

:TEST
echo.
echo    Running connection test...
call TestServerConnection.bat
goto END

:SERVER
echo.
echo    Starting Server in new window...
start cmd /k "color 0B && RunServer.bat"
echo    Server window opened!
timeout /t 2 >nul
goto END

:CLIENT
echo.
echo    Starting Client...
call RunClient.bat
goto END

:BOTH
echo.
echo    ========================================
echo     SMART START - SERVER + CLIENT
echo    ========================================
echo.
echo    [1/4] Checking if port 5000 is available...

REM Port 5000 kontrolü
netstat -ano | findstr :5000 >nul
if %ERRORLEVEL% EQU 0 (
    echo    Port 5000 is in use! Cleaning...
    call FixPortInUse.bat
    timeout /t 2 >nul
)

echo    [2/4] Starting Server in new window...
start "Chat Server" cmd /k "color 0B && cd ServerExample && dotnet run"

echo    [3/4] Waiting for server to be ready...
echo.

REM Akıllı bekleme - Server hazır olana kadar bekle (max 30 saniye)
set /a counter=0
:WAIT_LOOP
netstat -ano | findstr :5000 >nul
if %ERRORLEVEL% EQU 0 (
    echo    ✓ Server is ready on port 5000!
    goto START_CLIENT
)

set /a counter+=1
if %counter% GEQ 30 (
    echo.
    echo    ✗ Server failed to start after 30 seconds!
    echo    Please check the server window for errors.
    pause
    goto END
)

echo    Waiting... (%counter%/30 seconds^)
timeout /t 1 >nul
goto WAIT_LOOP

:START_CLIENT
echo.
echo    [4/4] Starting Client...
timeout /t 2 >nul
call RunClient.bat
goto END

:FIXPORT
echo.
echo    Cleaning port 5000...
call FixPortInUse.bat
pause
goto START

:END
echo.
echo    Press any key to return to menu or close window...
pause >nul
cls
goto START

:EXIT
echo.
echo    Goodbye!
timeout /t 1 >nul
exit
