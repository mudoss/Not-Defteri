<#
  Not Defteri - build & install script (Windows 10, no extra downloads).
  Compiles with the C# compiler that ships with .NET Framework 4.x, then (optionally)
  hooks notepad.exe through Image File Execution Options.

  .\build.ps1                    interactive menu
  .\build.ps1 -Shell Apply       build + install + hook
  .\build.ps1 -Shell Revert      restore the original Notepad
  .\build.ps1 -NoBuild -Shell Clean   revert and delete the install folder
#>
param(
    [ValidateSet('', 'Apply', 'Revert', 'Cancel', 'Clean')][string]$Shell = '',
    [switch]$NoBuild
)
$ErrorActionPreference = 'Stop'

$Root       = Split-Path -Parent $MyInvocation.MyCommand.Path
$Bin        = Join-Path $Root 'bin'
$InstallDir = Join-Path $env:ProgramFiles 'NotDefteri'
$Launcher   = Join-Path $InstallDir 'NotDefteriLauncher.exe'
$Hook       = '"' + $Launcher + '"'
$IfeoKeys   = @(
    'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\notepad.exe',
    'HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\notepad.exe'
)

function Test-Admin {
    ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole(
        [Security.Principal.WindowsBuiltInRole]::Administrator)
}

function New-AppIcon([string]$path) {
    Add-Type -AssemblyName System.Drawing
    $bmp = New-Object System.Drawing.Bitmap 256, 256
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = 'AntiAlias'
    $g.Clear([System.Drawing.Color]::Transparent)
    $page   = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(45, 45, 48))
    $band   = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(76, 194, 255))
    $line   = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(212, 212, 212))
    $edge   = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(110, 110, 110)), 6
    $g.FillRectangle($page, 40, 16, 176, 224)
    $g.DrawRectangle($edge, 40, 16, 176, 224)
    $g.FillRectangle($band, 43, 19, 170, 38)
    foreach ($y in 84, 118, 152, 186) { $g.FillRectangle($line, 66, $y, 124, 12) }
    $g.Dispose()
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $png = $ms.ToArray()
    $fs = [System.IO.File]::Create($path)
    $bw = New-Object System.IO.BinaryWriter $fs
    $bw.Write([uint16]0); $bw.Write([uint16]1); $bw.Write([uint16]1)
    $bw.Write([byte]0); $bw.Write([byte]0); $bw.Write([byte]0); $bw.Write([byte]0)
    $bw.Write([uint16]1); $bw.Write([uint16]32)
    $bw.Write([uint32]$png.Length); $bw.Write([uint32]22)
    $bw.Write($png)
    $bw.Close(); $bmp.Dispose()
}

function Invoke-Build {
    $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if (-not (Test-Path $csc)) { $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
    if (-not (Test-Path $csc)) { throw 'csc.exe (.NET Framework 4.x) was not found.' }
    New-Item -ItemType Directory -Force $Bin | Out-Null
    $ico = Join-Path $Bin 'notdefteri.ico'
    New-AppIcon $ico
    $src = @(Get-ChildItem (Join-Path $Root 'src') -Filter *.cs | ForEach-Object { $_.FullName })
    Write-Host 'Compiling NotDefteri.exe ...'
    & $csc /nologo /optimize+ /debug- /target:winexe /codepage:65001 "/out:$Bin\NotDefteri.exe" "/win32icon:$ico" `
        "/win32manifest:$Root\src\app.manifest" /r:System.dll /r:System.Core.dll /r:System.Drawing.dll `
        /r:System.Windows.Forms.dll $src
    if ($LASTEXITCODE -ne 0) { throw 'Compilation of NotDefteri.exe failed.' }
    Write-Host 'Compiling NotDefteriLauncher.exe ...'
    & $csc /nologo /optimize+ /debug- /target:winexe /codepage:65001 "/out:$Bin\NotDefteriLauncher.exe" `
        "/win32icon:$ico" "$Root\launcher\Launcher.cs"
    if ($LASTEXITCODE -ne 0) { throw 'Compilation of NotDefteriLauncher.exe failed.' }
}

function Invoke-Elevated([string]$mode) {
    if (Test-Admin) { return $false }
    Start-Process powershell.exe -Verb RunAs -Wait -ArgumentList @(
        '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', "`"$PSCommandPath`"", '-NoBuild', '-Shell', $mode)
    return $true
}

function Invoke-Apply {
    if (-not (Test-Path (Join-Path $Bin 'NotDefteri.exe'))) { throw 'bin\NotDefteri.exe not found - build first.' }
    New-Item -ItemType Directory -Force $InstallDir | Out-Null
    Copy-Item (Join-Path $Bin 'NotDefteri.exe'), (Join-Path $Bin 'NotDefteriLauncher.exe') $InstallDir -Force
    Copy-Item (Join-Path $Root 'build.ps1') $InstallDir -Force
    $rv = Join-Path $Root 'Revert to Windows Notepad.cmd'
    if (Test-Path $rv) { Copy-Item $rv $InstallDir -Force }
    foreach ($k in $IfeoKeys) {
        if (-not (Test-Path $k)) { New-Item -Path $k -Force | Out-Null }
        $cur = (Get-ItemProperty -Path $k -ErrorAction SilentlyContinue).Debugger
        $prev = (Get-ItemProperty -Path $k -ErrorAction SilentlyContinue).NotDefteri_Previous
        if ($cur -and ($cur -notlike '*NotDefteriLauncher.exe*') -and -not $prev) {
            Set-ItemProperty -Path $k -Name NotDefteri_Previous -Value $cur
        }
        Set-ItemProperty -Path $k -Name Debugger -Value $Hook
    }
    Write-Host 'Done. Notepad now opens Not Defteri.' -ForegroundColor Green
}

function Invoke-Revert {
    foreach ($k in $IfeoKeys) {
        if (-not (Test-Path $k)) { continue }
        $p = Get-ItemProperty -Path $k -ErrorAction SilentlyContinue
        if ($p.Debugger -and ($p.Debugger -like '*NotDefteriLauncher.exe*')) {
            if ($p.NotDefteri_Previous) {
                Set-ItemProperty -Path $k -Name Debugger -Value $p.NotDefteri_Previous
            } else {
                Remove-ItemProperty -Path $k -Name Debugger -ErrorAction SilentlyContinue
            }
        }
        Remove-ItemProperty -Path $k -Name NotDefteri_Previous -ErrorAction SilentlyContinue
        $left = Get-Item $k
        if ($left.ValueCount -eq 0 -and $left.SubKeyCount -eq 0) { Remove-Item $k -ErrorAction SilentlyContinue }
    }
    Write-Host 'Done. The original Windows Notepad is restored.' -ForegroundColor Green
}

# ------------------------------------------------------------------ main
if ($Shell -ne 'Clean' -and -not $NoBuild) { Invoke-Build }

if ($Shell -eq '') {
    Write-Host ''
    Write-Host '  [1] Apply Dark Mode   (Notepad -> Not Defteri, system-wide)'
    Write-Host '  [2] Revert            (restore the original Notepad)'
    Write-Host '  [3] Cancel'
    switch (Read-Host 'Choice') { '1' { $Shell = 'Apply' } '2' { $Shell = 'Revert' } default { $Shell = 'Cancel' } }
}

switch ($Shell) {
    'Apply'  { if (-not (Invoke-Elevated 'Apply'))  { Invoke-Apply;  if ($NoBuild) { Start-Sleep 2 } } }
    'Revert' { if (-not (Invoke-Elevated 'Revert')) { Invoke-Revert; if ($NoBuild) { Start-Sleep 2 } } }
    'Clean'  {
        if (-not (Invoke-Elevated 'Clean')) {
            Invoke-Revert
            Remove-Item $InstallDir -Recurse -Force -ErrorAction SilentlyContinue
            Remove-Item $Bin -Recurse -Force -ErrorAction SilentlyContinue
        }
    }
    default  { Write-Host 'Nothing changed.' }
}
