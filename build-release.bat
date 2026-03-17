@echo off
setlocal

set PROJECT_DIR=%~dp0src\AnShellOpenPP
set RELEASE_DIR=%~dp0release

echo [1/3] Building Release...
dotnet build "%PROJECT_DIR%\AnShellOpenPP.csproj" -c Release -nologo
if errorlevel 1 (
    echo Build FAILED.
    exit /b 1
)

echo [2/3] Preparing release directory...
if exist "%RELEASE_DIR%" rd /s /q "%RELEASE_DIR%"
mkdir "%RELEASE_DIR%"

:: Copy build output (exe, dlls, etc.)
xcopy "%PROJECT_DIR%\bin\Release\net48\*" "%RELEASE_DIR%\" /s /e /y /q >nul

echo [3/3] Done!
echo.
echo Release output: %RELEASE_DIR%
echo You can run: %RELEASE_DIR%\AnShellOpenPP.exe

ping 127.1 
