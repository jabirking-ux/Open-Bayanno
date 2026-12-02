# Open Bayanno

An open-source Bijoy Bayanno keyboard utility for Windows, rebuilt in C# (WinForms) with a Rust engine (`bijoy_bridge.dll`) handling layout parsing, juktoborno lookup, key conversion, and input injection.

Site: https://jabirking-ux.github.io/Open-Bayanno/  
Releases: https://github.com/jabirking-ux/Open-Bayanno/releases/latest

## Install

Download `BijoyBayanno-Setup.exe` from the [latest release](https://github.com/jabirking-ux/Open-Bayanno/releases/latest) and run it. The installer packages both 64-bit and 32-bit builds and picks the right one automatically through the launcher.

To uninstall, use **Uninstall Open Bayanno** from the Start Menu or Windows **Add or Remove Programs** (`RemoveBayanno.exe`).

## Features

- **Layouts**: Bijoy Classic, Unicode, and Probhat included in `src/Layouts`, plus the built-in layout editor.
- **First-run setup**: Pick your theme (Light, Dark, or System), choose which layouts appear in the top bar, and set layout hotkeys. You can re-run it anytime from **Settings > General > Setup Wizard...**.
- **Themes**: Light, Dark, and System-following themes across the top bar, settings, and dialogs.
- **Update checker**: Opt-in update checks with a **What's New** release notes viewer in Settings.
- **Native Rust core**: Keystroke conversion, 20-char queue/delay state, and `SendInput` injection run in `bijoy_bridge.dll` (x86 and x64), with an event-driven foreground window watcher.

## Repo structure

- `src/BijoyBayanno/` — WinForms UI (.NET Framework 4.8, x86 & x64) with externalized `resources.bin`.
- `src/BijoyBridge/` — Rust DLL (`bijoy_bridge.dll`) for XML layout parsing, conversion, `SendInput` replay, theme helpers, and foreground window events.
- `src/BijoyLauncher/` — 32-bit launcher that starts the x64 or x86 build.
- `src/BijoyInstaller/` — Rust setup wizard with compressed payload (~850 KB packed with UPX).
- `src/BijoyUninstaller/` — Rust uninstaller registered in Add/Remove Programs.
- `src/OpenBayannoPortable/` — Headless CLI converter for scripts and pipes.
- `src/Layouts/` — Keyboard layout XMLs.
- `_tools/` — Build and verification scripts.

## Building from source

Requires Windows with .NET Framework 4.8 SDK / `dotnet` CLI and Rust (`i686-pc-windows-msvc` and `x86_64-pc-windows-msvc` targets). No existing Bijoy Bayanno installation is needed.

Build both x86 and x64 packages:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File _tools\build-64.ps1
```

Build the full setup executable (`dist\Installer\BijoyBayanno-Setup.exe`):

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File _tools\build-installer.ps1
```

GitHub Actions (`.github/workflows/installer.yml`) runs this automatically on pushes to `main` that touch `src/` and attaches `BijoyBayanno-Setup.exe` to a new release.

## Notes

- **Activation**: Any activation code is accepted and saved. You can clear it from **Settings > General > Remove License**.
- **Bridge DLL**: Keep `bijoy_bridge.dll` and `resources.bin` in the same folder as the app executable.

## License

- Application, installer, and tools: [GNU GPL v3.0](LICENSE) (keeps forks and derivatives open source).
- Rust engine (`src/BijoyBridge/`): [MIT](src/BijoyBridge/LICENSE) or GPL-3.0-or-later.

See [NOTICE](NOTICE) for licensing and trademark details.
