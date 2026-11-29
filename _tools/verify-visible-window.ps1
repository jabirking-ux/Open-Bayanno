$ErrorActionPreference = 'Continue'
$root = 'C:\Users\User\Documents\Open Bayanno'
$runtime = "$root\_runtime"
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type -AssemblyName System.Drawing
Add-Type @"
using System;
using System.Runtime.InteropServices;
public class FinalVis {
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left, Top, Right, Bottom; }
  [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll", EntryPoint="GetWindowLongW")] public static extern int GetWindowLong(IntPtr h, int i);
  [DllImport("user32.dll")] public static extern bool GetLayeredWindowAttributes(IntPtr h, out uint key, out byte alpha, out uint flags);
  [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr hdc, uint flags);
}
"@
function KillAll {
  Get-Process -Name BijoyBayanno -ErrorAction SilentlyContinue | ForEach-Object {
    "  killing stale PID $($_.Id) $($_.ProcessName)"; $_.Kill(); $_.WaitForExit(3000)|Out-Null
  }
}
function Test($exe, $tag) {
  "===== $tag ====="
  KillAll
  Start-Sleep -Milliseconds 200
  $p = Start-Process -FilePath $exe -WorkingDirectory (Split-Path -Parent $exe) -PassThru
  "  launched PID=$(([int]$p.Id))"
  Start-Sleep -Seconds 5
  try { $p.Refresh() } catch {}
  $cond = New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ProcessIdProperty, $p.Id)
  $wins = [System.Windows.Automation.AutomationElement]::RootElement.FindAll([System.Windows.Automation.TreeScope]::Children, $cond)
  "  alive=$(-not $p.HasExited) hasExited=$($p.HasExited) windows=$($wins.Count) mainHwnd=$($p.MainWindowHandle) mainTitle='$($p.MainWindowTitle)'"
  foreach ($w in $wins) {
    $c = $w.Current; $h = [IntPtr]$c.NativeWindowHandle
    $r = New-Object FinalVis+RECT; $ok = [FinalVis]::GetWindowRect($h, [ref]$r)
    $ex = [FinalVis]::GetWindowLong($h, -20)
    $key=0; $alpha=0; $flags=0
    $lay = [FinalVis]::GetLayeredWindowAttributes($h, [ref]$key, [ref]$alpha, [ref]$flags)
    $layered = [bool]($ex -band 0x80000)
    $visibleToUser = ([FinalVis]::IsWindowVisible($h)) -and (-not $layered -or $alpha -gt 0)
    "  name='$($c.Name)' class='$($c.ClassName)' hwnd=$h size=$(($r.Right-$r.Left))x$(($r.Bottom-$r.Top)) offscreen=$($c.IsOffscreen) layered=$layered alpha=$alpha visibleToUser=$visibleToUser"
    if ($ok) {
      $bmp = New-Object System.Drawing.Bitmap(($r.Right-$r.Left),($r.Bottom-$r.Top))
      $g = [System.Drawing.Graphics]::FromImage($bmp); $hdc=$g.GetHdc()
      $pw = [FinalVis]::PrintWindow($h,$hdc,0); $g.ReleaseHdc($hdc); $g.Dispose()
      if ($pw) { $f="$runtime\verify-$tag-$($c.Name -replace '[^\w\-]','_').png"; $bmp.Save($f,[System.Drawing.Imaging.ImageFormat]::Png); "    screenshot: $f" }
      $bmp.Dispose()
    }
  }
  try { if (-not $p.HasExited) { $p.Kill(); $p.WaitForExit(3000)|Out-Null } } catch {}
}

$reg = 'HKCU:\SOFTWARE\BijoyBayanno\Options'
"--- Step 1: worst-case registry (ApplicationMode=3, TrayMode=True) ---"
Set-ItemProperty -Path $reg -Name ApplicationMode -Value 3 -Type DWord
Set-ItemProperty -Path $reg -Name TrayMode -Value 'True' -Type String
Test "$root\dist\BijoyBayanno\BijoyBayanno.exe" 'clone-worstcase'

"--- Step 2: final sane registry (ApplicationMode=1, TrayMode=False) ---"
Set-ItemProperty -Path $reg -Name ApplicationMode -Value 1 -Type DWord
Set-ItemProperty -Path $reg -Name TrayMode -Value 'False' -Type String
"  registry now: ApplicationMode=$((Get-ItemProperty $reg).ApplicationMode) TrayMode=$((Get-ItemProperty $reg).TrayMode)"
Test "$root\dist\BijoyBayanno\BijoyBayanno.exe" 'clone-final'

"--- Step 3: ensure no test processes remain ---"
KillAll
"remaining: $((Get-Process -Name BijoyBayanno,OpenBayannoRust -ErrorAction SilentlyContinue | Measure-Object).Count)"
