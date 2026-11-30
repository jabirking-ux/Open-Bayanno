$ErrorActionPreference='Stop'
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type @'
using System;using System.Runtime.InteropServices;
public class SM { [DllImport("user32.dll",CharSet=CharSet.Unicode)] public static extern IntPtr SendMessage(IntPtr h, uint m, IntPtr w, string s); }
'@
function Find-Win($procId,[string]$name){
  $all=[System.Windows.Automation.AutomationElement]::RootElement.FindAll([System.Windows.Automation.TreeScope]::Children,[System.Windows.Automation.Condition]::TrueCondition)
  for($i=0;$i -lt $all.Count;$i++){$e=$all.Item($i);$c=$e.Current;if($c.ProcessId -eq $procId -and ($name -eq '' -or $c.Name -eq $name)){return $e}}
  return $null
}
Get-Process -Name BijoyBayanno -ErrorAction SilentlyContinue | ForEach-Object {$_.Kill();$_.WaitForExit()}
Start-Sleep -Milliseconds 300
$p=Start-Process -FilePath 'C:\Users\User\Documents\Open Bayanno\dist\BijoyBayanno\BijoyBayanno.exe' -PassThru
Start-Sleep -Seconds 2;$procId=[uint32]$p.Id
$reg=$null
for($try=0;$try -lt 8;$try++){$reg=Find-Win $procId 'Registration Form';if($null -ne $reg){break};Start-Sleep -Milliseconds 500}
if($null -eq $reg){"NO_REG";$aw=[System.Windows.Automation.AutomationElement]::RootElement.FindAll([System.Windows.Automation.TreeScope]::Children,[System.Windows.Automation.Condition]::TrueCondition);for($q=0;$q -lt $aw.Count;$q++){if($aw.Item($q).Current.ProcessId -eq $procId){"  DIAG=[$($aw.Item($q).Current.Name)]"}};exit 2}
$all=$reg.FindAll([System.Windows.Automation.TreeScope]::Descendants,[System.Windows.Automation.Condition]::TrueCondition)
$edits=@()
for($i=0;$i -lt $all.Count;$i++){$e=$all.Item($i);$c=$e.Current;if($c.ClassName -like '*EDIT*'){$r=$c.BoundingRectangle;$edits+=[pscustomobject]@{E=$e;X=$r.X;Y=$r.Y}}}
"EDITS=$($edits.Count)"
$sorted=$edits | Sort-Object Y,X
$nameEl=$sorted[0].E
[void][SM]::SendMessage([IntPtr]$nameEl.Current.NativeWindowHandle,0x000C,[IntPtr]::Zero,'AnyName')
"NAME_SET=AnyName"
$codes=@('1A2B','3C4D','5E6F','7G8H','9I0J')
$pw=$edits | Where-Object {$_.Y -gt ($nameEl.Current.BoundingRectangle.Y + 10)} | Sort-Object X
"PW_BOXES=$($pw.Count)"
for($i=0;$i -lt [Math]::Min(5,$pw.Count);$i++){[void][SM]::SendMessage([IntPtr]$pw[$i].E.Current.NativeWindowHandle,0x000C,[IntPtr]::Zero,$codes[$i]);"CODE_$i=$($codes[$i])"}
for($i=0;$i -lt $all.Count;$i++){if($all.Item($i).Current.Name -eq 'Activate'){$all.Item($i).GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke();"ACTIVATED";break}}
Start-Sleep -Seconds 6
$msg=Find-Win $procId ''
if($null -ne $msg){"WINDOW=[$($msg.Current.Name)] size=$($msg.Current.BoundingRectangle.Width)x$($msg.Current.BoundingRectangle.Height)"}else{"NO_WINDOW"}
$err=$all | Where-Object {$_.Current.Name -match 'Wrong|Error'}
"ERROR_DIALOGS=$($err.Count)"
$p.Refresh();[void]$p.CloseMainWindow();if(-not $p.WaitForExit(6000)){$p.Kill();$p.WaitForExit();'FORCED'}else{'GRACEFUL_EXIT'}