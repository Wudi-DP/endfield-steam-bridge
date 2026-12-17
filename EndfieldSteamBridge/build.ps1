$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler)) { throw 'Requires Windows x64 with .NET Framework 4.8.' }
$output = Join-Path $PSScriptRoot 'dist'
New-Item -ItemType Directory -Force -Path $output | Out-Null
$sources = @(Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'src') -Filter '*.cs' | ForEach-Object FullName)
$common = @('/nologo','/target:winexe','/platform:x64','/optimize+','/utf8output','/codepage:65001', '/reference:System.Windows.Forms.dll','/reference:System.Drawing.dll','/reference:System.Web.Extensions.dll','/reference:System.Management.dll', "/resource:$PSScriptRoot\assets\background.png,EndfieldSteamBridge.Background", "/resource:$PSScriptRoot\LICENSE,EndfieldSteamBridge.License", "/win32icon:$PSScriptRoot\assets\EndfieldSteamBridge.ico")
$launcherSources = @(Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'src-launcher') -Filter '*.cs' | ForEach-Object FullName)
# The Steam entry shortcut: hands steam:// to Steam and exits, no framework needed.
& $compiler /nologo /target:winexe /platform:x64 /optimize+ /utf8output /codepage:65001 "/win32icon:$PSScriptRoot\assets\EndfieldSteamBridge.ico" "/out:$output\Launcher.exe" @launcherSources
if ($LASTEXITCODE -ne 0) { throw 'Launcher build failed.' }
# Steam starts this small asInvoker entry point; only the scheduled helper elevates.
& $compiler @common /define:BRIDGE_FRONTEND "/win32manifest:$PSScriptRoot\bridge.manifest" "/out:$output\EndfieldBridge.exe" @sources
if ($LASTEXITCODE -ne 0) { throw 'Frontend build failed.' }
# Ship one manager EXE; extract its embedded frontend when enabling the bridge.
& $compiler @common  "/win32manifest:$PSScriptRoot\app.manifest" "/resource:$output\EndfieldBridge.exe,EndfieldSteamBridge.Frontend" "/resource:$output\Launcher.exe,EndfieldSteamBridge.SteamLauncher" "/out:$output\EndfieldSteamBridge.exe" @sources
if ($LASTEXITCODE -ne 0) { throw 'Manager build failed.' }
# dist\EndfieldSteamBridge.exe is the only file to hand out. Launcher.exe and
# EndfieldBridge.exe in dist\ are build inputs embedded into it above.
Write-Output "Built $output\EndfieldSteamBridge.exe (ship this one only)"