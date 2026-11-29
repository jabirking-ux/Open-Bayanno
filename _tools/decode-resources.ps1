$ErrorActionPreference = 'Continue'
Add-Type -AssemblyName System.Drawing
$root = 'C:\Users\User\Documents\Open Bayanno\\_assets\\embedded'
$rawRoot = Join-Path $root 'raw'
$recRoot = Join-Path $root 'recovered'
New-Item -ItemType Directory -Force -Path $rawRoot | Out-Null
New-Item -ItemType Directory -Force -Path $recRoot | Out-Null
$sha = New-Object System.Security.Cryptography.SHA256Managed
function Get-Sha($bytes) { if ($null -eq $bytes) { return '' }; return ([BitConverter]::ToString($sha.ComputeHash($bytes)).Replace('-','').ToLower()) }
$files = Get-ChildItem -LiteralPath $root -Filter '*.resources' -File
foreach ($f in $files) {
  $rawDir = Join-Path $rawRoot $f.BaseName
  $recDir = Join-Path $recRoot $f.BaseName
  New-Item -ItemType Directory -Force -Path $rawDir | Out-Null
  New-Item -ItemType Directory -Force -Path $recDir | Out-Null
  $fs = [System.IO.File]::OpenRead($f.FullName)
  $rr = New-Object System.Resources.ResourceReader($fs)
  $n = 0
  foreach ($e in $rr) {
    $n++
    $name = $e.Key
    $typeName = $null; $data = $null
    try { $rr.GetResourceData($name, [ref]$typeName, [ref]$data) } catch { Write-Output ('DATAERR`t' + $f.Name + '`t' + $name + '`t' + $_.Exception.Message); continue }
    $safe = ($name -replace '[^A-Za-z0-9._-]', '_')
    $prefix = ('{0:D2}' -f $n) + '-' + $safe
    [System.IO.File]::WriteAllBytes((Join-Path $rawDir ($prefix + '.bin')), $data)
    $rawHash = Get-Sha $data
    $sig = ''
    $png = [byte[]](0x89,0x50,0x4E,0x47,0x0D,0x0A,0x1A,0x0A)
    for ($i=0; $i -lt $data.Length - 8; $i++) {
      $match = $true
      for ($j=0; $j -lt 8; $j++) { if ($data[$i+$j] -ne $png[$j]) { $match = $false; break } }
      if ($match) { $sig = 'PNG-at-' + $i; break }
    }
    if ($sig -eq '' -and $data.Length -gt 2 -and $data[0] -eq 0x42 -and $data[1] -eq 0x4D) { $sig = 'BMP-at-0' }
    $out = @($f.Name, $n, $name, $typeName.Split(',')[0], $data.Length, $rawHash, $sig)
    try {
      $ms = New-Object System.IO.MemoryStream(,$data)
      $bf = New-Object System.Runtime.Serialization.Formatters.Binary.BinaryFormatter
      $obj = $bf.Deserialize($ms)
      if ($obj -is [System.Drawing.Bitmap]) {
        $bmp = $obj
        $p = Join-Path $recDir ($prefix + '.png')
        $bmp.Save($p, [System.Drawing.Imaging.ImageFormat]::Png)
        $saved = [System.IO.File]::ReadAllBytes($p)
        $out += ($bmp.Width.ToString() + 'x' + $bmp.Height.ToString())
        $out += $bmp.PixelFormat.ToString()
        $out += $bmp.RawFormat.ToString()
        $out += (Get-Sha $saved)
        $out += ('recovered/' + $f.BaseName + '/' + $prefix + '.png')
        $bmp.Dispose()
      } elseif ($obj -is [System.Drawing.Icon]) {
        $ico = $obj
        $p = Join-Path $recDir ($prefix + '.ico')
        $ms2 = New-Object System.IO.MemoryStream
        $ico.Save($ms2)
        [System.IO.File]::WriteAllBytes($p, $ms2.ToArray())
        $saved = [System.IO.File]::ReadAllBytes($p)
        $out += ($ico.Width.ToString() + 'x' + $ico.Height.ToString())
        $out += 'Icon'
        $out += 'Icon'
        $out += (Get-Sha $saved)
        $out += ('recovered/' + $f.BaseName + '/' + $prefix + '.ico')
        $ico.Dispose()
      } else { $out += ('UNEXPECTED-TYPE:' + $obj.GetType().FullName) }
      $ms.Dispose()
    } catch { $out += ('DESER-ERROR: ' + $_.Exception.GetType().Name + ': ' + $_.Exception.Message) }
    Write-Output ($out -join [char]9)
  }
  Write-Output ('COUNT=' + $n)
  $rr.Dispose(); $fs.Dispose()
}