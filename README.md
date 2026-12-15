# Glass Dock Reconstruction

An independent Windows desktop reconstruction of the publicly observable Glass Dock experience.

## Status
Early foundation. This repository is not yet a functional replacement and is not ready for distribution.

## Planned stack
- .NET 8 / WPF for the Windows desktop shell
- Native Windows interop for window positioning, taskbar integration, audio and system controls
- Modular services for pinned apps, running apps, launcher, control center and live widgets

## Milestones
1. Transparent always-on-top dock shell and interaction model.
2. Pinned/running application discovery and launch.
3. Launcher search and Control Center panels.
4. Windows audio, brightness, Wi-Fi and Bluetooth where supported.
5. Glass Live integrations, onboarding, settings and updater.
6. Windows 10/11 testing, installer packaging and signing.

## Build
Install the .NET 8 SDK and Visual Studio 2022 with the .NET desktop development workload. Open `src/GlassDock/GlassDock.csproj` in Visual Studio or run `dotnet build src/GlassDock/GlassDock.csproj`.

## Rights and attribution
This is an independent implementation. No original source code, logos, screenshots, or other proprietary assets have been copied into this repository. Before commercial distribution, obtain and retain written permission covering any third-party code, artwork, branding, and other assets intended for reuse, and review all dependency licenses.

## Limitations
The initial shell is a development foundation only. It does not yet implement system controls, application discovery, integrations, automatic updates, or a production installer.
