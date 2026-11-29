$ErrorActionPreference='Stop'
$root='C:\Users\User\Documents\Open Bayanno'
$proj="$root\src\BijoyInstaller"
$dist="$root\dist\BijoyBayanno"
$zip="$proj\payload.zip"
$out="$root\dist\Installer"

Get-Process -Name BijoyBayanno -ErrorAction SilentlyContinue | ForEach-Object { $_.Kill(); $_.WaitForExit() }
& "$root\_tools\build-clone.ps1" | Out-Null
if(Test-Path -LiteralPath $zip){Remove-Item -LiteralPath $zip -Force}
Compress-Archive -Path "$dist\*" -DestinationPath $zip -CompressionLevel Optimal
Push-Location $proj
cargo build --release | Out-Null
if($LASTEXITCODE -ne 0){throw 'installer build failed'}
Pop-Location
New-Item -ItemType Directory -Force -Path $out | Out-Null
Copy-Item -Force "$proj\target\release\bijoy-installer.exe" "$out\BijoyBayanno-Setup.exe"
"SETUP=$out\BijoyBayanno-Setup.exe"
"PAYLOAD_ZIP=$((Get-Item $zip).Length) bytes"