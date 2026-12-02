$ErrorActionPreference='Stop'
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type -AssemblyName System.Drawing
Add-Type @'
using System;using System.Text;using System.Collections.Generic;using System.Runtime.InteropServices;
public class VU {
 public delegate bool EP(IntPtr h, IntPtr l);
 [DllImport("user32.dll")] public static extern bool EnumWindows(EP cb, IntPtr l);
 [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
 [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
 [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
 [DllImport("user32.dll")] public static extern void mouse_event(uint f, uint dx, uint dy, uint d, IntPtr e);
 [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr hdc, uint flags);
 [StructLayout(LayoutKind.Sequential)] public struct RECT {public int Left,Top,Right,Bottom;}
 public static List<IntPtr> For(uint pid){var l=new List<IntPtr>();EnumWindows((h,x)=>{uint p;GetWindowThreadProcessId(h,out p);if(p==pid)l.Add(h);return true;},IntPtr.Zero);return l;}
 public static void Click(int x,int y){SetCursorPos(x,y);mouse_event(0x0002,0,0,0,IntPtr.Zero);mouse_event(0x0004,0,0,0,IntPtr.Zero);}
}
'@
$root='C:\Users\User\Documents\Open Bayanno'
$shots="$root\_runtime"; New-Item -ItemType Directory -Force -Path $shots | Out-Null
function Get-Windows([int]$procId) {
  $list=@()
  foreach($h in [VU]::For([uint32]$procId)) {
    $sb=New-Object Text.StringBuilder 512; [void][VU]::GetWindowText($h,$sb,512)
    $title=$sb.ToString()
    if ([string]::IsNullOrEmpty($title)) { continue }
    $r=New-Object VU+RECT; [void][VU]::GetWindowRect($h,[ref]$r)
    $ae=[System.Windows.Automation.AutomationElement]::FromHandle($h)
    $desc=$ae.FindAll([System.Windows.Automation.TreeScope]::Descendants,[System.Windows.Automation.Condition]::TrueCondition)
    $combo=0;$button=0;$panes=0;$names=@()
    for($i=0;$i -lt $desc.Count;$i++){ $c=$desc.Item($i).Current
      if($c.ControlType -eq [System.Windows.Automation.ControlType]::ComboBox){$combo++}
      if($c.ControlType -eq [System.Windows.Automation.ControlType]::Button){$button++}
      if($c.ControlType -eq [System.Windows.Automation.ControlType]::Pane){$panes++}
      if(-not [string]::IsNullOrEmpty($c.Name)){$names+=$c.Name}
    }
    $list += [pscustomobject]@{H=$h;Title=$title;W=($r.Right-$r.Left);Ht=($r.Bottom-$r.Top);X=$r.Left;Y=$r.Top;Desc=$desc.Count;Combo=$combo;Button=$button;Panes=$panes;Names=($names -join ',')}
  }
  return $list
}
function Shot([IntPtr]$h,[string]$name){
  $r=New-Object VU+RECT; [void][VU]::GetWindowRect($h,[ref]$r)
  $w=$r.Right-$r.Left;$ht=$r.Bottom-$r.Top
  if($w -le 0 -or $ht -le 0){return}
  $bmp=New-Object System.Drawing.Bitmap($w,$ht);$g=[System.Drawing.Graphics]::FromImage($bmp)
  $dc=$g.GetHdc();[void][VU]::PrintWindow($h,$dc,0);$g.ReleaseHdc($dc);$g.Dispose()
  $f="$shots\sidecar-$name.png";$bmp.Save($f,[System.Drawing.Imaging.ImageFormat]::Png);$bmp.Dispose()
  "  screenshot=$f"
}
Get-Process -Name BijoyBayanno -ErrorAction SilentlyContinue | ForEach-Object {$_.Kill();$_.WaitForExit(3000)|Out-Null}
Start-Sleep -Milliseconds 300
$p=Start-Process -FilePath "$root\dist\BijoyBayanno\BijoyBayanno.exe" -WorkingDirectory "$root\dist\BijoyBayanno" -PassThru
Start-Sleep -Seconds 4
$p.Refresh(); "LAUNCH pid=$($p.Id) exited=$($p.HasExited)"
$wins=Get-Windows $p.Id
foreach($w in $wins){ "WIN title='$($w.Title)' size=$($w.W)x$($w.Ht) controls=$($w.Desc) combo=$($w.Combo) button=$($w.Button) panes=$($w.Panes) names='$($w.Names)'" }
$reg=$wins | Where-Object {$_.Title -eq 'Registration Form'} | Select-Object -First 1
$bar=$wins | Where-Object {$_.Title -eq 'Bijoy Bayanno'} | Select-Object -First 1
if($null -eq $reg){"FAIL: activation form missing"}
if($null -eq $bar){"FAIL: main bar missing"} else {
  if($bar.W -ne 258 -or $bar.Ht -ne 26){"FAIL: bar size $($bar.W)x$($bar.Ht) (expected 258x26)"}
  if($bar.Combo -lt 1 -or $bar.Button -lt 1){"FAIL: bar controls combo=$($bar.Combo) button=$($bar.Button)"}
}
if($null -ne $bar){ Shot ([IntPtr]$bar.H) 'bar' }
if($null -ne $reg){ Shot ([IntPtr]$reg.H) 'activation' }

# Gear button (btnSettings) is a 18x18 PictureBox at client (190,3) in the 258x26 bar.
if($null -ne $bar){
  [void][VU]::SetForegroundWindow([IntPtr]$bar.H)
  Start-Sleep -Milliseconds 200
  [VU]::Click($bar.X + 190 + 9, $bar.Y + 3 + 9)
  Start-Sleep -Seconds 2
}
$wins2=Get-Windows $p.Id
$opt=$wins2 | Where-Object {$_.Title -eq 'Options'} | Select-Object -First 1
foreach($w in $wins2 | Where-Object {$_.Title -notin @('Bijoy Bayanno','Registration Form','Splash')}){ "NEW-WIN title='$($w.Title)' size=$($w.W)x$($w.Ht) controls=$($w.Desc) names='$($w.Names)'" }
if($null -eq $opt){"FAIL: Options form did not open"} else { "OPTIONS opened size=$($opt.W)x$($opt.Ht) controls=$($opt.Desc)"; Shot ([IntPtr]$opt.H) 'options' }

Get-Process -Name BijoyBayanno -ErrorAction SilentlyContinue | ForEach-Object {$_.Kill();$_.WaitForExit(3000)|Out-Null}
Start-Sleep -Milliseconds 300
"REMAINING=$((Get-Process -Name BijoyBayanno -ErrorAction SilentlyContinue | Measure-Object).Count)"
