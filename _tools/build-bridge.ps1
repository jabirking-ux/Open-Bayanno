$ErrorActionPreference='Stop'
$root='C:\Users\User\Documents\Open Bayanno'
$proj="$root\src\BijoyBridge"
$dll="$proj\target\i686-pc-windows-msvc\release\bijoy_bridge.dll"
$dist="$root\dist\BijoyBayanno"
Push-Location $proj
cargo build --release --target i686-pc-windows-msvc | Out-Null
if($LASTEXITCODE -ne 0){throw 'bridge build failed'}
Pop-Location
if(Test-Path -LiteralPath $dll){
  Copy-Item -Force -LiteralPath $dll -Destination "$dist\bijoy_bridge.dll"
  "BRIDGE=$dist\bijoy_bridge.dll"
} else { throw "DLL not found: $dll" }