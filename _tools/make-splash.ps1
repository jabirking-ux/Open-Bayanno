$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$src='C:\Users\User\Documents\Open Bayanno\_assets\raw\decoded\BijoyBayanno.frmSplash.resources__this.BackgroundImage.jpg'
$dst='C:\Users\User\Documents\Open Bayanno\dist\BijoyBayanno\OpenBayanno-splash.png'
$img=[System.Drawing.Bitmap]::FromFile($src)
$g=[System.Drawing.Graphics]::FromImage($img)
$g.SmoothingMode=[System.Drawing.Drawing2D.SmoothingMode]::HighQuality
$g.TextRenderingHint=[System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
# repaint ONLY the red half; black Bengali Bayanno stays pixel-for-pixel
$strip=$img.Clone((New-Object System.Drawing.Rectangle(0,0,240,5)),$img.PixelFormat)
$g.DrawImage($strip,(New-Object System.Drawing.Rectangle(31,3,86,56)),(New-Object System.Drawing.Rectangle(0,0,240,5)),[System.Drawing.GraphicsUnit]::Pixel)
$strip.Dispose()
$red=[System.Drawing.Color]::FromArgb(255,190,25,25)
$f1=New-Object System.Drawing.Font('SutonnyMJ',27,[System.Drawing.FontStyle]::Bold,[System.Drawing.GraphicsUnit]::Pixel)
$g.DrawString('ওপেন',$f1,(New-Object System.Drawing.SolidBrush($red)),33,9)
$fReg=New-Object System.Drawing.Font('Arial',5,[System.Drawing.FontStyle]::Bold,[System.Drawing.GraphicsUnit]::Pixel)
$g.DrawEllipse((New-Object System.Drawing.Pen($red)),86,5,7,7)
$g.DrawString('R',$fReg,(New-Object System.Drawing.SolidBrush($red)),87,5)
# modernize lower button and footer, keeping original visual language
$blue=[System.Drawing.Color]::FromArgb(255,53,168,223)
$g.FillRectangle((New-Object System.Drawing.SolidBrush($blue)),180,135,40,10)
$f3=New-Object System.Drawing.Font('Arial',8,[System.Drawing.FontStyle]::Bold,[System.Drawing.GraphicsUnit]::Pixel)
$g.DrawString('Windows 11',$f3,[System.Drawing.Brushes]::White,180,135)
$g.FillRectangle((New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255,228,212,179))),128,238,100,12)
$f4=New-Object System.Drawing.Font('SutonnyMJ',8,[System.Drawing.FontStyle]::Regular,[System.Drawing.GraphicsUnit]::Pixel)
$g.DrawString('ওপেন বায়ান্নো',$f4,[System.Drawing.Brushes]::Black,130,239)
$g.Dispose();$f1.Dispose();$fReg.Dispose();$f3.Dispose();$f4.Dispose()
$img.Save($dst,[System.Drawing.Imaging.ImageFormat]::Png);$img.Dispose()
"SPLASH=$dst"