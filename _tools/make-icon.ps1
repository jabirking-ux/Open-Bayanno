$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$path='C:\Users\User\Documents\Open Bayanno\dist\BijoyBayanno\OpenBayanno.ico'
$bmp=New-Object System.Drawing.Bitmap 64,64
$g=[System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::Transparent)
$g.SmoothingMode=[System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.FillEllipse([System.Drawing.Brushes]::SteelBlue,4,4,56,56)
$g.DrawEllipse([System.Drawing.Pens]::White,4,4,56,56)
$font=New-Object System.Drawing.Font('Segoe UI',26,[System.Drawing.FontStyle]::Bold,[System.Drawing.GraphicsUnit]::Pixel)
$sf=New-Object System.Drawing.StringFormat
$sf.Alignment=[System.Drawing.StringAlignment]::Center
$sf.LineAlignment=[System.Drawing.StringAlignment]::Center
$g.DrawString('OB',$font,[System.Drawing.Brushes]::White,(New-Object System.Drawing.RectangleF(4,4,56,56)),$sf)
$g.Dispose();$font.Dispose()
$icon=[System.Drawing.Icon]::FromHandle($bmp.GetHicon())
$fs=[System.IO.File]::Open($path,[System.IO.FileMode]::Create)
$icon.Save($fs);$fs.Dispose();$icon.Dispose();$bmp.Dispose()
"ICON=$path"
