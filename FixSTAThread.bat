@echo off
echo Fixing STAThread error...
echo.

REM Create new Program.cs content
(
echo using Simple_Chat_App.Forms;
echo.
echo namespace Simple_Chat_App
echo {
echo     internal static class Program
echo     {
echo         [STAThread]
echo         static void Main^(^)
echo         {
echo             ApplicationConfiguration.Initialize^(^);
echo.            
echo             using ^(var launcher = new LauncherForm^(^)^)
echo             {
echo                 var result = launcher.ShowDialog^(^);
echo.                
echo                 if ^(result == DialogResult.OK ^&^& launcher.ShouldOpenChat^)
echo                 {
echo                     Application.Run^(new Form1^(^)^);
echo                 }
echo             }
echo         }
echo     }
echo }
) > Program.cs.new

REM Backup old file
if exist "Program.cs" (
    copy /Y "Program.cs" "Program.cs.backup" >nul
    echo Old Program.cs backed up
)

REM Replace with new file
move /Y "Program.cs.new" "Program.cs" >nul

echo.
echo [OK] Program.cs fixed!
echo.
echo Building...
dotnet build

if errorlevel 1 (
    echo.
    echo [ERROR] Build failed!
    echo Restoring backup...
    if exist "Program.cs.backup" (
        move /Y "Program.cs.backup" "Program.cs" >nul
        echo Backup restored
    )
) else (
    echo.
    echo [OK] Build successful!
    if exist "Program.cs.backup" (
        del "Program.cs.backup"
    )
)

echo.
pause
