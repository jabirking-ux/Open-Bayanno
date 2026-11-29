$ErrorActionPreference = 'Continue'
$dir = 'C:\Users\User\Documents\Open Bayanno\\_assets\\embedded'
$files = Get-ChildItem -LiteralPath $dir -Filter '*.resources' -File
foreach ($f in $files) {
  Write-Output ('=== FILE: ' + $f.Name + ' len=' + $f.Length + ' ===')
  $fs = [System.IO.File]::OpenRead($f.FullName)
  try {
    $rr = New-Object System.Resources.ResourceReader($fs)
    $n = 0
    foreach ($e in $rr) {
      $n++
      $name = $e.Key
      $typeName = $null
      $data = $null
      try {
        $rr.GetResourceData($name, [ref]$typeName, [ref]$data)
        $hex = if ($data -and $data.Length -ge 16) { [BitConverter]::ToString($data[0..15]) } else { '' }
        Write-Output (@($n, $typeName, $data.Length, $hex, $name) -join [char]9)
      } catch {
        Write-Output (@($n, 'ERROR', 0, '', $name + ' :: ' + $_.Exception.Message) -join [char]9)
      }
    }
    Write-Output ('COUNT=' + $n)
    $rr.Dispose()
  } catch {
    Write-Output ('OPEN ERROR: ' + $_.Exception.ToString())
  }
  $fs.Dispose()
}