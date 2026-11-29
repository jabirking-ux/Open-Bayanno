$ErrorActionPreference='Stop'
$root='C:\Users\User\Documents\Open Bayanno'
$exe="$root\dist\BijoyBayanno\BijoyBayanno.exe"
if(-not (Test-Path -LiteralPath $exe)){throw "missing $exe"}
$shell=New-Object -ComObject WScript.Shell
$targets=@(
  [Environment]::GetFolderPath('DesktopDirectory')
  [Environment]::GetFolderPath('Programs')
)
foreach($dir in $targets){
  foreach($old in 'Open Bayanno.lnk','Open Bayanno (Rust).lnk','Bijoy Bayanno (Rust).lnk'){
    $oldLnk=Join-Path $dir $old
    if(Test-Path -LiteralPath $oldLnk){Remove-Item -LiteralPath $oldLnk -Force;"REMOVED=$oldLnk"}
  }
  $lnk=Join-Path $dir 'Bijoy Bayanno.lnk'
  $sc=$shell.CreateShortcut($lnk)
  $sc.TargetPath=$exe
  $sc.WorkingDirectory=Split-Path $exe
  $sc.IconLocation="$exe,0"
  $sc.Description='Bijoy Bayanno - reconstructed clone'
  $sc.Save()
  "SHORTCUT=$lnk"
}
