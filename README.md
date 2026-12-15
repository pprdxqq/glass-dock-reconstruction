# Glass Dock Reconstruction

An independent Windows desktop implementation based on the publicly observable Glass Dock product and its published screenshots/documentation.

## Current status

A working development build is taking shape. It is **not yet a 1:1 replacement** and is not ready for commercial distribution.

## Implemented

- .NET 8 / WPF desktop shell with translucent glass styling and animated hover magnification.
- Pinned application shortcuts persisted locally in `%APPDATA%\GlassDock\pins.json`.
- Native Windows application icons, running-window indicators and a separate strip for unpinned visible apps.
- Double-tap the Windows key to open the launcher; the hook observes only Windows-key down/up events and does not suppress them.
- Drag files, folders or shortcuts onto the dock to pin them.
- Show Desktop shortcut and dock context actions for Windows Settings, Notifications, Task Manager and Exit.
- Start Menu application discovery, icon-grid search, double-click launch, pin-to-dock, open-file-location and Windows uninstall-settings actions.
- Control Center with Windows Wi-Fi, Bluetooth, sound, display and power-settings shortcuts.
- Master output volume and mute controls through NAudio.
- Focus countdown timer and guarded lock/sleep/restart/shutdown actions.
- Calendar panel with live clock and month navigation.
- Glass Live media transport buttons using Windows media keys.
- First-run onboarding and a Start with Windows setting.

## Not implemented yet

- Hiding/replacing the Windows taskbar and Windows-key-only activation.
- Full live media-session metadata, artwork, timeline, lyrics and video.
- Discord call state, Phone Link data integration and earbud battery details.
- Direct Wi-Fi/Bluetooth toggles, brightness control and SteelSeries Sonar mixer.
- Persistent live timer/earbud/call widgets docked beside the main dock.
- Full automatic update service, signed installer, taskbar restore flow and full interactive QA on Windows 10/11.

## Build

Requirements:
- Windows 10 or 11
- .NET 8 SDK
- Visual Studio 2022 with the .NET desktop development workload

Open `src/GlassDock.sln` or run:

```powershell
dotnet build src/GlassDock.sln --configuration Release
```

A Windows GitHub Actions build runs on pushes and pull requests.

## Rights and attribution

This repository is an independent implementation. The original public repository exposes documentation and screenshots, but no application source tree or declared license. Written permission from the product owner to reproduce the product has been supplied by the user. Before commercial distribution, retain that authorization and verify rights for any third-party code, artwork, fonts, trademarks or assets that are reused. The implementation here does not copy original binaries or artwork.

## Safety and privacy

- No analytics or telemetry is implemented.
- Pinned-app settings are stored locally.
- Windows power actions require confirmation, except Lock.
- The application does not hide the Windows taskbar or intercept the Windows key in this development build.
