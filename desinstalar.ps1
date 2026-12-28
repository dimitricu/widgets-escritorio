# Cierra el programa, quita sus accesos directos y lo borra. Tus ajustes y conexiones se quedan, salvo que uses -Todo.
param([string]$Destino = "$env:LOCALAPPDATA\WidgetsEscritorio", [switch]$Todo)
$exe = Join-Path $Destino 'widgets-escritorio.exe'
$abierto = Get-Process widgets-escritorio -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $exe }
if ($abierto) { & $exe --salir; $abierto | Wait-Process -Timeout 15 -ErrorAction SilentlyContinue; $abierto | Where-Object { -not $_.HasExited } | Stop-Process -Force }
foreach ($d in [Environment]::GetFolderPath('Startup'), [Environment]::GetFolderPath('Programs')) {
    $f = "$d\Widgets del escritorio.lnk"
    if ((Test-Path $f) -and (New-Object -ComObject WScript.Shell).CreateShortcut($f).TargetPath -eq $exe) { Remove-Item $f }
}
foreach ($f in 'widgets-escritorio.exe', 'widgets-escritorio.exe.config', 'guiones\estado-linux.py') { if (Test-Path "$Destino\$f") { Remove-Item "$Destino\$f" -Force } }
if ($Todo) { foreach ($f in 'ajustes.json', 'conexiones.json', 'errores.txt', 'posiciones.txt') { if (Test-Path "$Destino\$f") { Remove-Item "$Destino\$f" -Force } } }
if ($Todo) { 'Programa y ajustes borrados.' } else { "Programa borrado. Tus ajustes siguen en $Destino" }
