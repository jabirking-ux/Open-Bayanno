$ErrorActionPreference='Stop'
$root = Split-Path -Parent $PSScriptRoot
$proj="$root\src\BijoyInstaller"
$dist="$root\dist\OpenBayanno"
$zip="$proj\payload.zip"
$out="$root\dist\Installer"

Get-Process -Name BijoyBayanno -ErrorAction SilentlyContinue | ForEach-Object { $_.Kill(); $_.WaitForExit() }
& "$root\_tools\build-64.ps1" 
if(Test-Path -LiteralPath $zip){Remove-Item -LiteralPath $zip -Force}
Compress-Archive -Path "$dist\*" -DestinationPath $zip -CompressionLevel Optimal
Push-Location $proj
cargo build --release 
if($LASTEXITCODE -ne 0){throw 'installer build failed'}
Pop-Location
New-Item -ItemType Directory -Force -Path $out 
Copy-Item -Force "$proj\target\release\bijoy-installer.exe" "$out\BijoyBayanno-Setup.exe"
"SETUP=$out\BijoyBayanno-Setup.exe"

# Optional final compression: UPX --best --lzma (~40% smaller installer).
$upxCmd = Get-Command upx -ErrorAction SilentlyContinue
if ($null -ne $upxCmd) {
  $setup = "$out\BijoyBayanno-Setup.exe"
  & $upxCmd.Source --best --lzma $setup | Out-String -Width 200
  "PACKED_SETUP=$((Get-Item $setup).Length) bytes"
} else {
  "UPX_NOT_FOUND (installer left uncompressed)"
}

"PAYLOAD_ZIP=$((Get-Item $zip).Length) bytes"