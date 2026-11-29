$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$src='C:\Users\User\Documents\Open Bayanno\_assets\raw\decoded\BijoyBayanno.frmMain.resources_btnDrag.Image.png'
$dst='C:\Users\User\Documents\Open Bayanno\dist\BijoyBayanno\OpenBayanno-logo.png'
$orig=[System.Drawing.Bitmap]::FromFile($src)
$bmp=New-Object System.Drawing.Bitmap(77,21)
$g=[System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::Transparent)
$g.DrawImage($orig,(New-Object System.Drawing.Rectangle(36,0,41,21)),(New-Object System.Drawing.Rectangle(36,0,41,21)),[System.Drawing.GraphicsUnit]::Pixel)
$g.TextRenderingHint=[System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
$font=New-Object System.Drawing.Font('SutonnyMJ',12,[System.Drawing.FontStyle]::Bold,[System.Drawing.GraphicsUnit]::Pixel)
$g.DrawString('ওপেন',$font,(New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255,190,25,25))),-1,1)
$g.Dispose();$font.Dispose();$orig.Dispose()
$bmp.Save($dst,[System.Drawing.Imaging.ImageFormat]::Png);$bmp.Dispose()
"LOGO=$dst"