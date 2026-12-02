param([string]$ClonePath)
$root = Split-Path -Parent $PSScriptRoot
$ErrorActionPreference='Stop'
$origPath = 'C:\Program Files (x86)\Ananda Computers\Bijoy_Bayanno\BijoyBayanno.exe'
if (-not (Test-Path -LiteralPath $origPath)) { $origPath = "$root\src\Assets\BijoyBayanno-original.bin" }
if ([string]::IsNullOrEmpty($ClonePath)) { $ClonePath = "$root\src\BijoyBayanno\bin\Release\net48\BijoyBayanno.exe" }
$clonePath = $ClonePath
function U32([byte[]]$b,[int]$o){[BitConverter]::ToUInt32($b,$o)}
function S32([byte[]]$b,[int]$o,[uint32]$v){[Array]::Copy([BitConverter]::GetBytes($v),0,$b,$o,4)}
function U16([byte[]]$b,[int]$o){[BitConverter]::ToUInt16($b,$o)}
function Sec([byte[]]$b,[string]$nm){
  $e=[int](U32 $b 0x3C);$opt=$e+24;$n=U16 $b ($e+6);$so=$opt+(U16 $b ($e+20))
  for($i=0;$i -lt $n;$i++){$s=$so+$i*40;$name=[Text.Encoding]::ASCII.GetString($b,$s,8).TrimEnd([char]0);if($name -eq $nm){return @{s=$s;vsize=[int](U32 $b ($s+8));rva=[int](U32 $b ($s+12));rawSize=[int](U32 $b ($s+16));rawPtr=[int](U32 $b ($s+20));opt=$opt}}}
}
$o=[IO.File]::ReadAllBytes($origPath)
$c=[IO.File]::ReadAllBytes($clonePath)
$ors=Sec $o '.rsrc'
$crs=Sec $c '.rsrc'
$delta = $crs.rva - $ors.rva

# Copy the original Win32 resource tree into the clone's valid section layout
[Array]::Copy($o,$ors.rawPtr,$c,$crs.rawPtr,$ors.rawSize)

# Rewrite the absolute RVAs inside IMAGE_RESOURCE_DATA_ENTRY structures by delta
$script:count=0
function Walk([byte[]]$b,[int]$base,[int]$dirOffset,[int]$depth){
  if($depth -gt 8){return}
  $d=$base+$dirOffset
  $named=U16 $b ($d+12); $ids=U16 $b ($d+14); $n=$named+$ids
  for($i=0;$i -lt $n;$i++){
    $e=$d+16+$i*8
    $od=U32 $b ($e+4)
    if(($od -band 0x80000000) -ne 0){
      Walk $b $base ([int]($od -band 0x7FFFFFFF)) ($depth+1)
    } else {
      $de=$base+[int]$od
      $rva=U32 $b $de
      S32 $b $de ([uint32]([int64]$rva+$delta))
      $script:count++
    }
  }
}
Walk $c $crs.rawPtr 0 0

# Resource data directory points to the clone's section with the original's virtual size
$dd = if ((U16 $c $crs.opt) -eq 0x20b) { $crs.opt + 112 } else { $crs.opt + 96 }
S32 $c ($dd+16) ([uint32]$crs.rva)
S32 $c ($dd+20) ([uint32]$ors.vsize)
[IO.File]::WriteAllBytes($clonePath,$c)
Write-Output "RSRC_RELOCATED delta=$delta entries=$script:count"
