# Builds Mirawall (x64) into src\installer\Release, ready to run or package.
# Usage: powershell -ExecutionPolicy Bypass -File build.ps1 [-Installer]
# -Installer also packs it into src\installer\Output\mirawall_installer.exe (takes a few minutes).
param([string]$Tools = 'D:\Dev apps', [switch]$Installer)
$ErrorActionPreference = 'Stop'

$env:DOTNET_ROOT = "$Tools\dotnet"
$env:DOTNET_CLI_HOME = "$Tools\dotnet-home"
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO = '1'
$env:NUGET_PACKAGES = "$Tools\nuget-packages"
$env:TargetFrameworkRootPath = "$Tools\netfx-refs\build"
$dotnet = "$Tools\dotnet\dotnet.exe"

$src = "$PSScriptRoot\src\Mira"
$out = "$PSScriptRoot\src\installer\Release"
$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
$msbuild = & $vswhere -latest -products * -find 'MSBuild\**\Bin\amd64\MSBuild.exe' | Select-Object -First 1
if (-not $msbuild) { throw 'Visual Studio Build Tools not found.' }
if (-not (Test-Path "$Tools\mpv\mpv.exe")) { throw "mpv.exe not found in $Tools\mpv. Get mpv-x86_64 from https://github.com/shinchiro/mpv-winbuild-cmake/releases" }
if (-not (Test-Path "$Tools\yt-dlp\yt-dlp.exe")) { throw "yt-dlp.exe not found in $Tools\yt-dlp. Get it from https://github.com/yt-dlp/yt-dlp/releases" }
if (Get-Process Mirawall -ErrorAction SilentlyContinue) { throw 'Close Mirawall before building.' }

function Invoke-Step([string]$exe, [string[]]$arguments) {
    & $exe @arguments
    if ($LASTEXITCODE) { throw "Failed: $arguments" }
}
$common = '-c', 'Release', '-p:Platform=x64', '-v:quiet', '-nologo', '-nr:false', '-clp:ErrorsOnly', '-p:SatelliteResourceLanguages=en'

Write-Host 'Shared libraries and watchdog...'
Invoke-Step $dotnet (@('build', "$src\Mira.Common.Services\Mira.Common.Services.csproj") + $common)
Invoke-Step $dotnet (@('build', "$src\Mira.Utility.Watchdog\Mira.Utility.Watchdog.csproj") + $common)

Write-Host 'Wallpaper players...'
# Old-style projects: NuGet packages only resolve with Visual Studio's MSBuild.
$players = 'WebView2', 'Wmf'
foreach ($p in $players) {
    Invoke-Step $dotnet @('restore', "$src\Mira.Player.$p\Mira.Player.$p.csproj", '--no-dependencies', '-p:RuntimeIdentifiers=win-x64', '-v:quiet')
}
$env:MSBuildSDKsPath = (Get-ChildItem "$Tools\dotnet\sdk" -Directory | Sort-Object { [version]$_.Name } | Select-Object -Last 1).FullName + '\Sdks'
$env:MSBuildEnableWorkloadResolver = 'false'
try {
    foreach ($p in $players) {
        Invoke-Step $msbuild @("$src\Mira.Player.$p\Mira.Player.$p.csproj", '-p:Configuration=Release', '-p:Platform=x64', '-p:BuildProjectReferences=false', '-v:quiet', '-nologo', '-nr:false', '-clp:ErrorsOnly')
    }
}
finally { Remove-Item Env:MSBuildSDKsPath, Env:MSBuildEnableWorkloadResolver }

Write-Host 'App and interface...'
# Self-contained, so no separate .NET install is needed to run it.
$app = $common + '-r', 'win-x64', '--self-contained'
Invoke-Step $dotnet (@('build', "$src\Mira\Mira.csproj") + $app)
Invoke-Step $dotnet (@('build', "$src\Mira.UI.WinUI\Mira.UI.WinUI.csproj") + $app)

Write-Host 'Collecting files...'
$parts = [ordered]@{
    "$src\Mira\bin\x64\Release\net9.0-windows10.0.18362.0\win-x64"        = $out
    "$src\Mira.UI.WinUI\bin\x64\Release\net9.0-windows10.0.22621.0\win-x64" = "$out\Plugins\UI"
    "$src\Mira.Utility.Watchdog\bin\x64\Release"                          = "$out\Plugins\Watchdog"
    "$src\Mira.Player.WebView2\bin\x64\Release"                           = "$out\Plugins\webview2"
    "$src\Mira.Player.Wmf\bin\x64\Release"                                = "$out\Plugins\wmf"
}
if (Test-Path $out) { Remove-Item $out -Recurse -Force }
foreach ($from in $parts.Keys) {
    robocopy $from $parts[$from] /S /XF *.pdb /NFL /NDL /NJH /NJS /NP | Out-Null
    if ($LASTEXITCODE -ge 8) { throw "Copy failed: $from" }
}
# English only: drop the translations bundled with the libraries (folders named after a language).
$cultures = [Globalization.CultureInfo]::GetCultures('AllCultures').Name
Get-ChildItem $out -Recurse -Directory | Where-Object { $_.Name -ne 'en-us' -and $cultures -contains $_.Name -and (Get-ChildItem "$($_.FullName)\*" -Include *.resources.dll, *.mui) } | Remove-Item -Recurse
New-Item "$out\Plugins\mpv" -ItemType Directory | Out-Null
Copy-Item "$Tools\mpv\mpv.exe", "$Tools\mpv\d3dcompiler_43.dll", "$Tools\yt-dlp\yt-dlp.exe" "$out\Plugins\mpv"
Copy-Item "$PSScriptRoot\LICENSE", "$PSScriptRoot\THIRD-PARTY-NOTICES.md" $out
# C++ runtime used by the depth effect, so nothing has to be installed separately.
$crt = & $vswhere -latest -products * -find 'VC\Redist\MSVC\*\x64\Microsoft.VC*.CRT' | Select-Object -Last 1
if (-not $crt) { throw 'Visual C++ runtime files not found in Visual Studio Build Tools.' }
Copy-Item "$crt\msvcp140*.dll", "$crt\vcruntime140*.dll", "$crt\concrt140.dll" "$out\Plugins\UI"
Write-Host "Done: $out\Mirawall.exe"

if ($Installer) {
    Write-Host 'Installer...'
    Invoke-Step "$Tools\inno\ISCC.exe" @('/Qp', "$PSScriptRoot\src\installer\Script_x64.iss")
}
exit 0
