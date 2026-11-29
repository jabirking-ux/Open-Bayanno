$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type @'
using System;
using System.Text;
using System.Runtime.InteropServices;
public class UV {
  [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr hdc, uint flags);
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern IntPtr SendMessage(IntPtr h, uint m, IntPtr w, StringBuilder s);
  [DllImport("user32.dll")] public static extern IntPtr SendMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern IntPtr FindWindowEx(IntPtr parent, IntPtr childAfter, string className, string windowName);
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left,Top,Right,Bottom; }
}
'@
$root='C:\Users\User\Documents\Open Bayanno'
$dir="$root\_runtime"; New-Item -ItemType Directory -Force -Path $dir | Out-Null
function Kill-App($names){ foreach($n in $names){ Get-Process -Name $n -ErrorAction SilentlyContinue | ForEach-Object { $_.Kill(); $_.WaitForExit() } } }
function Find-Win($procId,[string]$name,[int]$timeoutMs=6000){
  $deadline=(Get-Date).AddMilliseconds($timeoutMs)
  while((Get-Date) -lt $deadline){
    $all=[System.Windows.Automation.AutomationElement]::RootElement.FindAll([System.Windows.Automation.TreeScope]::Children,[System.Windows.Automation.Condition]::TrueCondition)
    for($i=0;$i -lt $all.Count;$i++){
      $e=$all.Item($i); $c=$e.Current
      if($c.ProcessId -eq $procId -and ($name -eq '' -or $c.Name -eq $name)){ return $e }
    }
    Start-Sleep -Milliseconds 100
  }
  return $null
}
function Shot([IntPtr]$h,[string]$path){
  $r=New-Object UV+RECT; [void][UV]::GetWindowRect($h,[ref]$r)
  $w=$r.Right-$r.Left; $ht=$r.Bottom-$r.Top
  $bmp=New-Object System.Drawing.Bitmap($w,$ht); $g=[System.Drawing.Graphics]::FromImage($bmp)
  $dc=$g.GetHdc(); [void][UV]::PrintWindow($h,$dc,2); $g.ReleaseHdc($dc); $g.Dispose()
  $bmp.Save($path,[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
  "SHOT=$path ${w}x${ht}"
}
function Combo-Items($window){
  $nodes=$window.FindAll([System.Windows.Automation.TreeScope]::Descendants,[System.Windows.Automation.Condition]::TrueCondition)
  $items=@()
  for($i=0;$i -lt $nodes.Count;$i++){
    $n=$nodes.Item($i)
    if($n.Current.ClassName -like '*COMBOBOX*' -and $n.Current.NativeWindowHandle -ne 0){
      $h=[IntPtr]$n.Current.NativeWindowHandle
      $count=[int][UV]::SendMessage($h,0x0146,[IntPtr]::Zero,[IntPtr]::Zero) # CB_GETCOUNT
      for($j=0;$j -lt $count;$j++){
        $sb=New-Object System.Text.StringBuilder 256
        [void][UV]::SendMessage($h,0x0148,[IntPtr]$j,$sb) # CB_GETLBTEXT
        $items+=$sb.ToString()
      }
      break
    }
  }
  return $items
}
function Diff-Region([string]$a,[string]$b,[int]$x,[int]$y,[int]$w,[int]$h){
  $ba=New-Object System.Drawing.Bitmap($a); $bb=New-Object System.Drawing.Bitmap($b)
  $n=0
  $maxX=[Math]::Min([Math]::Min($x+$w,$ba.Width),$bb.Width)
  $maxY=[Math]::Min([Math]::Min($y+$h,$ba.Height),$bb.Height)
  for($i=$x;$i -lt $maxX;$i++){
    for($j=$y;$j -lt $maxY;$j++){
      $pa=$ba.GetPixel($i,$j); $pb=$bb.GetPixel($i,$j)
      if($pa.R -ne $pb.R -or $pa.G -ne $pb.G -or $pa.B -ne $pb.B){$n++}
    }
  }
  $ba.Dispose(); $bb.Dispose(); return $n
}

# --- C# clone ---
Kill-App @('BijoyBayanno','OpenBayannoRust')
$p=Start-Process -FilePath "$root\dist\BijoyBayanno\BijoyBayanno.exe" -PassThru
Start-Sleep -Milliseconds 250
$splash=Find-Win $p.Id 'Splash' 3000
if($null -eq $splash){'SPLASH=MISSING'}else{
  'SPLASH_TITLE=' + $splash.Current.Name
  Shot ([IntPtr]$splash.Current.NativeWindowHandle) "$dir\reverted-splash.png"
}
$main=Find-Win $p.Id 'Bijoy Bayanno' 8000
if($null -eq $main){'MAIN=MISSING'}else{
  'MAIN_TITLE=' + $main.Current.Name
  Shot ([IntPtr]$main.Current.NativeWindowHandle) "$dir\reverted-main.png"
  'COMBO=' + ((Combo-Items $main) -join '|')
  'LOGO_DIFF_VS_ORIGINAL_CAPTURE=' + (Diff-Region "$dir\reverted-main.png" "$dir\original-after.png" 3 2 87 22)
}
# splash artwork comparison with byte-exact original background
if(Test-Path "$dir\reverted-splash.png"){
  'SPLASH_DIFF_VS_ORIGINAL_ART=' + (Diff-Region "$dir\reverted-splash.png" "$root\_assets\raw\decoded\BijoyBayanno.frmSplash.resources__this.BackgroundImage.jpg" 0 0 240 276)
}
Kill-App @('BijoyBayanno')
Start-Sleep -Milliseconds 250

# --- Rust rewrite ---
$p2=Start-Process -FilePath "$root\dist\OpenBayannoRust\OpenBayannoRust.exe" -PassThru
$rw=Find-Win $p2.Id '' 5000
if($null -eq $rw){'RUST=MISSING'}else{
  'RUST_TITLE=' + $rw.Current.Name
  'RUST_COMBO=' + ((Combo-Items $rw) -join '|')
  Shot ([IntPtr]$rw.Current.NativeWindowHandle) "$dir\reverted-rust.png"
}
Kill-App @('OpenBayannoRust','BijoyBayanno')
'DONE'
