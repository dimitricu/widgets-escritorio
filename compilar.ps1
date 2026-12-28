# Compila widgets-escritorio.exe con el compilador que ya trae Windows. Uso: compilar.ps1 [-Salida otro.exe]
param([string]$Salida = "$PSScriptRoot\widgets-escritorio.exe")
$n = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"; $w = "$n\WPF"; $m = "$env:WINDIR\System32\WinMetadata"; $ico = "$PSScriptRoot\src\icono.ico"
if (-not (Test-Path $ico)) {  # cuatro cuadros color cobre
    Add-Type -AssemblyName System.Drawing; $b = New-Object Drawing.Bitmap 32, 32; $g = [Drawing.Graphics]::FromImage($b); $g.SmoothingMode = 'AntiAlias'
    $p = New-Object Drawing.SolidBrush ([Drawing.ColorTranslator]::FromHtml('#F0B27A'))
    $g.FillRectangle($p, 3, 3, 11, 16); $g.FillRectangle($p, 3, 22, 11, 7); $g.FillRectangle($p, 17, 3, 12, 7); $g.FillRectangle($p, 17, 13, 12, 16); $g.Dispose()
    $s = New-Object IO.MemoryStream; $b.Save($s, 'Png'); $d = $s.ToArray(); $f = New-Object IO.BinaryWriter ([IO.File]::Create($ico))
    $f.Write([uint16]0); $f.Write([uint16]1); $f.Write([uint16]1); $f.Write([byte]32); $f.Write([byte]32); $f.Write([uint16]0); $f.Write([uint16]1); $f.Write([uint16]32); $f.Write([uint32]$d.Length); $f.Write([uint32]22); $f.Write($d); $f.Close() }
$r = 'System.Core.dll','Microsoft.CSharp.dll','System.Drawing.dll','System.Security.dll','System.IO.Compression.dll','System.IO.Compression.FileSystem.dll',"$n\System.Runtime.dll","$n\System.Runtime.InteropServices.WindowsRuntime.dll","$n\System.Runtime.WindowsRuntime.dll","$n\System.Xaml.dll","$w\WindowsBase.dll","$w\PresentationCore.dll","$w\PresentationFramework.dll" + ('UI','Foundation','ApplicationModel','Storage','Data' | ForEach-Object { "$m\Windows.$_.winmd" }) | ForEach-Object { "/r:$_" }
& "$n\csc.exe" /nologo /codepage:65001 /target:winexe /platform:x64 /optimize+ /warn:3 /win32icon:$ico /out:$Salida $r "$PSScriptRoot\src\*.cs"
if ($LASTEXITCODE) { exit 1 }
'<?xml version="1.0"?><configuration><startup><supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.8"/></startup><runtime><gcConcurrent enabled="false"/><gcServer enabled="false"/></runtime></configuration>' | Set-Content "$Salida.config" -Encoding utf8
"Compilado: $Salida"
