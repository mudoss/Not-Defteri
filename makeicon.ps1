param([string]$Out)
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
$fs = [System.IO.File]::Create($Out)
$bw = New-Object System.IO.BinaryWriter $fs
$bw.Write([uint16]0); $bw.Write([uint16]1); $bw.Write([uint16]1)
$bw.Write([byte]0); $bw.Write([byte]0); $bw.Write([byte]0); $bw.Write([byte]0)
$bw.Write([uint16]1); $bw.Write([uint16]32)
$bw.Write([uint32]$png.Length); $bw.Write([uint32]22)
$bw.Write($png)
$bw.Close(); $bmp.Dispose()
Write-Host "Icon created: $Out"
