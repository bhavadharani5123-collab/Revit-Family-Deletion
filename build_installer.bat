@echo off
setlocal
echo ========================================================
echo  Family Deletion Tool - Build ^& Package Installer
echo ========================================================

echo.
echo [1/5] Building Release for Revit 2024...
dotnet build "Family_Deletion\Family_Deletion.csproj" -c Release.R24 -p:PublishAddin=true -p:DeployAddin=false --nologo
if errorlevel 1 goto :error

echo.
echo [2/5] Building Release for Revit 2025...
dotnet build "Family_Deletion\Family_Deletion.csproj" -c Release.R25 -p:PublishAddin=true -p:DeployAddin=false --nologo
if errorlevel 1 goto :error

echo.
echo [3/5] Building Release for Revit 2026...
dotnet build "Family_Deletion\Family_Deletion.csproj" -c Release.R26 -p:PublishAddin=true -p:DeployAddin=false --nologo
if errorlevel 1 goto :error

echo.
echo [4/5] Building Release for Revit 2027...
dotnet build "Family_Deletion\Family_Deletion.csproj" -c Release.R27 -p:PublishAddin=true -p:DeployAddin=false --nologo
if errorlevel 1 goto :error

echo.
echo [5/5] Compiling Inno Setup Installer...
set ISCC="%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe"
if exist %ISCC% goto :compile

set ISCC="%ProgramFiles%\Inno Setup 6\ISCC.exe"
if exist %ISCC% goto :compile

set ISCC="C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
if exist %ISCC% goto :compile

echo [ERROR] Inno Setup compiler (ISCC.exe) not found.
echo Please compile Family_Deletion_Installer.iss manually in Inno Setup.
goto :done

:compile
%ISCC% "Family_Deletion_Installer.iss"
if errorlevel 1 goto :error

echo.
echo ========================================================
echo  SUCCESS: Installer created!
echo ========================================================
goto :done

:error
echo.
echo [ERROR] Build failed! Check messages above.
exit /b 1

:done
