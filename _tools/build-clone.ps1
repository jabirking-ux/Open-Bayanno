$root = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$proj = "$root\src\BijoyBayanno\BijoyBayanno.csproj"
$src  = 'C:\Program Files (x86)\Ananda Computers\Bijoy_Bayanno'
if (-not (Test-Path -LiteralPath $src)) { $src = "$root\src\Assets" }
$layouts = "$root\src\Layouts"
$out  = "$root\src\BijoyBayanno\bin\Release\net48"
$dist = "$root\dist\BijoyBayanno"

dotnet build $proj -c Release -v q --nologo 2>&1 | Tee-Object -Variable buildOut | Out-String -Width 240
if ($LASTEXITCODE -ne 0) { Write-Output ($buildOut | Out-String); throw 'build failed' }

# Externalize the 9 .resources blobs into a deflate-compressed sidecar beside the EXE.
$sidecarOut = "$out\resources.bin"
$resDir = "$root\_assets\raw\resources"
$resInputs = @(Get-ChildItem -LiteralPath $resDir -Filter *.resources -File | Sort-Object Name | ForEach-Object { $_.FullName })
if ($resInputs.Count -ne 9) { throw "expected 9 source .resources files in $resDir, found $($resInputs.Count)" }
& dotnet run --project "$root\_tools\sidecar\MakeSidecar.csproj" -c Release -v q -- $sidecarOut @resInputs
if ($LASTEXITCODE -ne 0) { throw 'sidecar generation failed' }

Remove-Item -Recurse -Force -LiteralPath "$out\Layouts" -ErrorAction SilentlyContinue
Remove-Item -Recurse -Force -LiteralPath "$out\Icons" -ErrorAction SilentlyContinue
Copy-Item -Recurse -Force -LiteralPath $layouts -Destination "$out\Layouts"
Copy-Item -Recurse -Force -LiteralPath "$src\Icons"   -Destination "$out\Icons"

Remove-Item -Recurse -Force -LiteralPath $dist -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $dist | Out-Null
Copy-Item -Force "$out\*" -Destination $dist -Recurse
Copy-Item -Force $sidecarOut -Destination "$dist\resources.bin"
Get-ChildItem -LiteralPath $dist -Recurse -Filter *.pdb -File | Remove-Item -Force
Get-ChildItem -LiteralPath $dist -Recurse -Filter Thumbs.db -File | Remove-Item -Force
Get-ChildItem -LiteralPath $dist -Filter Bijoy52.ico -File | Remove-Item -Force

function Hash($p) { (Get-FileHash -Algorithm SHA256 -LiteralPath $p).Hash.ToLowerInvariant() }
$checks = @(
  @('config', "$src\BijoyBayanno.exe.config", "$dist\BijoyBayanno.exe.config"),
  @('Icons\Classic.ico', "$src\Icons\Classic.ico", "$dist\Icons\Classic.ico"),
  @('Icons\Unicode.ico', "$src\Icons\Unicode.ico", "$dist\Icons\Unicode.ico"),
  @('Layouts\01 Bijoy  Classic.xml', "$layouts\01 Bijoy  Classic.xml", "$dist\Layouts\01 Bijoy  Classic.xml"),
  @('Layouts\03 Unicode.xml', "$layouts\03 Unicode.xml", "$dist\Layouts\03 Unicode.xml"),
  @('Layouts\04 Probhat.xml', "$layouts\04 Probhat.xml", "$dist\Layouts\04 Probhat.xml")
)
foreach ($c in $checks) {
  $a = Hash $c[1]; $b = Hash $c[2]
  "{0}|{1}|{2}" -f $c[0], $(if ($a -eq $b) {'MATCH'} else {'DIFF'}), $b.Substring(0,16)
}
"EXE|$((Get-Item "$dist\BijoyBayanno.exe").Length)|$(Hash "$dist\BijoyBayanno.exe")"
"SIDECAR|$((Get-Item "$dist\resources.bin").Length)|$(Hash "$dist\resources.bin")"
& "$root\_tools\build-bridge.ps1"
& "$root\_tools\install-shortcut.ps1" | Out-Null
