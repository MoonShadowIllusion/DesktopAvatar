# DesktopAvatar

English | [简体中文](README.md)

**DesktopAvatar** is a standalone Windows tool that creates an **isolated second desktop session** on your PC and lets you view and control it live in a window on your current desktop.

This project extracts the "desktop avatar" (child session) feature from the open-source project [BetterGI](https://github.com/babalae/better-genshin-impact) and packages it as a standalone app, based on BetterGI `0.69.0` (commit `f2a2c472`).

> [!NOTE]
> This app does not depend on, nor include, any of BetterGI's game automation features. It keeps only the standalone desktop-avatar capability, which is useful for any scenario: a second workspace, presentations, isolated testing environments, etc.

## Features

- **One-click create / sign-out of an avatar desktop session** — based on the Windows child-session mechanism, creating a second desktop fully isolated from other sessions
- **Live RDP view** — an embedded RDP ActiveX control lets you view and interact with the avatar desktop right inside the window
- **Watch mode** — display the avatar screen only, without forwarding local mouse and keyboard input
- **Display controls** — adaptive window sizing, 1:1 pixel mapping, keep aspect ratio, selectable desktop resolution (720p / 1080p / 1440p / 4K, etc.)
- **Audio toggle** — one click to switch whether the avatar desktop's audio plays locally
- **Always-on-top** window
- **Shortcut control** — optionally send system key combinations (Alt+Tab, Win key, etc.) to the avatar desktop; supports sending Win+D (show desktop) and Win+Tab (task view)
- **Launch programs as administrator** — start any program inside the avatar session, optionally with elevation
- **Saved login password** — on PCs that ask for a Windows password on every connection (e.g. PIN sign-in), save it once to Windows Credential Manager and sign in automatically afterwards
- **Diagnostics & repair** — one-click check and repair of system settings that affect avatar startup (Remote Desktop service, leftover RDP patches, etc.)

## Requirements

| Item | Requirement |
| --- | --- |
| Operating system | Windows 10 / Windows 11 (x64) |
| .NET runtime | [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0/runtime) |
| Remote Desktop service | The Windows Remote Desktop service must be running (the diagnostic tool can check and repair this automatically) |
| Hardware | No extra GPU or virtual machine needed |

> [!IMPORTANT]
> Multi-session desktops may be limited on some Windows Home editions; Pro edition or above is recommended. If something doesn't work, run "Diagnostics & Repair" first.

## Download & Run

1. Download `桌面分身.exe` (~15 MB, single file) from [Releases](../../releases)
2. Install the .NET 8 Desktop Runtime if you don't have it
3. Run it and click "启动" (Start) to create the avatar desktop

## Building from Source

Requires the .NET 8 SDK (or newer):

```bash
dotnet build DesktopAvatar.csproj -c Debug        # Debug build
dotnet publish DesktopAvatar.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
# Output: bin\Release\net8.0-windows\win-x64\publish\桌面分身.exe
```

For a **self-contained single file** (no .NET installation needed on the target machine):

```bash
dotnet publish DesktopAvatar.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

### Version Information

The following information is embedded into the assembly at build time and shown in the About window:

- The BetterGI version and commit this project was extracted from (see `DesktopAvatarBaseVersion` / `DesktopAvatarBaseCommit` in `DesktopAvatar.csproj`; update them manually when rebasing onto a newer version)
- Build time (generated automatically by MSBuild)

## Tech Stack

- .NET 8 / WPF (Fluent Design, [WPF-UI](https://wpfui.lepo.co/))
- CommunityToolkit.Mvvm (MVVM architecture)
- Windows child-session API (WTS) + RDP ActiveX (mstscax)
- Vanara P/Invoke libraries

## Data Directory

- Logs: `%LocalAppData%\DesktopAvatar\logs\`
- Config: `%LocalAppData%\DesktopAvatar\` (JSON)

## Credits

The desktop-avatar feature originates from [BetterGI](https://github.com/babalae/better-genshin-impact). Thanks to the original author [huiyadanli](https://github.com/huiyadanli) and all community contributors.

## License

This project inherits the [GPLv3](LICENSE) license of the original project.
