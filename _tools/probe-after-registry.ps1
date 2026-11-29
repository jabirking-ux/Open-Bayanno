$ErrorActionPreference = 'Continue'
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type @"
using System;
using System.Runtime.InteropServices;
public class Vis2 {
  [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll", EntryPoint="GetWindowLongW")] public static extern int GetWindowLong(IntPtr h, int i);
  [DllImport("user32.dll")] public static extern bool GetLayeredWindowAttributes(IntPtr h, out uint crKey, out byte alpha, out uint flags);
}
"@
$reg = 'HKCU:\SOFTWARE\BijoyBayanno\Options'
"before: ApplicationMode=$((Get-ItemProperty $reg).ApplicationMode) TrayMode=$((Get-ItemProperty $reg).TrayMode)"
Set-ItemProperty -Path $reg -Name ApplicationMode -Value 1 -Type DWord
Set-ItemProperty -Path $reg -Name TrayMode -Value 'False' -Type String
"after:  ApplicationMode=$((Get-ItemProperty $reg).ApplicationMode) TrayMode=$((Get-ItemProperty $reg).TrayMode)"

Get-Process -Name BijoyBayanno,OpenBayannoRust -ErrorAction SilentlyContinue | ForEach-Object { $_.Kill(); $_.WaitForExit(3000)|Out-Null }
Start-Sleep -Milliseconds 200
$exe = 'C:\Users\User\Documents\Open Bayanno\dist\BijoyBayanno\BijoyBayanno.exe'
$p = Start-Process -FilePath $exe -WorkingDirectory (Split-Path -Parent $exe) -PassThru
Start-Sleep -Seconds 5
try { $p.Refresh() } catch {}
"PID=$($p.Id) exited=$($p.HasExited) mainHwnd=$($p.MainWindowHandle) title='$($p.MainWindowTitle)'"
$cond = New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ProcessIdProperty, $p.Id)
$wins = [System.Windows.Automation.AutomationElement]::RootElement.FindAll([System.Windows.Automation.TreeScope]::Children, $cond)
foreach ($w in $wins) {
  $c = $w.Current; $h = [IntPtr]$c.NativeWindowHandle
  $ex = [Vis2]::GetWindowLong($h, -20)
  $vis = [Vis2]::IsWindowVisible($h)
  $key=0; $alpha=0; $flags=0
  $lay = [Vis2]::GetLayeredWindowAttributes($h, [ref]$key, [ref]$alpha, [ref]$flags)
  "  name='$($c.Name)' hwnd=$h offscreen=$($c.IsOffscreen) visible=$vis exStyle=0x$('{0:X}' -f $ex) layered=$([bool]($ex -band 0x80000)) getLayered=$lay alpha=$alpha flags=$flags"
}
try { if (-not $p.HasExited) { $p.Kill(); $p.WaitForExit(3000)|Out-Null } } catch {}
