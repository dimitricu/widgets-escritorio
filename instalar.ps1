# Compila el programa en esta PC, lo copia a tu usuario y lo deja arrancando con Windows. No pide permisos de administrador.
# Volver a ejecutarlo actualiza el programa y conserva tus ajustes y conexiones.
param([string]$Destino = "$env:LOCALAPPDATA\WidgetsEscritorio", [switch]$SoloCopiar, [switch]$Actualiza)  # SoloCopiar: sin accesos directos y sin abrirlo. Actualiza: lo usa el boton del panel, respeta los accesos que haya
$ErrorActionPreference = 'Stop'
try {
    if (-not [Environment]::Is64BitOperatingSystem -or [Environment]::OSVersion.Version.Build -lt 17763) { throw 'Hace falta Windows 10 (1809 o posterior) o Windows 11, de 64 bits.' }
    if (-not (Test-Path "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe")) { throw 'No encuentro .NET Framework 4.8, que normalmente viene con Windows.' }
    $tmp = Join-Path $env:TEMP ('widgets-' + [guid]::NewGuid().ToString('N')); New-Item -ItemType Directory $tmp | Out-Null
    'Compilando...'
    & "$PSScriptRoot\compilar.ps1" -Salida "$tmp\widgets-escritorio.exe"
    if (-not (Test-Path "$tmp\widgets-escritorio.exe")) { throw 'No se pudo compilar. El motivo esta arriba.' }
    New-Item -ItemType Directory -Force "$Destino\guiones" | Out-Null
    $exe = Join-Path $Destino 'widgets-escritorio.exe'
    if (-not $SoloCopiar) {
        $abierto = Get-Process widgets-escritorio -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $exe }
        if ($abierto) { & $exe --salir; $abierto | Wait-Process -Timeout 15 -ErrorAction SilentlyContinue; $abierto | Where-Object { -not $_.HasExited } | Stop-Process -Force }
    }
    for ($i = 1; ; $i++) { try { Copy-Item "$tmp\widgets-escritorio.exe", "$tmp\widgets-escritorio.exe.config" $Destino -Force; break } catch { if ($i -ge 5) { throw }; Start-Sleep 1 } }  # Windows puede tardar en soltar el archivo
    Copy-Item "$PSScriptRoot\guiones\*" "$Destino\guiones" -Force
    Remove-Item $tmp -Recurse -Force
    if ($Actualiza) { Start-Process $exe -WorkingDirectory $Destino }
    elseif (-not $SoloCopiar) {
        $sh = New-Object -ComObject WScript.Shell
        foreach ($d in [Environment]::GetFolderPath('Startup'), [Environment]::GetFolderPath('Programs')) { $s = $sh.CreateShortcut("$d\Widgets del escritorio.lnk"); $s.TargetPath = $exe; $s.WorkingDirectory = $Destino; $s.Save() }
        Start-Process $exe -WorkingDirectory $Destino
        'Listo. El panel se abre solo la primera vez; despues, con el icono de cuadros junto al reloj.'
    }
    "Instalado en: $Destino"
} catch {
    if ($Actualiza) {
        Add-Content "$Destino\errores.txt" "$(Get-Date -Format s) [instalar] $($_.Exception.Message)" -ErrorAction SilentlyContinue
        if ($exe -and (Test-Path $exe) -and -not (Get-Process widgets-escritorio -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $exe })) { Start-Process $exe -WorkingDirectory $Destino }  # que no se quede sin widgets
    }
    Write-Host "No se pudo instalar: $($_.Exception.Message)" -ForegroundColor Red; exit 1 }
