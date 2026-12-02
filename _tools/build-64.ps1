$ErrorActionPreference='Stop'
$root = Split-Path -Parent $PSScriptRoot
$proj="$root\src\BijoyBayanno\BijoyBayanno.csproj"
$src="$root\src"
$pkg="$root\dist\OpenBayanno"
$x64="$pkg\x64"
$x86="$pkg\x86"

Get-Process -Name BijoyBayanno,BijoyBayanno-x64 -ErrorAction SilentlyContinue | ForEach-Object { $_.Kill(); $_.WaitForExit() }

# clean package
Remove-Item -Recurse -Force -LiteralPath $pkg -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $x64,$x86 

# build x86 (existing script keeps dist\BijoyBayanno too)
& "$root\_tools\build-clone.ps1" 
if($LASTEXITCODE -ne 0){throw 'x86 build failed'}

# build x64 into its own output/intermediate paths
dotnet build $proj -c Release -p:PlatformTarget=x64 -p:BaseIntermediateOutputPath=obj\x64\ -v q --nologo
if($LASTEXITCODE -ne 0){throw "x64 build failed exit=$LASTEXITCODE"}
New-Item -ItemType Directory -Force -Path $x64 
Get-ChildItem -LiteralPath "$root\src\BijoyBayanno\bin\Release\net48" -File | Copy-Item -Destination $x64 -Force
Copy-Item -Force "$root\src\BijoyBayanno\app.config" "$x64\BijoyBayanno.exe.config"

Copy-Item -Force "$x64\BijoyBayanno.exe.config" "$x64\BijoyBayanno-x64.exe.config"
# native resources must match the original
& "$root\_tools\patch-rsrc.ps1" -ClonePath "$x64\BijoyBayanno.exe" 
Rename-Item -LiteralPath "$x64\BijoyBayanno.exe" -NewName 'BijoyBayanno-x64.exe' -Force

# x64 Rust bridge
Push-Location "$root\src\BijoyBridge"
cargo build --release --target x86_64-pc-windows-msvc 
if($LASTEXITCODE -ne 0){throw 'x64 bridge failed'}
Pop-Location
Copy-Item -Force "$root\src\BijoyBridge\target\x86_64-pc-windows-msvc\release\bijoy_bridge.dll" "$x64\bijoy_bridge.dll"

# copy x86 build + x86 bridge
Copy-Item -Force "$root\dist\BijoyBayanno\*" -Destination $x86 -Recurse
Rename-Item -LiteralPath "$x86\BijoyBayanno.exe" -NewName 'BijoyBayanno-x86.exe' -Force

# resources.bin must sit beside each EXE (the runtime loads it from Application.StartupPath)
Copy-Item -Force "$root\src\BijoyBayanno\bin\Release\net48\resources.bin" -Destination "$x64\resources.bin"
Copy-Item -Force "$root\dist\BijoyBayanno\resources.bin" -Destination "$x86\resources.bin"

Copy-Item -Force "$x86\BijoyBayanno.exe.config" "$x86\BijoyBayanno-x86.exe.config"

# data files for both
foreach($d in @($x64,$x86)){
  Remove-Item -Recurse -Force -LiteralPath "$d\Icons\Icons" -ErrorAction SilentlyContinue
  Remove-Item -Recurse -Force -LiteralPath "$d\Layouts\Layouts" -ErrorAction SilentlyContinue
  Copy-Item -Recurse -Force "$src\Layouts" "$d\Layouts"
  Copy-Item -Recurse -Force "$root\dist\BijoyBayanno\Icons" "$d\Icons"
  Copy-Item -Force "$root\src\Assets\Bijoy52.ico" "$d\Bijoy52.ico"
}

# remove duplicates copied from the legacy dist, then keep only clean data
foreach($d in @($x64,$x86)){
  Remove-Item -Recurse -Force -LiteralPath "$d\Icons\Icons" -ErrorAction SilentlyContinue
  Remove-Item -Recurse -Force -LiteralPath "$d\Layouts\Layouts" -ErrorAction SilentlyContinue
}


# uninstaller (32-bit, works on both architectures)
Push-Location "$root\src\BijoyUninstaller"
cargo build --release --target i686-pc-windows-msvc
if($LASTEXITCODE -ne 0){throw 'uninstaller build failed'}
Pop-Location
Copy-Item -Force "$root\src\BijoyUninstaller\target\i686-pc-windows-msvc\release\bijoy-uninstaller.exe" "$pkg\RemoveBayanno.exe"

# launcher (32-bit, runs everywhere) at package root
Push-Location "$root\src\BijoyLauncher"
cargo build --release --target i686-pc-windows-msvc 
Pop-Location
Copy-Item -Force "$root\src\BijoyLauncher\target\i686-pc-windows-msvc\release\bijoy-launcher.exe" "$pkg\BijoyBayanno.exe"

Get-ChildItem $pkg -Recurse -File | Select-Object FullName,Length | Format-Table -AutoSize | Out-String -Width 240
"PACKAGE=$pkg"
