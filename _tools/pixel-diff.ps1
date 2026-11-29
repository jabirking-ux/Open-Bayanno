param([string]$a,[string]$b,[string]$diffPath,[int]$exX=-1,[int]$exY=-1,[int]$exW=0,[int]$exH=0)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$ia=[System.Drawing.Bitmap]::FromFile($a)
$ib=[System.Drawing.Bitmap]::FromFile($b)
if($ia.Width -ne $ib.Width -or $ia.Height -ne $ib.Height){"SIZE_MISMATCH";exit 2}
$w=$ia.Width;$h=$ia.Height
$diff=New-Object System.Drawing.Bitmap($w,$h)
$count=0;$excluded=0;$maxd=0;$minx=$w;$miny=$h;$maxx=-1;$maxy=-1
for($y=0;$y -lt $h;$y++){
  for($x=0;$x -lt $w;$x++){
    $pa=$ia.GetPixel($x,$y);$pb=$ib.GetPixel($x,$y)
    $d=[Math]::Max([Math]::Abs($pa.R-$pb.R),[Math]::Max([Math]::Abs($pa.G-$pb.G),[Math]::Abs($pa.B-$pb.B)))
    if($d -eq 0){$diff.SetPixel($x,$y,[System.Drawing.Color]::FromArgb(0,0,0,0));continue}
    $isEx=($exW -gt 0 -and $x -ge $exX -and $x -lt ($exX+$exW) -and $y -ge $exY -and $y -lt ($exY+$exH))
    if($isEx){$excluded++;$diff.SetPixel($x,$y,[System.Drawing.Color]::FromArgb(255,0,0,255))}
    else{
      $count++;if($d -gt $maxd){$maxd=$d}
      if($x -lt $minx){$minx=$x};if($x -gt $maxx){$maxx=$x};if($y -lt $miny){$miny=$y};if($y -gt $maxy){$maxy=$y}
      $diff.SetPixel($x,$y,[System.Drawing.Color]::FromArgb(255,255,0,0))
    }
  }
}
if($diffPath){$diff.Save($diffPath,[System.Drawing.Imaging.ImageFormat]::Png)}
"SIZE=$w x $h"
"DIFF_PIXELS=$count of $($w*$h)"
"EXCLUDED_PIXELS=$excluded"
"MAX_CHANNEL_DIFF=$maxd"
if($count -gt 0){"BBOX=$minx,$miny - $maxx,$maxy"}else{"BBOX=none"}
$ia.Dispose();$ib.Dispose();$diff.Dispose()