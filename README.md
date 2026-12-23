<div align="center">

<img src="logo.svg" width="110" alt="Mirawall logo">

# Mirawall

Use any video as your Windows desktop wallpaper.<br>
Free, open source, runs entirely on your PC.

[**Download**](https://github.com/lowdevco-core/Mirawall/releases/latest) ·
[Install](#install) ·
[Report a bug](https://github.com/lowdevco-core/Mirawall/issues)

</div>

---

## Features

- Video, GIF, picture and web page wallpapers
- YouTube links
- Multiple monitors: one wallpaper each, stretched across all, or duplicated
- Pauses when a game or app goes fullscreen
- Works with existing Lively wallpapers

## Install

**Requires** Windows 10 (1903+) or Windows 11, 64-bit.

<details open>
<summary><b>From GitHub Releases</b> (recommended)</summary>

<br>

1. Get `mirawall_installer.exe` from [Releases](https://github.com/lowdevco-core/Mirawall/releases/latest).
2. Run it.

> **Note:** The installer isn't signed, so Windows may show a "Windows protected your PC" screen. Click **More info**, then **Run anyway**.

</details>

<details>
<summary><b>Build from source</b></summary>

<br>

### 1. Get the tools

Install [Visual Studio Build Tools](https://visualstudio.microsoft.com/downloads/) with the **Desktop development with C++** workload. Everything else goes in one folder, `C:\MirawallTools` in this example:

| Folder | Contents |
| --- | --- |
| `dotnet` | .NET 9 SDK |
| `netfx-refs` | .NET Framework 4.7.2 reference assemblies |
| `yt-dlp` | `yt-dlp.exe` |
| `mpv` | `mpv.exe` and the files next to it |
| `inno` | Inno Setup, only for making the installer |

This fills the first three:

```powershell
$tools = 'C:\MirawallTools'
New-Item "$tools\yt-dlp" -ItemType Directory -Force

Invoke-WebRequest https://dot.net/v1/dotnet-install.ps1 -OutFile "$tools\dotnet-install.ps1"
powershell -ExecutionPolicy Bypass -File "$tools\dotnet-install.ps1" -Channel 9.0 -InstallDir "$tools\dotnet"

Invoke-WebRequest https://www.nuget.org/api/v2/package/Microsoft.NETFramework.ReferenceAssemblies.net472 -OutFile "$tools\netfx-refs.zip"
Expand-Archive "$tools\netfx-refs.zip" "$tools\netfx-refs"

Invoke-WebRequest https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp.exe -OutFile "$tools\yt-dlp\yt-dlp.exe"
```

Add the other two by hand:

- **mpv:** extract `mpv-x86_64-<date>-….7z` (not `v3`) from [these builds](https://github.com/shinchiro/mpv-winbuild-cmake/releases)
- **inno:** install [Inno Setup](https://jrsoftware.org/isdl.php) into that folder

### 2. Build

Close Mirawall if it's running, then:

```powershell
git clone https://github.com/lowdevco-core/Mirawall
cd Mirawall
powershell -ExecutionPolicy Bypass -File build.ps1 -Tools C:\MirawallTools
```

| | Output |
| --- | --- |
| App | `src\installer\Release\Mirawall.exe` |
| Installer (add `-Installer`) | `src\installer\Output\mirawall_installer.exe` |

</details>

## Use

1. Click **+** and choose a video.
2. Click it in your library to set it as your wallpaper.

Closing the window doesn't stop the wallpaper. Right-click the tray icon and choose **Exit** to quit.

Web page wallpapers need Microsoft WebView2, which is already part of Windows 11.

**Uninstall:** Windows Settings > Apps > Installed apps > Mirawall. Your library and settings are in `%LOCALAPPDATA%\Mirawall`.

## License

[GPL-3.0](LICENSE). Bundled software is listed in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

Mirawall © 2026 lowdevco. Based on [Lively Wallpaper](https://github.com/lively-community/lively) by rocksdanister and contributors. Modified December 2026.
