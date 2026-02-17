@echo off
color 0C
echo ========================================
echo   PORT 5000 CLEANUP TOOL
echo ========================================
echo.

echo Searching for processes using port 5000...
echo.

netstat -ano | findstr :5000 >nul
if %ERRORLEVEL% NEQ 0 (
    echo Port 5000 is already free!
    goto END
)

echo Processes using port 5000:
netstat -ano | findstr :5000
echo.

echo Do you want to close these processes? (Y/N)
set /p confirm=Choice: 

if /i "%confirm%" NEQ "Y" (
    echo Cancelled.
    goto END
)

echo.
echo Closing processes...

for /f "tokens=5" %%a in ('netstat -ano ^| findstr :5000') do (
    echo Closing Process ID %%a...
    taskkill /F /PID %%a 2>nul
    if errorlevel 1 (
        echo   ✗ Failed to close process %%a!
    ) else (
        echo   ✓ Process %%a closed!
    )
)

timeout /t 2 >nul

netstat -ano | findstr :5000 >nul
if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ========================================
    echo   ✓ PORT 5000 SUCCESSFULLY CLEANED!
    echo ========================================
) else (
    echo.
    echo ========================================
    echo   ✗ SOME PROCESSES STILL ACTIVE!
    echo ========================================
    echo   You may need to close them manually.
)

:END
echo.
pause
