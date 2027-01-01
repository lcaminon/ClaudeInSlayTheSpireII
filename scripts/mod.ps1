<#
.SYNOPSIS
    Manage the STS2_MCP mod: status, enable, disable, rebuild, setup, auto start of Claude.
.PARAMETER Command
    status  : game path, game version, mod installed/enabled, HTTP bridge reachable.
    enable  : move the mod from mods-disabled/ back into mods/.
    disable : move the mod from mods/ into mods-disabled/ (game must be closed).
    rebuild : dotnet build against the installed game, then install (game must be closed).
    autostart-on / autostart-off : the mod opens Claude with /sts2:auto when the game starts, or not.
    setup   : create the Python venv and install the MCP server dependencies, then rebuild.
#>
param(
    [Parameter(Mandatory)][ValidateSet("status", "enable", "disable", "rebuild", "setup", "autostart-on", "autostart-off")]
    [string]$Command
)

$ErrorActionPreference = "Stop"
$pluginRoot = Split-Path $PSScriptRoot -Parent
$modSrc = Join-Path $pluginRoot "mod"
$files = @("STS2_MCP.dll", "STS2_MCP.json")

function Get-GameDir
{
    if ($env:STS2_GAME_DIR)
    {
        if (Test-Path $env:STS2_GAME_DIR) { return $env:STS2_GAME_DIR }
        throw "STS2_GAME_DIR points to a folder that does not exist: $env:STS2_GAME_DIR"
    }
    $steam = (Get-ItemProperty 'HKCU:\Software\Valve\Steam' -ErrorAction SilentlyContinue).SteamPath
    if (-not $steam) { throw "Steam not found in registry; set STS2_GAME_DIR." }
    $libs = @($steam)
    $vdf = Join-Path $steam 'steamapps\libraryfolders.vdf'
    if (Test-Path $vdf)
    {
        $libs += (Select-String -Path $vdf -Pattern '"path"\s+"(.+)"').Matches | ForEach-Object { $_.Groups[1].Value -replace '\\\\', '\' }
    }
    foreach ($lib in $libs | Select-Object -Unique)
    {
        $candidate = Join-Path $lib 'steamapps\common\Slay the Spire 2'
        if (Test-Path (Join-Path $candidate 'SlayTheSpire2.exe')) { return $candidate }
    }
    throw "Slay the Spire 2 not found in any Steam library; set STS2_GAME_DIR."
}

function Assert-GameClosed
{
    if (Get-Process SlayTheSpire2 -ErrorAction SilentlyContinue) { throw "Close Slay the Spire 2 first." }
}

# Full path of a Python 3.11+ interpreter. The Microsoft Store alias answers to "python" without being one.
function Get-Python
{
    foreach ($candidate in @(@("python"), @("py", "-3")))
    {
        if (-not (Get-Command $candidate[0] -ErrorAction SilentlyContinue)) { continue }
        $prefix = @($candidate | Select-Object -Skip 1)
        try { $found = & $candidate[0] @prefix -c "import sys; print(sys.executable if sys.version_info >= (3, 11) else '')" 2>$null } catch { continue }
        if ($LASTEXITCODE -eq 0 -and $found) { return $found }
    }
    throw "Python 3.11+ not found. Install it from https://www.python.org/downloads/, then open a new PowerShell window."
}

function Assert-DotnetSdk
{
    $sdks = @()
    if (Get-Command dotnet -ErrorAction SilentlyContinue) { $sdks = @(dotnet --list-sdks) }
    if (-not ($sdks | Where-Object { $_ -match '^(\d+)\.' -and [int]$Matches[1] -ge 9 }))
    {
        throw ".NET SDK 9+ not found (the runtime alone is not enough). Install the SDK from https://dotnet.microsoft.com/download, then open a new PowerShell window."
    }
}

$gameDir = Get-GameDir
$modsDir = Join-Path $gameDir "mods"
$disabledDir = Join-Path $gameDir "mods-disabled"
$autoStartFile = Join-Path $modsDir "STS2_MCP.autostart"  # holds the plugin folder; read by the mod

function Move-ModFiles($from, $to)
{
    New-Item -ItemType Directory -Force $to | Out-Null
    foreach ($f in $files)
    {
        $src = Join-Path $from $f
        if (Test-Path $src) { Move-Item $src (Join-Path $to $f) -Force }
    }
}

function Install-Mod
{
    Assert-GameClosed
    Assert-DotnetSdk
    $csproj = Join-Path $modSrc "STS2_MCP.csproj"
    dotnet build $csproj -c Release -p:STS2GameDir="$gameDir" --nologo -v q
    if ($LASTEXITCODE -ne 0) { throw "dotnet build failed." }
    New-Item -ItemType Directory -Force $modsDir | Out-Null
    Copy-Item (Join-Path $modSrc "bin\Release\net9.0\STS2_MCP.dll") (Join-Path $modsDir "STS2_MCP.dll") -Force
    Copy-Item (Join-Path $modSrc "mod_manifest.json") (Join-Path $modsDir "STS2_MCP.json") -Force
    Remove-Item (Join-Path $disabledDir "STS2_MCP.*") -ErrorAction SilentlyContinue
    Write-Host "Mod built and installed into $modsDir"
}

switch ($Command)
{
    "status"
    {
        $release = Get-Content (Join-Path $gameDir "release_info.json") -Raw | ConvertFrom-Json
        $installed = Test-Path (Join-Path $modsDir "STS2_MCP.dll")
        $disabled = Test-Path (Join-Path $disabledDir "STS2_MCP.dll")
        $running = $null -ne (Get-Process SlayTheSpire2 -ErrorAction SilentlyContinue)
        $bridge = "unreachable"
        try { $h = Invoke-RestMethod "http://localhost:15526/" -TimeoutSec 2; $bridge = "ok ($($h.message))" } catch {}
        [pscustomobject]@{
            GameDir      = $gameDir
            GameVersion  = $release.version
            ModInstalled = $installed
            ModDisabled  = $disabled
            GameRunning  = $running
            HttpBridge   = $bridge
            AutoStart    = Test-Path $autoStartFile
            Venv         = Test-Path (Join-Path $pluginRoot ".venv\Scripts\python.exe")
        } | Format-List
    }
    "autostart-on"
    {
        if (-not (Test-Path (Join-Path $modsDir "STS2_MCP.dll"))) { throw "The mod is not installed: run setup first." }
        Set-Content $autoStartFile $pluginRoot -Encoding UTF8
        Write-Host "Auto start on: Claude opens with the game, from $pluginRoot"
    }
    "autostart-off"
    {
        Remove-Item $autoStartFile -ErrorAction SilentlyContinue
        Write-Host "Auto start off."
    }
    "enable"
    {
        Assert-GameClosed
        if (Test-Path (Join-Path $modsDir "STS2_MCP.dll")) { Write-Host "Already enabled."; break }
        if (-not (Test-Path (Join-Path $disabledDir "STS2_MCP.dll"))) { Install-Mod; break }
        Move-ModFiles $disabledDir $modsDir
        Write-Host "Mod enabled. Also tick it in the game: Settings > Mods."
    }
    "disable"
    {
        Assert-GameClosed
        if (-not (Test-Path (Join-Path $modsDir "STS2_MCP.dll"))) { Write-Host "Already disabled."; break }
        Move-ModFiles $modsDir $disabledDir
        Write-Host "Mod moved to $disabledDir"
    }
    "rebuild" { Install-Mod }
    "setup"
    {
        Assert-GameClosed
        Assert-DotnetSdk
        $venv = Join-Path $pluginRoot ".venv"
        if (-not (Test-Path (Join-Path $venv "Scripts\python.exe")))
        {
            & (Get-Python) -m venv $venv
            if ($LASTEXITCODE -ne 0) { throw "Could not create the Python environment in $venv." }
        }
        & (Join-Path $venv "Scripts\python.exe") -m pip install -q "mcp>=1.7.1,<2" "httpx>=0.25.0"
        if ($LASTEXITCODE -ne 0) { throw "pip could not install the MCP server dependencies (network?). Run setup again." }
        Install-Mod
        Write-Host "Setup done. Launch the game, enable the mod in Settings > Mods, then restart the game."
    }
}
