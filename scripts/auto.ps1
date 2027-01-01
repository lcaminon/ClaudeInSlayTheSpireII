<#
.SYNOPSIS
    Open Claude Code with /sts2:auto for a running game, and close it when the game closes.
    Started by the mod when auto start is on (scripts\mod.ps1 autostart-on).
.PARAMETER GamePid
    Process id of the game.
.PARAMETER Detached
    Internal. Steam shows the game as running as long as a process it started is alive, so the
    script first starts itself again outside the game's process tree.
#>
param(
    [Parameter(Mandatory)][int]$GamePid,
    [switch]$Detached
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent

if (-not $Detached)
{
    $command = "powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File `"$PSCommandPath`" -GamePid $GamePid -Detached"
    $hidden = New-CimInstance -ClassName Win32_ProcessStartup -ClientOnly -Property @{ ShowWindow = [uint16]0 }
    $result = Invoke-CimMethod -ClassName Win32_Process -MethodName Create -Arguments @{
        CommandLine = $command; CurrentDirectory = $root; ProcessStartupInformation = $hidden
    }
    exit $result.ReturnValue
}

$logDir = Join-Path $root "Logs"
New-Item -ItemType Directory -Force $logDir | Out-Null
function Write-Log($text) { "$(Get-Date -Format s) $text" | Add-Content (Join-Path $logDir "auto-start.log") -Encoding UTF8 }

# One at a time. The wait covers a game closed and started again while the last Claude is closing.
$mutex = New-Object System.Threading.Mutex($false, "Local\sts2-auto-start")
try { $mine = $mutex.WaitOne(30000) } catch [System.Threading.AbandonedMutexException] { $mine = $true }
if (-not $mine) { Write-Log "another auto start is already running"; exit 0 }

$claude = $null
try
{
    # A session opened by hand reconnects within seconds: leave the button to it.
    for ($i = 0; $i -lt 8; $i++)
    {
        Start-Sleep -Seconds 1
        try { $status = Invoke-RestMethod "http://localhost:15526/api/v1/auto" -TimeoutSec 2 } catch { continue }
        if ($status.claude -in @("ready", "reading", "playing")) { Write-Log "a session already listens"; exit 0 }
    }
    if (-not (Get-Process -Id $GamePid -ErrorAction SilentlyContinue)) { exit 0 }

    $found = Get-Command claude.exe -ErrorAction SilentlyContinue
    $exe = if ($found) { $found.Source } else { Join-Path $HOME ".local\bin\claude.exe" }
    if (-not (Test-Path $exe)) { Write-Log "claude.exe not found"; exit 1 }

    # A visible terminal, to answer Claude Code's questions, but without taking the focus from the game (4 = SW_SHOWNOACTIVATE).
    # Windows Terminal ignores that setting, so open the classic console explicitly.
    $window = New-CimInstance -ClassName Win32_ProcessStartup -ClientOnly -Property @{ ShowWindow = [uint16]4; Title = "Claude - Slay the Spire 2" }
    $created = Invoke-CimMethod -ClassName Win32_Process -MethodName Create -Arguments @{
        CommandLine = "`"$env:SystemRoot\System32\conhost.exe`" `"$exe`" --plugin-dir . `"/sts2:auto`""; CurrentDirectory = $root; ProcessStartupInformation = $window
    }
    if ($created.ReturnValue -ne 0) { Write-Log "could not start Claude (code $($created.ReturnValue))"; exit 1 }
    $claude = Get-Process -Id $created.ProcessId
    Write-Log "started Claude $($claude.Id) for game $GamePid"

    while ((Get-Process -Id $GamePid -ErrorAction SilentlyContinue) -and -not $claude.HasExited) { Start-Sleep -Seconds 2 }
    if (-not $claude.HasExited) { Start-Sleep -Seconds 10 }  # time to write the run journal
}
catch { Write-Log "failed: $_" }
finally
{
    if ($claude -and -not $claude.HasExited)
    {
        taskkill /PID $claude.Id /T /F 2>&1 | Out-Null
        Write-Log "closed Claude $($claude.Id) with the game"
    }
    $mutex.ReleaseMutex()
}
