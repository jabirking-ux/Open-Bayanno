# Open Bayanno — reconstruction workspace

Target: `C:\Program Files (x86)\Ananda Computers\Bijoy_Bayanno\BijoyBayanno.exe`

## Evidence
- `_rea/` — REA static Evidence (managed artifact, managed members, PE resources)
- `_analysis/` — subagent findings (UI spec, layouts, behavior, assets, decompilation)
- `_assets/` — byte-exact extracted visual assets
- `_decompiled/` — reconstructed C#/VB/CIL where available
- `_tools/` — extraction and build scripts

## Build
`dotnet build src\OpenBayanno\OpenBayanno.csproj`

This is a reconstruction from static evidence. Observations (REA evidence) are kept
separate from design choices made to fill gaps.

## Status
- Runtime-ready clone: `dist/BijoyBayanno/BijoyBayanno.exe`
- Build: `powershell -NoProfile -ExecutionPolicy Bypass -File _tools\build-clone.ps1`
- Branding has been reverted to the **original Bijoy Bayanno**: window/title text,
  layout names ("Bijoy Classic" / "Unicode"), the original Bengali "বিজয় বায়ান্নো"
  top-bar logo and splash artwork, `Bijoy52.ico` and `Bijoy Bayanno` shortcuts.
  No rebranded `OpenBayanno-*.png/ico` files are generated or shipped in `dist/`.
- Functional patches are retained: the activation form is skipped at startup (any-code
  activation is still patched in source) and the global keyboard hook is unhooked on exit.
- Verification: `_analysis/final-verification.md`, script `_tools/verify-rebrand-revert.ps1`.
  `_tools/build-rust.ps1`. Window title `Bijoy Bayanno (Rust)`; selection box shows
  `Bijoy Classic` / `Unicode`, never "Open Bayanno".

- Portable Rust converter (no GUI): `dist\OpenBayannoPortable\openbayanno-portable.exe` — build with `_tools\build-portable.ps1`.

- Native bridge: `dist\BijoyBayanno\bijoy_bridge.dll` (Rust, 32-bit) handles layout XML parsing and Juk lookup for the C# clone. Keep it beside the EXE.

- Fast Rust installer: `dist\Installer\BijoyBayanno-Setup.exe` — build with `_tools\build-installer.ps1`; install with `[TARGET_DIR] [--silent] [--no-shortcuts]`.
