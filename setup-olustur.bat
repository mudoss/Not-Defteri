@echo off
chcp 65001 >nul
setlocal EnableDelayedExpansion
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
if not exist "%CSC%" goto nocsc

rem 1) Ana uygulamayi derle (NotDefteri.exe + NotDefteriLauncher.exe)
set NOPAUSE=1
call "%~dp0build.bat"
set NOPAUSE=
if errorlevel 1 goto fail
if not exist bin\NotDefteri.exe goto fail
if not exist bin\NotDefteriLauncher.exe goto fail

rem 2) Kurulum programini derle (setup\Setup.cs)
rem    NotDefteri.exe ve NotDefteriLauncher.exe kendi icine gomulur.
echo.
echo Kurulum programi derleniyor...
if not exist bin\notdefteri.ico powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0makeicon.ps1" -Out "%~dp0bin\notdefteri.ico"
set RES=
if exist bin\NotDefteri.exe set "RES=!RES! /resource:bin\NotDefteri.exe,NotDefteri.exe"
if exist bin\NotDefteriLauncher.exe set "RES=!RES! /resource:bin\NotDefteriLauncher.exe,NotDefteriLauncher.exe"

"%CSC%" /nologo /target:winexe /optimize+ /platform:anycpu /codepage:65001 /out:NotDefteri-Setup.exe /win32icon:bin\notdefteri.ico /win32manifest:setup\app.manifest /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll !RES! setup\Setup.cs
if errorlevel 1 goto fail
if not exist NotDefteri-Setup.exe goto fail

echo.
echo Tamam: %~dp0NotDefteri-Setup.exe
pause
exit /b 0

:nocsc
echo .NET Framework 4 derleyicisi bulunamadi.
pause
exit /b 1
:fail
echo Kurulum derlemesi basarisiz.
pause
exit /b 1
