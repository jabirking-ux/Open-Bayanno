# Decompilation report: BijoyBayanno.exe

Date: 2026-11-28

## Target

- Path: `C:\Program Files (x86)\Ananda Computers\Bijoy_Bayanno\BijoyBayanno.exe`
- Size: 1,134,592 bytes; assembly v1.0.0.2; VB.NET WinForms, .NET Framework 4.5 (PE32 x86, IL-only).
- SHA-256 verified before and after decompilation: `30fa4653077c24537ba499bd8cdbce07a6482d4441f1b74af54186bd26f58060`.
- The target was **never executed or loaded**. ILSpy reads PE/CLI metadata and method bodies from the file only.

## Toolchain / versions

- .NET SDK `8.0.424` (`dotnet --version`); installed runtimes: .NET 8.0.14, 8.0.30 and 10.x (x64 and x86). **No .NET 6 runtime is installed.**
- REA CLI `6.7.0` (`rea --version`). Existing REA managed Evidence at `_rea\managed-artifact.json` and `_rea\managed-members.json` was left untouched and used only as a cross-check; REA's managed decompile provider was not needed.
- `dotnet-ildasm 0.12.2` was already installed globally (`dotnet tool list --global`); not used because ilspycmd succeeded.
- Installed decompiler: **ilspycmd / ICSharpCode.Decompiler 8.2.0.7535** at `C:\Users\User\Documents\Open Bayanno\_tools\ilspycmd\ilspycmd.exe`.
- NuGet.org was reachable; version list fetched from `https://api.nuget.org/v3-flatcontainer/ilspycmd/index.json`.

## Exact commands used

1. Environment checks:

```powershell
dotnet --version
rea --version
dotnet nuget list source
dotnet tool list --global
Get-FileHash -Algorithm SHA256 'C:\Program Files (x86)\Ananda Computers\Bijoy_Bayanno\BijoyBayanno.exe'
```

2. Attempted install of the latest ilspycmd (FAILED - see output below):

```powershell
New-Item -ItemType Directory -Force -Path 'C:\Users\User\Documents\Open Bayanno\_tools\ilspycmd' | Out-Null
dotnet tool install ilspycmd --tool-path 'C:\Users\User\Documents\Open Bayanno\_tools\ilspycmd'
```

Output (exit code 1), also saved to `_tools\ilspycmd-install.log`:

```text
Tool 'ilspycmd' failed to update due to the following:
The settings file in the tool's NuGet package is invalid: Format version is higher than supported. This tool may not be supported in this SDK version. Update your SDK.
Tool 'ilspycmd' failed to install. Contact the tool author for assistance.
```

3. Version query (HTTP GET via NuGet flat-container API) showed 8.2.0.7535 and 9.x/10.x/11.x releases; the latest tool's settings file exceeds what SDK 8.0.424 supports, so an SDK-8-compatible version was pinned.

4. Successful install:

```powershell
dotnet tool install ilspycmd --version 8.2.0.7535 --tool-path 'C:\Users\User\Documents\Open Bayanno\_tools\ilspycmd'
```

Output (exit code 0), also saved to `_tools\ilspycmd-install-8.2.log`:

```text
You can invoke the tool using the following command: ilspycmd
Tool 'ilspycmd' (version '8.2.0.7535') was successfully installed.
```

5. First run of the tool FAILED because 8.2 targets .NET 6:

```text
You must install or update .NET to run this application.
App: ...\_tools\ilspycmd\ilspycmd.exe
Framework: 'Microsoft.NETCore.App', version '6.0.0' (x64)
The following frameworks were found: 8.0.14, 8.0.30, 10.0.5, 10.0.7, 10.0.8, 10.0.10, 10.0.14
```

Fixed by setting `$env:DOTNET_ROLL_FORWARD = 'Major'` in the PowerShell session before every ilspycmd invocation. No new system software was installed.

```powershell
$env:DOTNET_ROLL_FORWARD = 'Major'
& '...\_tools\ilspycmd\ilspycmd.exe' --help
& '...\_tools\ilspycmd\ilspycmd.exe' --version
# ilspycmd: 8.2.0.7535 / ICSharpCode.Decompiler: 8.2.0.7535
```

6. Decompilation and exports (all exit code 0):

```powershell
$tool = 'C:\Users\User\Documents\Open Bayanno\_tools\ilspycmd\ilspycmd.exe'
$target = 'C:\Program Files (x86)\Ananda Computers\Bijoy_Bayanno\BijoyBayanno.exe'
$refdir = Split-Path $target
$root = 'C:\Users\User\Documents\Open Bayanno\_decompiled'

# single C# file
& $tool --disable-updatecheck -r $refdir -o "$root\single-file" $target
# full project: one C# file per type, nested namespace folders, .resx resources, app.config, app.ico
& $tool --disable-updatecheck -p --nested-directories -r $refdir -o "$root\project" $target
# CIL/IL dump (stdout redirected)
& $tool --disable-updatecheck -il -r $refdir $target 2>&1 | Tee-Object -FilePath "$root\il\BijoyBayanno.il"
# type inventory
foreach ($kind in @('c','i','s','d','e')) {
  & $tool --disable-updatecheck -l $kind $target 2>&1 | Add-Content -Encoding UTF8 "$root\type-list.txt"
}
```

Note: the combined form `-l c,i,s,d,e` produced no output (exit code 0); separate `-l <kind>` invocations were used instead.

## Result summary

| Item | Status |
| --- | --- |
| NuGet network access | OK |
| Latest ilspycmd install on SDK 8.0.424 | Failed: tool settings format too new |
| ilspycmd 8.2.0.7535 install | OK |
| Running tool on .NET 8 (no .NET 6 runtime) | OK with DOTNET_ROLL_FORWARD=Major |
| Whole-assembly C# project + resources | OK |
| Single-file C# output | OK |
| IL/CIL export | OK |
| Type inventory | OK |
| REA managed decompiler | Not required; existing REA Evidence used as cross-check only |

## Recovered files (all under `C:\Users\User\Documents\Open Bayanno\_decompiled`)

C# project (`project\`, one file per type):

- `BijoyBayanno.csproj`, `app.config`, `app.ico`
- `Properties\AssemblyInfo.cs`
- `BijoyBayanno\clsHandleInfo.cs`, `clsLayouts.cs`, `frmDictionary.cs`, `frmDlg.cs`, `frmLayoutCreator.cs`, `frmMain.cs`, `frmOptions.cs`, `frmRegistration.cs`, `frmSplash.cs`, `mHandleInfo.cs`, `modFindLayouts.cs`, `modKeyboard.cs`, `modMouse.cs`, `myButton.cs`, `myFunctions.cs`, `NativeMethods.cs`
- `BijoyBayanno\My\MyApplication.cs`, `MyComputer.cs`, `MyProject.cs`, `MySettings.cs`, `MySettingsProperty.cs`, `Resources\Resources.cs`

Resources exported by ILSpy into the project directory:

- `BijoyBayanno.frmLayoutCreator.resx` (26,254 bytes)
- `BijoyBayanno.frmMain.resx` (402,108 bytes)
- `BijoyBayanno.frmOptions.resx` (5,734 bytes)
- `BijoyBayanno.frmRegistration.resx` (175,857 bytes)
- `BijoyBayanno.frmSplash.resx` (87,053 bytes)
- `BijoyBayanno.Resources.resx` (429,963 bytes; images/icons are embedded as base64 streams)

Other outputs:

- `single-file\BijoyBayanno.decompiled.cs` (348,965 bytes) - entire assembly as one C# file.
- `il\BijoyBayanno.il` (1,995,236 bytes) - full CIL/IL listing with types, methods, metadata and instruction bodies.
- `type-list.txt` - 25 classes, 6 structs, 1 delegate and 4 enums.

## Known limitations

- Decompiled C# is a **reconstruction** of CIL, not the original VB.NET source. Identifier names that survive are mostly metadata names; local names, comments and original formatting are lost.
- ilspycmd emits C# only. VB.NET-specific constructs are distorted: the `My.*` application model becomes generated helper classes; VB runtime calls appear as `Operators.*`, `Conversions.*`, `Strings.*`, `Interaction.MsgBox` and `ProjectData.SetProjectError`; `WithEvents`/`Handles` become ordinary event subscriptions; late-bound/Option Strict Off expressions appear as object arithmetic.
NaN
- No portable PDB was available, so there are no original source line numbers or variable names; sequence points are unavailable.
- The generated project is a readable artifact, **not guaranteed to compile**. .NET Framework 4.5 reference assemblies and the original VB runtime/version-specific dependencies are not installed here. The decompiled output was not edited or rebuilt.
- Resources are represented as `.resx` (binary data in base64) plus `app.ico`; individual embedded images were not extracted as separate files because ILSpy's project export keeps them in `.resx`.
- The IL dump is a textual reconstruction from metadata; it was produced without executing or loading the target.
- Line numbers quoted in `source-highlights.md` refer to the decompiled files in `project\`, not to any original source.
