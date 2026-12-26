@echo off
chcp 65001 >nul
setlocal EnableDelayedExpansion
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
if not exist "%CSC%" goto nocsc

taskkill /f /im NotDefteri.exe >nul 2>&1
taskkill /f /im NotDefteriLauncher.exe >nul 2>&1

if not exist bin mkdir bin
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0makeicon.ps1" -Out "%~dp0bin\notdefteri.ico"

echo Derleniyor...
"%CSC%" /nologo /unsafe /target:winexe /optimize+ /platform:anycpu /codepage:65001 /out:bin\NotDefteri.exe /win32icon:bin\notdefteri.ico /win32manifest:src\app.manifest /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:Microsoft.CSharp.dll src\*.cs
if errorlevel 1 goto fail

echo Launcher derleniyor...
"%CSC%" /nologo /target:winexe /optimize+ /platform:anycpu /codepage:65001 /out:bin\NotDefteriLauncher.exe /win32icon:bin\notdefteri.ico launcher\Launcher.cs
if errorlevel 1 goto fail

echo.
echo Tamam: %~dp0bin\NotDefteri.exe
if "%NOPAUSE%"=="1" exit /b 0
pause
exit /b 0

:nocsc
echo .NET Framework 4 derleyicisi bulunamadi.
if "%NOPAUSE%"=="1" exit /b 1
pause
exit /b 1
:fail
echo Derleme basarisiz.
if "%NOPAUSE%"=="1" exit /b 1
pause
exit /b 1
