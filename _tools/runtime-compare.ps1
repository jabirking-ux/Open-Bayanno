$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type @'
using System;using System.Runtime.InteropServices;
public class PW {
  [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr hdc, uint flags);
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern IntPtr SendMessage(IntPtr h, uint m, IntPtr w, string s);
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left,Top,Right,Bottom; }
}
'@
$root='C:\Users\User\Documents\Open Bayanno'
$dir="$root\_runtime";New-Item -ItemType Directory -Force -Path $dir | Out-Null
$code=@('MJ52','GT22','R88T','S93F','BB15')
function Shot([IntPtr]$h,[string]$path){
  $r=New-Object PW+RECT;[void][PW]::GetWindowRect($h,[ref]$r)
  $w=$r.Right-$r.Left;$ht=$r.Bottom-$r.Top
  $bmp=New-Object System.Drawing.Bitmap($w,$ht);$g=[System.Drawing.Graphics]::FromImage($bmp)
  $dc=$g.GetHdc();[void][PW]::PrintWindow($h,$dc,2);$g.ReleaseHdc($dc)
  $g.Dispose();$bmp.Save($path,[System.Drawing.Imaging.ImageFormat]::Png);$bmp.Dispose()
  Write-Output ("SHOT " + $path + " " + $w + "x" + $ht)
}
function Find-Win($procId,[string]$name){
  $all=[System.Windows.Automation.AutomationElement]::RootElement.FindAll([System.Windows.Automation.TreeScope]::Children,[System.Windows.Automation.Condition]::TrueCondition)
  for($i=0;$i -lt $all.Count;$i++){$e=$all.Item($i);$c=$e.Current;if($c.ProcessId -eq $procId -and ($name -eq '' -or $c.Name -eq $name)){return $e}}
  return $null
}
function Run-App([string]$exe,[string]$tag){
  Get-Process -Name BijoyBayanno -ErrorAction SilentlyContinue | ForEach-Object {$_.Kill();$_.WaitForExit()}
  Start-Sleep -Milliseconds 300
  $p=Start-Process -FilePath $exe -PassThru;Start-Sleep -Seconds 2;$procId=[uint32]$p.Id
  $reg=Find-Win $procId 'Registration Form'
  if($null -eq $reg){Write-Output 'NO REG WINDOW';$p.Kill();$p.WaitForExit();return}
  $hwnd=[IntPtr]$reg.Current.NativeWindowHandle
  $allReg=$reg.FindAll([System.Windows.Automation.TreeScope]::Descendants,[System.Windows.Automation.Condition]::TrueCondition)
  for($q=0;$q -lt $allReg.Count;$q++){if($allReg.Item($q).Current.Name -eq 'Cancel'){$allReg.Item($q).SetFocus();break}}
  Start-Sleep -Milliseconds 250
  Shot $hwnd "$dir\$tag-registration.png"
  $edits=$reg.FindAll([System.Windows.Automation.TreeScope]::Descendants,[System.Windows.Automation.Condition]::TrueCondition)
  $boxes=@()
  for($i=0;$i -lt $edits.Count;$i++){$e=$edits.Item($i);$c=$e.Current;if($c.ClassName -like '*EDIT*'){$r=$c.BoundingRectangle;if($r.Y -gt 100){$boxes+=[pscustomobject]@{E=$e;X=$r.X;Y=$r.Y}}}}
  $maxY=($boxes | Measure-Object -Property Y -Maximum).Maximum
  $boxes=@($boxes | Where-Object { [Math]::Abs($_.Y - $maxY) -lt 10 })
  $boxes=$boxes | Sort-Object X
  Write-Output ("EDITBOXES=" + $boxes.Count)
  for($i=0;$i -lt [Math]::Min(5,$boxes.Count);$i++){
    $el=$boxes[$i].E;$eh=[IntPtr]$el.Current.NativeWindowHandle
    [void][PW]::SetForegroundWindow($hwnd)
    $ok=[PW]::SendMessage($eh,0x000C,[IntPtr]::Zero,$code[$i])
    Write-Output ("SET " + $i + " => " + $code[$i])
  }
  $btns=$reg.FindAll([System.Windows.Automation.TreeScope]::Descendants,[System.Windows.Automation.Condition]::TrueCondition)
  for($i=0;$i -lt $btns.Count;$i++){$e=$btns.Item($i);if($e.Current.Name -eq 'Activate'){$ip=$e.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern);$ip.Invoke();Write-Output 'ACTIVATED';break}}
  Start-Sleep -Seconds 3
  $w=Find-Win $procId ''
  if($null -ne $w){$h2=[IntPtr]$w.Current.NativeWindowHandle;Shot $h2 "$dir\$tag-after.png"}else{Write-Output 'NO WINDOW AFTER'}
  $p.Kill();$p.WaitForExit()
}
Run-App 'C:\Program Files (x86)\Ananda Computers\Bijoy_Bayanno\BijoyBayanno.exe' 'original'
Run-App 'C:\Users\User\Documents\Open Bayanno\dist\BijoyBayanno\BijoyBayanno.exe' 'clone'
Write-Output 'DONE'