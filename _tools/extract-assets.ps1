$ErrorActionPreference = 'Stop'
$src = 'C:\Program Files (x86)\Ananda Computers\Bijoy_Bayanno'
$out = 'C:\Users\User\Documents\Open Bayanno\_assets'
New-Item -ItemType Directory -Force -Path (Join-Path $out 'originals\Icons'),(Join-Path $out 'originals\thumbsdb-images'),(Join-Path $out 'pe-icons'),(Join-Path $out 'embedded') | Out-Null
function Hash($p) { return (Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash.ToLower() }
# 1. byte-exact copies of original visual files
$copies = @('Bijoy(Bayanno).bmp','Ekushe.bmp','Bijoy52.ico','Icons\Classic.ico','Icons\Unicode.ico','Icons\Thumbs.db')
foreach ($c in $copies) { $s=Join-Path $src $c; $d=Join-Path $out ('originals\'+$c); Copy-Item -LiteralPath $s -Destination $d -Force; if ((Hash $s) -ne (Hash $d)) { throw ('copy mismatch '+$c) } }
# 2. PE icon payloads - offsets from _rea/pe-resources.json
$exe = Join-Path $src 'BijoyBayanno.exe'
$fs = [System.IO.File]::OpenRead($exe); $br = New-Object System.IO.BinaryReader($fs)
$icons = @(
  @{id=2; off=997168; len=67624; sha='1861829bc407733bbc48c13a220cb26beaebf18320bc998af267c6fd9be34c2f'; name='pe-icon-2-128x128-32bpp.bin'},
  @{id=3; off=1064792; len=38056; sha='51ceb05cf153c9b30ac297274e86ab536fdc05c3af7ad0552358d2dbcefbf98a'; name='pe-icon-3-96x96-32bpp.bin'},
  @{id=4; off=1102848; len=16936; sha='627f9ea877615497598b51c258c809c45e0388ee6135e2d719114f45ddc7fad1'; name='pe-icon-4-64x64-32bpp.bin'},
  @{id=5; off=1119784; len=9640; sha='7286e24d9fc3520eb6e68c415116f3732f409e5b55973a72d59b300f53e7a0a5'; name='pe-icon-5-48x48-32bpp.bin'},
  @{id=6; off=1129424; len=4264; sha='8ac9cce85fec116a23d0e2ee0a1a20f5c9bd83c87809e0fa157aae90c92964af'; name='pe-icon-6-32x32-32bpp.bin'}
)
foreach ($i in $icons) { $fs.Position=$i.off; $b=$br.ReadBytes($i.len); $d=Join-Path $out ('pe-icons\'+$i.name); [System.IO.File]::WriteAllBytes($d,$b); if ((Hash $d) -ne $i.sha) { throw ('icon mismatch '+$i.name) } }
# group icon directory + version resource (metadata, not pixels)
$fs.Position=1133688; $b=$br.ReadBytes(76); [System.IO.File]::WriteAllBytes((Join-Path $out 'pe-icons\pe-groupicon-32512-76b.bin'),$b)
$br.Dispose(); $fs.Dispose()
# 3. embedded .resources blobs: CLI resources base RVA 8272 -> file offset 1104
$res = @(
  @{name='frmOptions.resources'; decl=0; len=3116; sha='8266bc266b4d9087e321a159ea4ac34ea4c92476191c4a6bdddf086d20c31191'},
  @{name='Resources.resources'; decl=3120; len=320549; sha='1c7b3a0fc7ef61011f34d03dcd1d69f6c654d2e33c5c9526461dfcb72c22a3a3'},
  @{name='frmLayoutCreator.resources'; decl=323673; len=18508; sha='ded02d32b02863b9ead15c43e026772927f047ada42a37c9546f4b4b754dbe93'},
  @{name='myButton.resources'; decl=342185; len=180; sha='e13ed2c59366d0eea74863fd71a81f0cb977cce1edfde304fc538690a4f6ac89'},
  @{name='frmRegistration.resources'; decl=342369; len=130664; sha='c089d200ba40bb1a4323a415e6b609f280c034aada22757f6cb20f0182c8bac4'},
  @{name='frmDlg.resources'; decl=473037; len=180; sha='e13ed2c59366d0eea74863fd71a81f0cb977cce1edfde304fc538690a4f6ac89'},
  @{name='frmDictionary.resources'; decl=473221; len=180; sha='e13ed2c59366d0eea74863fd71a81f0cb977cce1edfde304fc538690a4f6ac89'},
  @{name='frmMain.resources'; decl=473405; len=300431; sha='4fdd2c517a613d45487ffa6acb6869986115d240964362c73ca36247b839f330'},
  @{name='frmSplash.resources'; decl=773840; len=64127; sha='08b90a2486df2943894961bf097da5582ae5e1d9a3929b37dc38edf9d56e1d15'}
)
$data = [System.IO.File]::ReadAllBytes($exe)
foreach ($r in $res) { $p=1104+$r.decl; $prefix=[BitConverter]::ToUInt32($data,$p); if ($prefix -ne $r.len) { throw ('length prefix mismatch '+$r.name) }; $b=New-Object byte[] $r.len; [Array]::Copy($data,$p+4,$b,0,$r.len); $d=Join-Path $out ('embedded\'+$r.name); [System.IO.File]::WriteAllBytes($d,$b); if ((Hash $d) -ne $r.sha) { throw ('resource mismatch '+$r.name) } }
Write-Output 'ALL EXTRACTIONS VERIFIED'