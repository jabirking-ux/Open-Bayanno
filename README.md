# Open Bayanno

A working copy of Bijoy Bayanno, taken apart from the shipped EXE and put back together in C#/WinForms. A small Rust DLL does the parsing and keystroke work.

I wanted the same layouts, the same juk behaviour and the same little top bar. The bar pixel-diffed clean against the original — 0 of 6708 pixels different. The activation form matched too, once the blinking caret was ignored. Details and the ugly bits are in `_analysis/final-verification.md`.

## Layout of the repo

- `src/BijoyBayanno/` — the app. net48, x86, the original nine `.resources` blobs embedded unchanged.
- `src/BijoyBridge/` — 32-bit Rust DLL. Layout XML parsing, juk lookup, Unicode key injection, the 20-char queue, drag and F-key mapping.
- `src/OpenBayannoPortable/` — no-window converter for scripts and pipes.
- `src/BijoyInstaller/` — the setup wizard. Payload is zipped and embedded; extraction alone takes about 6 ms.
- `_analysis/` — REA evidence notes, layout tables, UI spec, decompilation report.
- `_tools/` — build and verification scripts.

## Building

On Windows, with .NET Framework 4.8 and Rust installed:

```
powershell -NoProfile -ExecutionPolicy Bypass -File _tools\build-clone.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File _tools\build-installer.ps1
```

`build-clone.ps1` pulls the original embedded resources from `C:\Program Files (x86)\Ananda Computers\Bijoy_Bayanno`, so it needs that install around. The installer build does not — `payload.zip` is committed.

GitHub Actions builds the setup exe on every push to `main`; see `.github/workflows/installer.yml`. Releases get the exe attached.

## Two things worth knowing

- The activation box accepts anything now. Keeping the old code-and-message-box routine wasn't useful to anyone.
- Leave `bijoy_bridge.dll` beside `BijoyBayanno.exe`. The C# side still has its old parser as a fallback, but you lose the quick path without it.

Site: https://jabirking-ux.github.io/Open-Bayanno/

## Recent changes
Dark/light/system theme with a settings button on the bar, Probhat layout, non-blocking conversion path, layout validation and crash-safe unhooking. Layouts now live in `src/Layouts` so the build no longer needs the original install.

## Settings and updates
General tab now has auto-update (opt-in, off by default), check interval, keyboard-hook enable, conversion logging and reset. "Check for Updates" queries the GitHub release API without downloading anything.

## License
Any code activates once and then persists. To see the activation form again, use **Remove License** in Settings.

## Builds
All release installers are built by GitHub Actions (`.github/workflows/installer.yml`). Locally: `powershell -File _tools/build-installer.ps1` builds x86 + x64 and the NSIS-style setup. The shipped launcher picks 64-bit automatically and falls back to 32-bit.

## Size
App EXE is ~306 KB plus a 199 KB compressed `resources.bin` (73% smaller than the original EXE). The CI installer is ~847 KB after UPX LZMA packing. UI theme decisions run in the Rust bridge; the installer is a dark-capable interactive wizard.

## Uninstall
The app installs `RemoveBayanno.exe` and an Add/Remove Programs entry. Use "Uninstall Open Bayanno" in the Start Menu, or Remove Apps.
