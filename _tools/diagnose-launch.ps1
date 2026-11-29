$ErrorActionPreference = 'Continue'
$root = 'C:\Users\User\Documents\Open Bayanno'
$runtime = "$root\_runtime"
New-Item -ItemType Directory -Force -Path $runtime | Out-Null

Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type -AssemblyName System.Drawing
Add-Type @"
using System;
using System.Runtime.InteropServices;
public class WinCap {
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left, Top, Right, Bottom; }
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
  [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr hWnd, IntPtr hdcBlt, uint nFlags);
}
"@

function Snapshot($p, $label) {
  $alive = $false; $exited = $null; $code = $null; $mh = 0; $mt = ''
  try { $p.Refresh(); $alive = -not $p.HasExited; $exited = $p.HasExited } catch {}
  if ($exited) { try { $code = $p.ExitCode } catch {} }
  try { $mh = $p.MainWindowHandle; $mt = $p.MainWindowTitle } catch {}
  "[$label] alive=$alive hasExited=$exited exitCode=$code mainHwnd=$mh mainTitle='$mt'"
  $cond = New-Object System.Windows.Automation.PropertyCondition(
    [System.Windows.Automation.AutomationElement]::ProcessIdProperty, $p.Id)
  $wins = [System.Windows.Automation.AutomationElement]::RootElement.FindAll(
    [System.Windows.Automation.TreeScope]::Children, $cond)
  "  UIA top-level windows: $($wins.Count)"
  foreach ($w in $wins) {
    $c = $w.Current
    $hwnd = $c.NativeWindowHandle
    $r = New-Object WinCap+RECT
    $ok = $false
    if ($hwnd -ne 0) { $ok = [WinCap]::GetWindowRect([IntPtr]$hwnd, [ref]$r) }
    $sz = if ($ok) { "$($r.Right - $r.Left)x$($r.Bottom - $r.Top)" } else { '?' }
    "    name='$($c.Name)' class='$($c.ClassName)' hwnd=$hwnd size=$sz rect=($($r.Left),$($r.Top))"
    if ($ok -and $sz -ne '0x0') {
      try {
        $bmp = New-Object System.Drawing.Bitmap(($r.Right - $r.Left), ($r.Bottom - $r.Top))
        $g = [System.Drawing.Graphics]::FromImage($bmp)
        $hdc = $g.GetHdc()
        $pw = [WinCap]::PrintWindow([IntPtr]$hwnd, $hdc, 0)
        $g.ReleaseHdc($hdc); $g.Dispose()
        $safe = ($c.Name -replace '[^\w\-]', '_')
        if ($safe.Length -gt 40) { $safe = $safe.Substring(0,40) }
        $file = "$runtime\${label}_pid$($p.Id)_$hwnd`_$safe.png"
        if ($pw) { $bmp.Save($file, [System.Drawing.Imaging.ImageFormat]::Png); "      screenshot: $file ($($bmp.Width)x$($bmp.Height))" }
        else { "      PrintWindow failed for $hwnd" }
        $bmp.Dispose()
      } catch { "      screenshot error: $_" }
    }
  }
}

function TestExe($exe, $tag) {
  "===== $tag : $exe ====="
  Get-Process -Name BijoyBayanno,OpenBayannoRust -ErrorAction SilentlyContinue | ForEach-Object {
    "killing stale PID $($_.Id) $($_.ProcessName)"; $_.Kill(); $_.WaitForExit(3000) | Out-Null
  }
  Start-Sleep -Milliseconds 300
  $env:DOTNET_ROLL_FORWARD = 'Major'
  $p = Start-Process -FilePath $exe -WorkingDirectory (Split-Path -Parent $exe) -PassThru
  "launched PID=$($p.Id)"
  foreach ($step in @(@(300,'0.3s'), @(700,'1s'), @(1000,'2s'), @(2000,'4s'))) {
    Start-Sleep -Milliseconds $step[0]
    Snapshot $p "$tag-$($step[1])"
  }
  try { if (-not $p.HasExited) { "final: killing PID $($p.Id)"; $p.Kill(); $p.WaitForExit(3000) | Out-Null } } catch {}
  ""
}

TestExe "$root\dist\BijoyBayanno\BijoyBayanno.exe" 'clone'
TestExe "$root\dist\OpenBayannoRust\OpenBayannoRust.exe" 'rust'
"done"
