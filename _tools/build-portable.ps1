$ErrorActionPreference='Stop'
$root='C:\Users\User\Documents\Open Bayanno'
$proj="$root\src\OpenBayannoPortable"
$out="$root\dist\OpenBayannoPortable"
Push-Location $proj
cargo build --release | Out-Null
if($LASTEXITCODE -ne 0){throw 'portable build failed'}
Pop-Location
Remove-Item -Recurse -Force -LiteralPath $out -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $out | Out-Null
Copy-Item -Force "$proj\target\release\openbayanno-portable.exe" "$out\openbayanno-portable.exe"
Copy-Item -Recurse -Force "$root\dist\BijoyBayanno\Layouts" "$out\Layouts"
"PORTABLE_EXE=$out\openbayanno-portable.exe"
