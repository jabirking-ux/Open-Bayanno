# UI forensic specification - BijoyBayanno.exe

## 0. Scope, provenance and limits

- Target: C:\Program Files (x86)\Ananda Computers\Bijoy_Bayanno\BijoyBayanno.exe, SHA-256 30fa4653077c24537ba499bd8cdbce07a6482d4441f1b74af54186bd26f58060 (PE32 x86, .NET Framework 4.5, IL-only). The executable was NOT launched.
- Evidence bundles: managed artifact ev_2f1f298861f6e3538a0d428f9354be682a5c24fd76bf7a49cba5ea4288b128ed; managed members ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4; PE resources ev_ca7315c7d9782b37afa271d9b78b8499e9e65e5d28100bac7cc403bb70dcd616.
- Method bodies were decoded statically from raw IL bytes using REA body offsets/sizes and token/string maps; see _tools/il-disasm.js and _assets/raw/il/*.il.txt. Every property assignment is backed by an IL offset (IL@nnn) relative to that method body.
- .resources blobs were extracted at CLR resource RVA 0x2050 (file offset 1104) and decoded with System.Resources.ResourceReader; see _tools/dump-dotnet-resources.js, _tools/ResDump.cs, _assets/raw/managed-resources/, _assets/raw/decoded/.

> LIMIT - observed != rendered. All values below are static observations of designer/initializer code and resource blobs. They do NOT prove runtime appearance: DPI scaling (AutoScaleMode=Font), Windows theme/visual styles, font substitution, GDI+ decoding, user registry state (HKCU\SOFTWARE\BijoyBayanno\Options), window movement by drag handlers, or code executed in Load/Tick handlers can change what is actually painted. Values labelled INFERRED are symbolic interpretations of numeric enum constants (e.g. Dock=5 -> Fill), not separately observed text.

## 1. Resource inventory (observed)

| embedded resource | bytes | SHA-256 of blob | file offset (length prefix / data) |
| --- | --- | --- | --- |
| BijoyBayanno.frmOptions.resources | 3116 | 8266bc266b4d9087e321a159ea4ac34ea4c92476191c4a6bdddf086d20c31191 | 1104 / 1108 |
| BijoyBayanno.Resources.resources | 320549 | 1c7b3a0fc7ef61011f34d03dcd1d69f6c654d2e33c5c9526461dfcb72c22a3a3 | 4224 / 4228 |
| BijoyBayanno.frmLayoutCreator.resources | 18508 | ded02d32b02863b9ead15c43e026772927f047ada42a37c9546f4b4b754dbe93 | 324777 / 324781 |
| BijoyBayanno.myButton.resources | 180 | e13ed2c59366d0eea74863fd71a81f0cb977cce1edfde304fc538690a4f6ac89 | 343289 / 343293 |
| BijoyBayanno.frmRegistration.resources | 130664 | c089d200ba40bb1a4323a415e6b609f280c034aada22757f6cb20f0182c8bac4 | 343473 / 343477 |
| BijoyBayanno.frmDlg.resources | 180 | e13ed2c59366d0eea74863fd71a81f0cb977cce1edfde304fc538690a4f6ac89 | 474141 / 474145 |
| BijoyBayanno.frmDictionary.resources | 180 | e13ed2c59366d0eea74863fd71a81f0cb977cce1edfde304fc538690a4f6ac89 | 474325 / 474329 |
| BijoyBayanno.frmMain.resources | 300431 | 4fdd2c517a613d45487ffa6acb6869986115d240964362c73ca36247b839f330 | 474509 / 474513 |
| BijoyBayanno.frmSplash.resources | 64127 | 08b90a2486df2943894961bf097da5582ae5e1d9a3929b37dc38edf9d56e1d15 | 774944 / 774948 |

Empty designer resources (myButton, frmDlg, frmDictionary) contain only an empty ResourceReader header: no designer-set images. Form icons/images are in the per-form blobs; reusable bitmaps/icons are in BijoyBayanno.Resources.resources.

### 1.1 Decoded images and icons

| resource | entry key | runtime type | observed size | decoded file | bytes | SHA-256 of decoded bytes |
| --- | --- | --- | --- | --- | --- | --- |
| BijoyBayanno.frmLayoutCreator.resources.resources | $this.Icon | System.Drawing.Icon | 48x48 | BijoyBayanno.frmLayoutCreator.resources__this.Icon.ico | 17942 | e63782aa854b53f104e77806ad280107025a274a0327f9cc9781c8dcb5968e81 |
| BijoyBayanno.frmMain.resources.resources | btnMinimize.Image | System.Drawing.Bitmap | 20x20 | BijoyBayanno.frmMain.resources_btnMinimize.Image.png | 1340 | 42d58496fa710aef54e3c74a9f91e3dd349b30b8b1378c1062014bddaf52729a |
| BijoyBayanno.frmMain.resources.resources | $this.Icon | System.Drawing.Icon | 32x32 | BijoyBayanno.frmMain.resources__this.Icon.ico | 297086 | 9b14cc4a455d2b3521d8037f3d8d1dfb46fa7e07e0f95e3bfe4d368b084e3471 |
| BijoyBayanno.frmMain.resources.resources | btnDrag.Image | System.Drawing.Bitmap | 77x21 | BijoyBayanno.frmMain.resources_btnDrag.Image.png | 870 | 61b00cc0ea8ea88e64228cdb09a4d7b1d62b0c36805d99a1e093453d720bc041 |
| BijoyBayanno.frmOptions.resources.resources | $this.Icon | System.Drawing.Icon | 16x16 | BijoyBayanno.frmOptions.resources__this.Icon.ico | 2550 | 4577bedfa435704bb537dfc70bb5afbe8658dca04aa02026fd4a2aa8d868c1bf |
| BijoyBayanno.frmRegistration.resources.resources | LogoPictureBox.Image | System.Drawing.Bitmap | 286x72 | BijoyBayanno.frmRegistration.resources_LogoPictureBox.Image.bmp | 61974 | 6d2f6c07aeccad0b332744248626e010aeb37204f0154653c3702b881534253f |
| BijoyBayanno.frmRegistration.resources.resources | PictureBox1.Image | System.Drawing.Bitmap | 396x87 | BijoyBayanno.frmRegistration.resources_PictureBox1.Image.png | 5767 | b313e9f7bee8d4f86ca87a85454e08f9c4171cfb77f3ac164a2a8d8f27e0fffd |
| BijoyBayanno.frmRegistration.resources.resources | PictureBox1.InitialImage | System.Drawing.Bitmap | 285x72 | BijoyBayanno.frmRegistration.resources_PictureBox1.InitialImage.bmp | 61686 | ffc796e9e0671bad3839fbec417668c91ffd7e2c9edb9fd4ce54aa08ababf6e7 |
| BijoyBayanno.frmSplash.resources.resources | $this.BackgroundImage | System.Drawing.Bitmap | 240x277 | BijoyBayanno.frmSplash.resources__this.BackgroundImage.jpg | 63609 | 26999d6b0017c0a1cb80bb28544c91be9db739c46606d9fd0291bca0f948a474 |
| BijoyBayanno.Resources.resources.resources | SysTray | System.Drawing.Bitmap | 168x31 | BijoyBayanno.Resources.resources_SysTray.png | 5499 | 50a367286f3acaad56e565a3251be6eea8205a5f3dcbb303669d8794978006f3 |
| BijoyBayanno.Resources.resources.resources | Main16 | System.Drawing.Bitmap | 16x16 | BijoyBayanno.Resources.resources_Main16.png | 808 | fd2a0354b835c92b8824c086c4989cdee2de72193b4af2da2aaf037fd0ed995c |
| BijoyBayanno.Resources.resources.resources | Close3 | System.Drawing.Bitmap | 16x16 | BijoyBayanno.Resources.resources_Close3.png | 959 | a20b1d1aa387d03983f1c175fe2747214ea6427f97d6123be500f6ad19f03087 |
| BijoyBayanno.Resources.resources.resources | Close2 | System.Drawing.Bitmap | 16x16 | BijoyBayanno.Resources.resources_Close2.png | 644 | 7e6c537e534e7c0117752ecd0d9f9db216d0e1e78cdf8b6691401cc0f8e0c8c8 |
| BijoyBayanno.Resources.resources.resources | TopBar | System.Drawing.Bitmap | 254x28 | BijoyBayanno.Resources.resources_TopBar.png | 8057 | 9579489851b281524fdf3860a24eedd6012d4b1fd93864ba25b349a4c268a806 |
| BijoyBayanno.Resources.resources.resources | Minimize | System.Drawing.Bitmap | 20x20 | BijoyBayanno.Resources.resources_Minimize.png | 1435 | 9678ca402c01be92672ef836fd6fdb5f0549115e027e6a07ed26ea3bb1576cd4 |
| BijoyBayanno.Resources.resources.resources | Capture | System.Drawing.Bitmap | 1x30 | BijoyBayanno.Resources.resources_Capture.jpg | 664 | f362e26b11c8bd5aff1c8f64edcd7bfee99d89ed8ba6bcef1da5339c3678cb88 |
| BijoyBayanno.Resources.resources.resources | kb | System.Drawing.Bitmap | 16x16 | BijoyBayanno.Resources.resources_kb.png | 325 | 348495b345a6b84c2522080a93a7c0468ec07e88518495c8bc15efd3ea85e116 |
| BijoyBayanno.Resources.resources.resources | tools | System.Drawing.Bitmap | 16x16 | BijoyBayanno.Resources.resources_tools.png | 3550 | c245417b639dfd2d7b88d0f8541595a1eded4b7119805a8edfad51107adb1091 |
| BijoyBayanno.Resources.resources.resources | Bar | System.Drawing.Bitmap | 1x64 | BijoyBayanno.Resources.resources_Bar.bmp | 310 | d3cf460ee53fc18e24b21081ac62bdcef63f84b53785f97d81371303cd60c7a2 |
| BijoyBayanno.Resources.resources.resources | Win | System.Drawing.Bitmap | 16x16 | BijoyBayanno.Resources.resources_Win.png | 848 | a22c4e9949cd93dde4126f298bd1df187aedfb1b99c04f6343a0736fd81d5ef5 |
| BijoyBayanno.Resources.resources.resources | Close | System.Drawing.Bitmap | 16x16 | BijoyBayanno.Resources.resources_Close.png | 724 | eb262c7f6a44d8586489fdf4c79f8857cbdcd95cf4a560ebe79c74841966bcb8 |
| BijoyBayanno.Resources.resources.resources | DragBar | System.Drawing.Bitmap | 10x26 | BijoyBayanno.Resources.resources_DragBar.png | 2873 | b462213608a96d7ead00466d7a5f1d2cdc7179d7c194e8b3420cd91723e63acd |
| BijoyBayanno.Resources.resources.resources | show | System.Drawing.Bitmap | 16x16 | BijoyBayanno.Resources.resources_show.png | 629 | 35313a07fc3ad117427c6d67a9b56e32e5738aab8836341f8769f4f19e4c1aba |
| BijoyBayanno.Resources.resources.resources | Main | System.Drawing.Bitmap | 24x24 | BijoyBayanno.Resources.resources_Main.png | 1301 | 35a08f40abf568b0f3219098ef19222a133f61a2041807632fbdac2e545173ef |
| BijoyBayanno.Resources.resources.resources | BanN | System.Drawing.Icon | 32x32 | BijoyBayanno.Resources.resources_BanN.ico | 287934 | 320d0f4dac55a388e64055370d1bec10b0783f69e5eca36b0c5694a655682f4b |
| BijoyBayanno.Resources.resources.resources | XKey | System.Drawing.Bitmap | 16x16 | BijoyBayanno.Resources.resources_XKey.png | 272 | 3c9e92ddd5758f06fe7c0500dc80ed822f15b97587316960cc113ae9fd125328 |

Sizes above are Image.Size/Icon.Size reported by GDI+ during read-only decoding, not on-screen control sizes.

### 1.2 PE icon resources (observed, ev_ca7315c7d9782b37afa271d9b78b8499e9e65e5d28100bac7cc403bb70dcd616)

| type/name/id | payload file offset | bytes | SHA-256 |
| --- | --- | --- | --- |
| type=3 name=2 lang=0 | 997168 | 67624 | 1861829bc407733bbc48c13a220cb26beaebf18320bc998af267c6fd9be34c2f |
| type=3 name=3 lang=0 | 1064792 | 38056 | 51ceb05cf153c9b30ac297274e86ab536fdc05c3af7ad0552358d2dbcefbf98a |
| type=3 name=4 lang=0 | 1102848 | 16936 | 627f9ea877615497598b51c258c809c45e0388ee6135e2d719114f45ddc7fad1 |
| type=3 name=5 lang=0 | 1119784 | 9640 | 7286e24d9fc3520eb6e68c415116f3732f409e5b55973a72d59b300f53e7a0a5 |
| type=3 name=6 lang=0 | 1129424 | 4264 | 8ac9cce85fec116a23d0e2ee0a1a20f5c9bd83c87809e0fa157aae90c92964af |
| type=14 name=32512 lang=0 | 1133688 | 76 | 3a77c574ab004ba3f6403000af7e672bdd4ff5ab71ce9a477a1adc2fe339a02c |
| type=16 name=1 lang=0 | 996264 | 900 | 33d59a9ac5046c8cf4ae4229590ee3e140f2f74ff8761c48a6d0560c343917d4 |

Icon group (RT_GROUP_ICON id 32512) entries: 128x128/32bpp (id 2, 67624 B), 96x96/32bpp (id 3, 38056 B), 64x64/32bpp (id 4, 16936 B), 48x48/32bpp (id 5, 9640 B), 32x32/32bpp (id 6, 4264 B).

### 1.3 Installed sibling assets (hashes computed read-only)

| file | bytes | SHA-256 |
| --- | --- | --- |
| Bijoy(Bayanno).bmp | 101240 | ae3815ce9d8a73fa14b976cb9fc3e53af1b6a4b4ca272c95548a62fa569ad2b8 |
| Bijoy52.ico | 136606 | e8a732f8533f0ff936b692e34caa452db4388739a74974b295bdea9969ca24e5 |
| BijoyBayanno.exe | 1134592 | 30fa4653077c24537ba499bd8cdbce07a6482d4441f1b74af54186bd26f58060 |
| BijoyBayanno.exe.config | 1363 | dd950f93cf174842de218afca10b84cfa18f1ab5c6597a758284021aa661dd97 |
| Ekushe.bmp | 101240 | 4d4c990549a49e1d30b2f7b149f72b5678d008d8338854f315a9f33d0e5879e4 |
| Icons\Classic.ico | 3606 | c5a230a47c536fed4546ed2e528cdf4eb0a08381830bfa1719ddefd8f6593aa8 |
| Icons\Unicode.ico | 3606 | 7e3b1f7c48633ec7bcbf79d110564688cfdd3cbfb4f7f7812381deb0c8107658 |

Layouts\*.xml are runtime data (layout definitions), not compiled UI; not decoded here.

## 2. Numeric enum legend (INFERRED from standard WinForms values)

| property | value | meaning |
| --- | --- | --- |
| FormBorderStyle | 0 | None |
| FormBorderStyle | 1 | FixedSingle |
| FormBorderStyle | 3 | FixedDialog |
| FormBorderStyle | 5 | SizableToolWindow |
| StartPosition | 1 | CenterScreen |
| StartPosition | 4 | WindowsDefaultLocation |
| DockStyle | 0 | None |
| DockStyle | 5 | Fill |
| AnchorStyles | 0 | None |
| AnchorStyles | 10 | Top \| Bottom |
| DialogResult | 2 | Cancel |
| PictureBoxSizeMode | 4 | Zoom |
| AutoScaleMode | 1 | Font |
| BackgroundImageLayout | 0 | Tile |
| BackgroundImageLayout | 3 | Stretch |
| TextAlign / ImageAlign | 2 | Center |
| TextAlign / ImageAlign | 16 | MiddleLeft |
| TextImageRelation | 4 | ImageBeforeText |
| ToolTipIcon / BalloonTipIcon | 1 | Info |
| FlatStyle | 0 | Flat |
| ImeMode | 0 | NoControl |
| CharacterCasing | 1 | Upper |
| SizeGripStyle | 2 | Hide |
| Font ctor args | name, size, style(0=Regular), unit(3=Point), charset(0) | VB designer Font constructor |

Font shorthand: Font(X, n, 0, 3, 0) = family X, size n pt, style Regular, GraphicsUnit.Point(3), GdiCharSet 0. OBSERVED numbers; style/unit names INFERRED.

## Form/type: BijoyBayanno.frmMain

- Initializer method: 0x06000199 (InitializeComponent), RVA 0xdd550, IL bytes 2284, IL SHA-256 d51dc7ce761a65f6c40ac1e690af79ad3ecf1a3ca844c9469ef376f0d7fdad21 (ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4).
- Designer resources: BijoyBayanno.frmMain.resources, 300431 B, SHA-256 4fdd2c517a613d45487ffa6acb6869986115d240964362c73ca36247b839f330.
- Backing fields (observed in metadata ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4): _NotifyIcon [class:125], _NotifyMenu [class:129], _ExitToolStripMenuItem [class:133], _ToolStripSeparator1 [class:137], _ShowToolStripMenuItem [class:133], _FadeTimer [class:141], _btnClose [class:109], _btnMinimize [class:109], _picIco [class:109], _comLayouts [class:85], _btnOptions [class:109], _btnLEditor [class:109], _ToolTip [class:73], _btnDrag [class:109], _CheckHandle [class:141], FadeStatus [bool], lastHandle [i4].

### frmMain - form-level properties

| property | value | evidence |
| --- | --- | --- |
| AutoScaleDimensions | SizeF(6, 13) | IL@1927 |
| AutoScaleMode | 1 | IL@1935 |
| BackColor | DarkSlateGray | IL@1947 |
| BackgroundImageLayout | 3 | IL@1955 |
| ClientSize | Size(258, 25) | IL@1978 |
| ControlBox | 0 | IL@1986 |
| FormBorderStyle | 0 | IL@2120 |
| Icon | GetObject("$this.Icon") | IL@2143 |
| Name | "frmMain" | IL@2155 |
| ShowInTaskbar | 0 | IL@2163 |
| Text | "Bijoy Bayanno" | IL@2175 |
| TopMost | 1 | IL@2183 |

### frmMain - child controls

| observed/inferred type | control (setter target) | properties (value@IL offset) |
| --- | --- | --- |
| System.Windows.Forms.ToolStripMenuItem | ExitToolStripMenuItem | Name="ExitToolStripMenuItem"@675; Text="Close"@720; Size=Size(180, 22)@703; Image=Close2@658 |
| System.Windows.Forms.Timer | FadeTimer | Interval=10@734 |
| System.Windows.Forms.NotifyIcon | NotifyIcon | Text="Bijoy Bayanno"@405; ContextMenuStrip=NotifyMenu@388; BalloonTipIcon=1@336; BalloonTipText="Bijoy Bayanno :D"@353; BalloonTipTitle="Bijoy Bayanno"@370 |
| System.Windows.Forms.ContextMenuStrip | NotifyMenu | Name="NotifyMenu"@477; Size=Size(181, 54)@518 |
| System.Windows.Forms.ToolStripMenuItem | ShowToolStripMenuItem | Name="ShowToolStripMenuItem"@552; Text="Show as Topbar"@597; Size=Size(180, 22)@580; Image=show@535 |
| System.Windows.Forms.ToolStripSeparator | ToolStripSeparator1 | Name="ToolStripSeparator1"@614; Size=Size(177, 6)@641 |
| System.Windows.Forms.ToolTip | ToolTip | AutoPopDelay=5000@1717; InitialDelay=100@1731; ReshowDelay=100@1745 |
| System.Windows.Forms.PictureBox | btnClose | Name="btnClose"@826; Location=Point(237, 2)@809; Size=Size(18, 18)@851; TabIndex=4@877; Anchor=0@747; BackColor=Transparent@764; Image=Close2@781; TabStop=0@890; SizeMode=4@864 |
| System.Windows.Forms.PictureBox | btnDrag | Name="btnDrag"@1848; Location=Point(3, 2)@1831; Size=Size(87, 22)@1873; TabIndex=9@1887; BackColor=Transparent@1762; Image=GetObject("btnDrag.Image")@1807; TabStop=0@1900; Cursor=SizeAll@1779 |
| System.Windows.Forms.PictureBox | btnLEditor | Name="btnLEditor"@1636; Location=Point(132, 64)@1619; Size=Size(18, 18)@1661; TabIndex=8@1687; Anchor=0@1543; BackColor=Transparent@1560; Image=kb@1577; TabStop=0@1700; SizeMode=4@1674; ImeMode=0@1590 |
| System.Windows.Forms.PictureBox | btnMinimize | Name="btnMinimize"@993; Location=Point(214, 3)@976; Size=Size(18, 18)@1018; TabIndex=5@1044; Anchor=0@903; BackColor=Transparent@920; Image=GetObject("btnMinimize.Image")@948; TabStop=0@1057; SizeMode=4@1031 |
| System.Windows.Forms.PictureBox | btnOptions | Name="btnOptions"@1466; Location=Point(175, 64)@1449; Size=Size(18, 18)@1491; TabIndex=7@1517; Anchor=0@1373; BackColor=Transparent@1390; Image=tools@1407; TabStop=0@1530; SizeMode=4@1504; ImeMode=0@1420 |
| System.Windows.Forms.ComboBox | comLayouts | Name="comLayouts"@1309; Location=Point(112, 1)@1292; Size=Size(97, 23)@1334; TabIndex=0@1347; Font=.ctor("Times New Roman", 9, 0, 3, 0)@1240; TabStop=0@1360; FormattingEnabled=1@1253; ItemHeight=15@1267 |
| System.Windows.Forms.PictureBox | picIco | Name="picIco"@1116; Location=Point(86, 1)@1099; Size=Size(24, 24)@1141; TabIndex=6@1154; Image=Main@1074; TabStop=0@1167 |

### frmMain - event wiring (VB Handles, observed in set_*/constructor IL)

| sender | event | handler | wired in |
| --- | --- | --- | --- |
| frmMain | MouseHover | frmMain_MouseHover  [0x060001D0] | BijoyBayanno.frmMain::.ctor |
| frmMain | FormClosing | frmMain_FormClosing  [0x060001BA] | BijoyBayanno.frmMain::.ctor |
| frmMain | Load | frmMain_Load  [0x060001BB] | BijoyBayanno.frmMain::.ctor |
| frmMain | MouseDown | frmMain_MouseDown  [0x060001C8] | BijoyBayanno.frmMain::.ctor |
| btnClose | MouseLeave | btnClose_MouseLeave  [0x060001C5] | BijoyBayanno.frmMain::set_btnClose |
| btnClose | MouseHover | btnClose_MouseHover  [0x060001C4] | BijoyBayanno.frmMain::set_btnClose |
| btnClose | Click | btnClose_Click  [0x060001BE] | BijoyBayanno.frmMain::set_btnClose |
| btnDrag | MouseDown | btnDrag_MouseDown  [0x060001D1] | BijoyBayanno.frmMain::set_btnDrag |
| btnLEditor | MouseLeave | btnLEditor_MouseLeave  [0x060001CF] | BijoyBayanno.frmMain::set_btnLEditor |
| btnLEditor | MouseHover | btnLEditor_MouseHover  [0x060001CE] | BijoyBayanno.frmMain::set_btnLEditor |
| btnLEditor | Click | btnLEditor_Click  [0x060001CD] | BijoyBayanno.frmMain::set_btnLEditor |
| btnMinimize | MouseLeave | btnMinimize_MouseLeave  [0x060001C1] | BijoyBayanno.frmMain::set_btnMinimize |
| btnMinimize | MouseHover | btnMinimize_MouseHover  [0x060001C0] | BijoyBayanno.frmMain::set_btnMinimize |
| btnMinimize | Click | btnMinimize_Click  [0x060001BF] | BijoyBayanno.frmMain::set_btnMinimize |
| btnOptions | Click | btnOptions_Click  [0x060001CA] | BijoyBayanno.frmMain::set_btnOptions |
| btnOptions | MouseLeave | btnOptions_MouseLeave  [0x060001C3] | BijoyBayanno.frmMain::set_btnOptions |
| btnOptions | MouseHover | btnOptions_MouseHover  [0x060001C2] | BijoyBayanno.frmMain::set_btnOptions |
| CheckHandle | Tick | CheckHandle_Tick  [0x060001D2] | BijoyBayanno.frmMain::set_CheckHandle |
| comLayouts | SelectedIndexChanged | comLayouts_SelectedIndexChanged  [0x060001C6] | BijoyBayanno.frmMain::set_comLayouts |
| ExitToolStripMenuItem | Click | ExitToolStripMenuItem_Click  [0x060001B8] | BijoyBayanno.frmMain::set_ExitToolStripMenuItem |
| FadeTimer | Tick | FadeTimer_Tick  [0x060001BD] | BijoyBayanno.frmMain::set_FadeTimer |
| NotifyIcon | MouseClick | NotifyIcon_MouseClick  [0x060001B9] | BijoyBayanno.frmMain::set_NotifyIcon |
| NotifyIcon | MouseDoubleClick | NotifyIcon_MouseDoubleClick  [0x060001D3] | BijoyBayanno.frmMain::set_NotifyIcon |
| NotifyMenu | ItemClicked | NotifyMenu_ItemClicked  [0x060001C7] | BijoyBayanno.frmMain::set_NotifyMenu |
| picIco | Click | picIco_Click  [0x060001CB] | BijoyBayanno.frmMain::set_picIco |
| ShowToolStripMenuItem | Click | ShowToolStripMenuItem_Click  [0x060001BC] | BijoyBayanno.frmMain::set_ShowToolStripMenuItem |

### frmMain - z-order from Controls.Add call order

Listed in Add() call order. Verified on .NET Framework WinForms: index 0 is topmost and BringToFront sets index 0; therefore FIRST added is TOPMOST and last added is bottommost (inferred from this checked behavior):

btnLEditor (top) -> btnOptions (top) -> btnMinimize (top) -> picIco (top) -> btnClose (top) -> comLayouts (top) -> btnDrag (bottom)

## Form/type: BijoyBayanno.frmSplash

- Initializer method: 0x0600023e (InitializeComponent), RVA 0xe2a34, IL bytes 290, IL SHA-256 c543d757982cbf3c4864f6735afb4f78e73f3a1ea574485aa2c478b165cb067c (ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4).
- Designer resources: BijoyBayanno.frmSplash.resources, 64127 B, SHA-256 08b90a2486df2943894961bf097da5582ae5e1d9a3929b37dc38edf9d56e1d15.
- Backing fields (observed in metadata ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4): _FadeTimer [class:141], i [i4].

### frmSplash - form-level properties

| property | value | evidence |
| --- | --- | --- |
| AutoScaleDimensions | SizeF(6, 13) | IL@100 |
| AutoScaleMode | 1 | IL@108 |
| BackColor | WhiteSmoke | IL@120 |
| BackgroundImage | GetObject("$this.BackgroundImage") | IL@143 |
| BackgroundImageLayout | 0 | IL@151 |
| ClientSize | Size(240, 276) | IL@178 |
| DoubleBuffered | 1 | IL@186 |
| FormBorderStyle | 0 | IL@194 |
| MaximizeBox | 0 | IL@202 |
| MinimizeBox | 0 | IL@210 |
| Name | "frmSplash" | IL@222 |
| ShowInTaskbar | 0 | IL@246 |
| StartPosition | 1 | IL@254 |
| Text | "Splash" | IL@266 |
| TopMost | 1 | IL@274 |

### frmSplash - child controls

| observed/inferred type | control (setter target) | properties (value@IL offset) |
| --- | --- | --- |
| System.Windows.Forms.Timer | FadeTimer | Enabled=1@60; Interval=10@74 |

### frmSplash - event wiring (VB Handles, observed in set_*/constructor IL)

| sender | event | handler | wired in |
| --- | --- | --- | --- |
| frmSplash | Load | frmSplash_Load  [0x06000242] | BijoyBayanno.frmSplash::.ctor |
| FadeTimer | Tick | FadeTimer_Tick  [0x06000241] | BijoyBayanno.frmSplash::set_FadeTimer |

### frmSplash - z-order from Controls.Add call order

Listed in Add() call order. Verified on .NET Framework WinForms: index 0 is topmost and BringToFront sets index 0; therefore FIRST added is TOPMOST and last added is bottommost (inferred from this checked behavior):

 (bottom)

## Form/type: BijoyBayanno.frmOptions

- Initializer method: 0x060001d8 (InitializeComponent), RVA 0xdf534, IL bytes 4802, IL SHA-256 b1d42f2c66b11d2f73acb8990806bb189098b745911d30237f20792ca2f3bf3c (ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4).
- Designer resources: BijoyBayanno.frmOptions.resources, 3116 B, SHA-256 8266bc266b4d9087e321a159ea4ac34ea4c92476191c4a6bdddf086d20c31191.
- Backing fields (observed in metadata ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4): _TableLayoutPanel1 [class:153], _OK_Button [class:69], _Cancel_Button [class:69], _TabControl1 [class:97], _TabPage1 [class:101], _TabPage2 [class:101], _btnLayout [class:69], _chkStart [class:93], _GroupBox1 [class:81], _rWindow [class:157], _rGlobal [class:157], _GroupBox2 [class:81], _rAM3 [class:157], _rAM2 [class:157], _rAM1 [class:157], _PictureBox1 [class:109], _PictureBox2 [class:109], _GroupBox3 [class:81], _comKey [class:85], _chkShift [class:93], _chkCtrl [class:93], _chkAlt [class:93], _Label5 [class:61], _Label2 [class:61], _comLayouts [class:85], _Label1 [class:61], WorkLay [class:36].

### frmOptions - form-level properties

| property | value | evidence |
| --- | --- | --- |
| AutoScaleDimensions | SizeF(6, 13) | IL@4465 |
| AutoScaleMode | 1 | IL@4473 |
| ClientSize | Size(352, 401) | IL@4500 |
| FormBorderStyle | 1 | IL@4544 |
| Icon | GetObject("$this.Icon") | IL@4567 |
| MaximizeBox | 0 | IL@4575 |
| MinimizeBox | 0 | IL@4583 |
| Name | "frmOptions" | IL@4595 |
| ShowInTaskbar | 0 | IL@4603 |
| StartPosition | 1 | IL@4611 |
| Text | "Options" | IL@4623 |

### frmOptions - child controls

| observed/inferred type | control (setter target) | properties (value@IL offset) |
| --- | --- | --- |
| System.Windows.Forms.Button | Cancel_Button | Name="Cancel_Button"@978; Text="Cancel"@1034; Location=Point(261, 3)@961; Size=Size(67, 23)@1004; TabIndex=1@1017; Anchor=0@921; DialogResult=2@934 |
| System.Windows.Forms.GroupBox | GroupBox1 | Name="GroupBox1"@2453; Text="Layout Activation Mode (LAM)"@2525; Location=Point(10, 37)@2436; Size=Size(307, 69)@2482; TabIndex=1@2495; TabStop=0@2508 |
| System.Windows.Forms.GroupBox | GroupBox2 | Name="GroupBox2"@1658; Text="Application Mode"@1733; Location=Point(10, 112)@1641; Size=Size(307, 162)@1690; TabIndex=2@1703; TabStop=0@1716 |
| System.Windows.Forms.GroupBox | GroupBox3 | Name="GroupBox3"@3316; Text="Change Keyboard Shortcut"@3389; Location=Point(6, 6)@3299; Size=Size(315, 104)@3345; TabIndex=19@3359; TabStop=0@3372 |
| System.Windows.Forms.Label | Label1 | Name="Label1"@3457; Text="Select a Layout -"@3514; Location=Point(16, 25)@3440; Size=Size(87, 13)@3483; TabIndex=26@3497; AutoSize=1@3402; ImeMode=0@3415 |
| System.Windows.Forms.Label | Label2 | Name="Label2"@4381; Text="Shortcut Key -"@4438; Location=Point(16, 56)@4364; Size=Size(74, 13)@4407; TabIndex=19@4421; AutoSize=1@4326; ImeMode=0@4339 |
| System.Windows.Forms.Label | Label5 | Name="Label5"@4253; Text="e.g.- Alt + Ctrl + B (Shortcut key will be blocked)"@4313; Location=Point(69, 80)@4236; Size=Size(231, 13)@4282; TabIndex=20@4296; AutoSize=1@4198; ImeMode=0@4211 |
| System.Windows.Forms.Button | OK_Button | Name="OK_Button"@1091; Text="OK"@1147; Location=Point(182, 3)@1074; Size=Size(67, 23)@1117; TabIndex=0@1130; Anchor=0@1047 |
| System.Windows.Forms.PictureBox | PictureBox1 | Name="PictureBox1"@1906; Location=Point(25, 121)@1889; Size=Size(168, 31)@1935; TabIndex=3@1948; Image=SysTray@1864; TabStop=0@1961 |
| System.Windows.Forms.PictureBox | PictureBox2 | Name="PictureBox2"@1792; Location=Point(25, 65)@1775; Size=Size(254, 28)@1821; TabIndex=4@1834; Image=TopBar@1750; TabStop=0@1847 |
| System.Windows.Forms.TabControl | TabControl1 | Name="TabControl1"@1235; Location=Point(9, 12)@1218; Size=Size(335, 345)@1280; TabIndex=1@1293; SelectedIndex=0@1248 |
| System.Windows.Forms.TabPage | TabPage1 | Name="TabPage1"@1403; Text="General"@1488; Location=Point(4, 22)@1386; Size=Size(327, 319)@1458; TabIndex=0@1471; UseVisualStyleBackColor=1@1501; Padding=Padding(3)@1426 |
| System.Windows.Forms.TabPage | TabPage2 | Name="TabPage2"@2994; Text="Layouts"@3079; Location=Point(4, 22)@2977; Size=Size(327, 319)@3049; TabIndex=1@3062; UseVisualStyleBackColor=1@3092; Padding=Padding(3)@3017 |
| System.Windows.Forms.TableLayoutPanel | TableLayoutPanel1 | Name="TableLayoutPanel1"@669; Location=Point(9, 363)@652; Size=Size(335, 29)@739; TabIndex=0@752; Anchor=10@452; RowCount=1@682; ColumnCount=3@465 |
| System.Windows.Forms.Button | btnLayout | Name="btnLayout"@823; Text=" Layout Creator/Editor..."@882; Location=Point(3, 3)@806; Size=Size(145, 23)@852; TabIndex=2@865; Image=kb@769; UseVisualStyleBackColor=1@908 |
| System.Windows.Forms.CheckBox | chkAlt | Name="chkAlt"@4115; Text="Alt +"@4172; Location=Point(106, 55)@4098; Size=Size(47, 17)@4141; TabIndex=21@4155; AutoSize=1@4047; Enabled=0@4060; ImeMode=0@4073; UseVisualStyleBackColor=1@4185 |
| System.Windows.Forms.CheckBox | chkCtrl | Name="chkCtrl"@3964; Text="Ctrl +"@4021; Location=Point(151, 55)@3947; Size=Size(50, 17)@3990; TabIndex=22@4004; AutoSize=1@3893; Enabled=0@3906; ImeMode=0@3919; UseVisualStyleBackColor=1@4034 |
| System.Windows.Forms.CheckBox | chkShift | Name="chkShift"@3810; Text="Shift +"@3867; Location=Point(200, 55)@3793; Size=Size(56, 17)@3836; TabIndex=23@3850; AutoSize=1@3739; Enabled=0@3752; ImeMode=0@3765; UseVisualStyleBackColor=1@3880 |
| System.Windows.Forms.CheckBox | chkStart | Name="chkStart"@2858; Text="Start Bijoy Bayanno when Windows starts"@2917; Location=Point(10, 14)@2841; Size=Size(216, 17)@2887; TabIndex=0@2900; AutoSize=1@2816; UseVisualStyleBackColor=1@2930 |
| System.Windows.Forms.ComboBox | comKey | Name="comKey"@3686; Location=Point(257, 53)@3669; Size=Size(41, 21)@3712; TabIndex=24@3726; Enabled=0@3628; FormattingEnabled=1@3641 |
| System.Windows.Forms.ComboBox | comLayouts | Name="comLayouts"@3572; Location=Point(140, 22)@3555; Size=Size(158, 21)@3601; TabIndex=25@3615; FormattingEnabled=1@3527 |
| System.Windows.Forms.RadioButton | rAM1 | Name="rAM1"@2280; Text="Automatic (Remember last state)"@2352; Location=Point(6, 19)@2263; Size=Size(177, 17)@2309; TabIndex=0@2322; AutoSize=1@2226; TabStop=1@2335; UseVisualStyleBackColor=1@2365 |
| System.Windows.Forms.RadioButton | rAM2 | Name="rAM2"@2141; Text="Top Bar (Always start as Topbar)"@2200; Location=Point(6, 42)@2124; Size=Size(179, 17)@2170; TabIndex=1@2183; AutoSize=1@2100; UseVisualStyleBackColor=1@2213 |
| System.Windows.Forms.RadioButton | rAM3 | Name="rAM3"@2015; Text="System Tray (Always start as System Tray Icon)"@2074; Location=Point(6, 99)@1998; Size=Size(247, 17)@2044; TabIndex=2@2057; AutoSize=1@1974; UseVisualStyleBackColor=1@2087 |
| System.Windows.Forms.RadioButton | rGlobal | Name="rGlobal"@2718; Text="Global (Active a layout for all windows at a time)"@2790; Location=Point(6, 19)@2701; Size=Size(249, 17)@2747; TabIndex=0@2760; AutoSize=1@2664; TabStop=1@2773; UseVisualStyleBackColor=1@2803 |
| System.Windows.Forms.RadioButton | rWindow | Name="rWindow"@2579; Text="Window Based (Remember active layout for each window)"@2638; Location=Point(6, 42)@2562; Size=Size(301, 17)@2608; TabIndex=1@2621; AutoSize=1@2538; UseVisualStyleBackColor=1@2651 |

### frmOptions - event wiring (VB Handles, observed in set_*/constructor IL)

| sender | event | handler | wired in |
| --- | --- | --- | --- |
| frmOptions | Load | frmSettings_Load  [0x0600020F] | BijoyBayanno.frmOptions::.ctor |
| btnLayout | Click | btnLayout_Click  [0x06000210] | BijoyBayanno.frmOptions::set_btnLayout |
| Cancel_Button | Click | Cancel_Button_Click  [0x0600020E] | BijoyBayanno.frmOptions::set_Cancel_Button |
| chkAlt | CheckedChanged | chkAlt_CheckedChanged  [0x06000211] | BijoyBayanno.frmOptions::set_chkAlt |
| chkCtrl | CheckedChanged | chkCtrl_CheckedChanged  [0x06000212] | BijoyBayanno.frmOptions::set_chkCtrl |
| comLayouts | SelectedIndexChanged | comLayouts_SelectedIndexChanged  [0x06000214] | BijoyBayanno.frmOptions::set_comLayouts |
| comLayouts | MouseClick | comLayouts_MouseClick  [0x06000213] | BijoyBayanno.frmOptions::set_comLayouts |
| OK_Button | Click | OK_Button_Click  [0x0600020D] | BijoyBayanno.frmOptions::set_OK_Button |

### frmOptions - z-order from Controls.Add call order

Listed in Add() call order. Verified on .NET Framework WinForms: index 0 is topmost and BringToFront sets index 0; therefore FIRST added is TOPMOST and last added is bottommost (inferred from this checked behavior):

TabPage1 (top) -> TabPage2 (top) -> GroupBox2 (top) -> GroupBox1 (top) -> chkStart (top) -> PictureBox2 (top) -> PictureBox1 (top) -> rAM3 (top) -> rAM2 (top) -> rAM1 (top) -> rWindow (top) -> rGlobal (top) -> GroupBox3 (top) -> Label1 (top) -> comLayouts (top) -> comKey (top) -> chkShift (top) -> chkCtrl (top) -> chkAlt (top) -> Label5 (top) -> Label2 (top) -> TabControl1 (top) -> TableLayoutPanel1 (bottom)

## Form/type: BijoyBayanno.frmLayoutCreator

- Initializer method: 0x06000065 (InitializeComponent), RVA 0xd2914, IL bytes 24563, IL SHA-256 5c2fd5a8ee6730bb7e17551eb03d803c718223300148276b06610cb2a7c08ba6 (ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4).
- Designer resources: BijoyBayanno.frmLayoutCreator.resources, 18508 B, SHA-256 ded02d32b02863b9ead15c43e026772927f047ada42a37c9546f4b4b754dbe93.
- Backing fields (observed in metadata ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4): _GroupBox2 [class:81], _txtName [class:65], _Label1 [class:61], _txtIco [class:65], _Label3 [class:61], _Label2 [class:61], _Label4 [class:61], _Label5 [class:61], _Label6 [class:61], _comLayouts [class:85], _Label7 [class:61], _btnEdit [class:69], _btnNew [class:69], _dlgFont [class:89], _btnFont [class:69], _comKey [class:85], _chkShift [class:93], _chkCtrl [class:93], _chkAlt [class:93], _btnSave [class:69], _TabControl1 [class:97], _TabPage1 [class:101], _GroupBox1 [class:81], _chkRShift [class:93], _chkLShift [class:93], _Button30 [class:69], _Button29 [class:69], _Button28 [class:69], _Button27 [class:69], _Button26 [class:69], _Button23 [class:69], _Button24 [class:69], _Button25 [class:69], _Button20 [class:69], _Button21 [class:69], _Button22 [class:69], _Button17 [class:69], _Button18 [class:69], _Button19 [class:69], _Button16 [class:69], _Button15 [class:69], _Button14 [class:69], _Button11 [class:69], _Button13 [class:69], _Button12 [class:69], _Button10 [class:69], _Button9 [class:69], _Button8 [class:69], _Button7 [class:69], _MyButton48 [class:140], _btnRShift [class:69], _MyButton47 [class:140], _Button5 [class:69], _MyButton46 [class:140], _MyButton45 [class:140], _MyButton44 [class:140], _MyButton43 [class:140], _MyButton42 [class:140], _Button4 [class:69], _MyButton41 [class:140], _MyButton40 [class:140], _btnLShift [class:69], _Button2 [class:69], _MyButton39 [class:140], _Button1 [class:69], _MyButton29 [class:140], _MyButton30 [class:140], _MyButton31 [class:140], _MyButton32 [class:140], _MyButton33 [class:140], _MyButton34 [class:140], _MyButton35 [class:140], _MyButton36 [class:140], _MyButton37 [class:140], _MyButton38 [class:140], _MyButton28 [class:140], _MyButton19 [class:140], _MyButton20 [class:140], _MyButton21 [class:140], _MyButton22 [class:140], _MyButton23 [class:140], _MyButton24 [class:140], _MyButton25 [class:140], _MyButton26 [class:140], _MyButton27 [class:140], _MyButton10 [class:140], _MyButton11 [class:140], _MyButton12 [class:140], _MyButton13 [class:140], _MyButton14 [class:140], _MyButton15 [class:140], _MyButton16 [class:140], _MyButton17 [class:140], _MyButton18 [class:140], _MyButton9 [class:140], _MyButton8 [class:140], _MyButton7 [class:140], _MyButton6 [class:140], _MyButton5 [class:140], _MyButton4 [class:140], _MyButton3 [class:140], _MyButton2 [class:140], _MyButton1 [class:140], _TabPage2 [class:101], _chkKey [class:93], _Column1 [class:105], _Column2 [class:105], _Label9 [class:61], _txtCom [class:65], _Label8 [class:61], _txtSeq [class:65], _btnDown [class:69], _btnUp [class:69], _btnUpdate [class:69], _btnAdd [class:69], _GroupBox3 [class:81], _picIco24 [class:109], _picIco16 [class:109], _lblNotFound [class:61], _btnDel [class:69], _dgJuks [class:113], _Label11 [class:61], _Label10 [class:61], _txtComHex [class:65], _txtSeqHex [class:65], _Label12 [class:61], _btnCancel [class:69], _chkListG [class:93], _ToolTips [class:73], _btnInsert [class:69], _Label13 [class:61], _txtCounter [class:65], blankLayout [class:41<i4,string[]>], flagChar [bool], flagHex [bool], WorkLay [class:36].

### frmLayoutCreator - form-level properties

| property | value | evidence |
| --- | --- | --- |
| AutoScaleDimensions | SizeF(6, 13) | IL@24098 |
| AutoScaleMode | 1 | IL@24106 |
| ClientSize | Size(752, 437) | IL@24133 |
| FormBorderStyle | 1 | IL@24303 |
| Icon | GetObject("$this.Icon") | IL@24326 |
| MaximizeBox | 0 | IL@24334 |
| Name | "frmLayoutCreator" | IL@24346 |
| StartPosition | 1 | IL@24354 |
| Text | "Keyboard Layout Editor 1.0.1" | IL@24366 |

### frmLayoutCreator - child controls

| observed/inferred type | control (setter target) | properties (value@IL offset) |
| --- | --- | --- |
| System.Windows.Forms.Button | Button1 | Name="Button1"@12048; Text="Tab"@12108; Location=Point(6, 55)@12031; Size=Size(48, 30)@12074; TabIndex=250@12091; ImeMode=0@12007; UseVisualStyleBackColor=1@12121; FlatStyle=0@11994 |
| System.Windows.Forms.Button | Button10 | Name="Button10"@10765; Text="Alt"@10825; Location=Point(351, 163)@10748; Size=Size(42, 30)@10791; TabIndex=269@10808; ImeMode=0@10717; UseVisualStyleBackColor=1@10838; FlatStyle=0@10704 |
| System.Windows.Forms.Button | Button11 | Name="Button11"@10341; Location=Point(399, 163)@10324; Size=Size(42, 30)@10367; TabIndex=272@10384; Image=Win@10280; ImeMode=0@10293; UseVisualStyleBackColor=1@10397; FlatStyle=0@10263 |
| System.Windows.Forms.Button | Button12 | Name="Button12"@10618; Text="Ctrl"@10678; Location=Point(494, 163)@10601; Size=Size(42, 30)@10644; TabIndex=270@10661; ImeMode=0@10570; UseVisualStyleBackColor=1@10691; FlatStyle=0@10557 |
| System.Windows.Forms.Button | Button13 | Name="Button13"@10488; Location=Point(447, 163)@10471; Size=Size(41, 30)@10514; TabIndex=271@10531; Image=XKey@10427; ImeMode=0@10440; UseVisualStyleBackColor=1@10544; FlatStyle=0@10410 |
| System.Windows.Forms.Button | Button14 | Name="Button14"@10160; Text="2"@10237; Location=Point(602, 127)@10143; Size=Size(30, 30)@10186; TabIndex=273@10203; ImeMode=0@10115; UseVisualStyleBackColor=1@10250; FlatStyle=0@10102; Tag="98"@10220 |
| System.Windows.Forms.Button | Button15 | Name="Button15"@9999; Text="1"@10076; Location=Point(566, 127)@9982; Size=Size(30, 30)@10025; TabIndex=274@10042; ImeMode=0@9954; UseVisualStyleBackColor=1@10089; FlatStyle=0@9941; Tag="97"@10059 |
| System.Windows.Forms.Button | Button16 | Name="Button16"@9838; Text="3"@9915; Location=Point(638, 127)@9821; Size=Size(30, 30)@9864; TabIndex=275@9881; ImeMode=0@9793; UseVisualStyleBackColor=1@9928; FlatStyle=0@9780; Tag="99"@9898 |
| System.Windows.Forms.Button | Button17 | Name="Button17"@9355; Text="6"@9432; Location=Point(638, 91)@9338; Size=Size(30, 30)@9381; TabIndex=278@9398; ImeMode=0@9310; UseVisualStyleBackColor=1@9445; FlatStyle=0@9297; Tag="102"@9415 |
| System.Windows.Forms.Button | Button18 | Name="Button18"@9516; Text="4"@9593; Location=Point(566, 91)@9499; Size=Size(30, 30)@9542; TabIndex=277@9559; ImeMode=0@9471; UseVisualStyleBackColor=1@9606; FlatStyle=0@9458; Tag="100"@9576 |
| System.Windows.Forms.Button | Button19 | Name="Button19"@9677; Text="5"@9754; Location=Point(602, 91)@9660; Size=Size(30, 30)@9703; TabIndex=276@9720; ImeMode=0@9632; UseVisualStyleBackColor=1@9767; FlatStyle=0@9619; Tag="101"@9737 |
| System.Windows.Forms.Button | Button2 | Name="Button2"@11908; Text="Caps"@11968; Location=Point(6, 91)@11891; Size=Size(63, 30)@11934; TabIndex=252@11951; ImeMode=0@11867; UseVisualStyleBackColor=1@11981; FlatStyle=0@11854 |
| System.Windows.Forms.Button | Button20 | Name="Button20"@9033; Text="9"@9110; Location=Point(638, 55)@9016; Size=Size(30, 30)@9059; TabIndex=281@9076; ImeMode=0@8988; UseVisualStyleBackColor=1@9123; FlatStyle=0@8975; Tag="105"@9093 |
| System.Windows.Forms.Button | Button21 | Name="Button21"@7420; Text="7"@7497; Location=Point(566, 55)@7403; Size=Size(30, 30)@7446; TabIndex=280@7463; ImeMode=0@7375; UseVisualStyleBackColor=1@7510; FlatStyle=0@7362; Tag="103"@7480 |
| System.Windows.Forms.Button | Button22 | Name="Button22"@9194; Text="8"@9271; Location=Point(602, 55)@9177; Size=Size(30, 30)@9220; TabIndex=279@9237; ImeMode=0@9149; UseVisualStyleBackColor=1@9284; FlatStyle=0@9136; Tag="104"@9254 |
| System.Windows.Forms.Button | Button23 | Name="Button23"@8618; Text="*"@8678; Location=Point(638, 19)@8601; Size=Size(30, 30)@8644; TabIndex=284@8661; ImeMode=0@8573; UseVisualStyleBackColor=1@8691; FlatStyle=0@8560 |
| System.Windows.Forms.Button | Button24 | Name="Button24"@8762; Location=Point(566, 19)@8745; Size=Size(30, 30)@8788; TabIndex=283@8805; ImeMode=0@8717; UseVisualStyleBackColor=1@8818; FlatStyle=0@8704 |
| System.Windows.Forms.Button | Button25 | Name="Button25"@8889; Text="/"@8949; Location=Point(602, 19)@8872; Size=Size(30, 30)@8915; TabIndex=282@8932; ImeMode=0@8844; UseVisualStyleBackColor=1@8962; FlatStyle=0@8831 |
| System.Windows.Forms.Button | Button26 | Name="Button26"@8457; Text="0"@8534; Location=Point(566, 163)@8440; Size=Size(66, 30)@8483; TabIndex=285@8500; ImeMode=0@8409; UseVisualStyleBackColor=1@8547; FlatStyle=0@8396; Tag="96"@8517 |
| System.Windows.Forms.Button | Button27 | Name="Button27"@8310; Text="-"@8370; Location=Point(674, 19)@8293; Size=Size(30, 30)@8336; TabIndex=286@8353; ImeMode=0@8265; UseVisualStyleBackColor=1@8383; FlatStyle=0@8252 |
| System.Windows.Forms.Button | Button28 | Name="Button28"@8166; Text="+"@8226; Location=Point(674, 55)@8149; Size=Size(30, 66)@8192; TabIndex=287@8209; ImeMode=0@8121; UseVisualStyleBackColor=1@8239; FlatStyle=0@8108 |
| System.Windows.Forms.Button | Button29 | Name="Button29"@8039; Location=Point(674, 127)@8022; Size=Size(30, 66)@8065; TabIndex=288@8082; ImeMode=0@7994; UseVisualStyleBackColor=1@8095; FlatStyle=0@7981 |
| System.Windows.Forms.Button | Button30 | Name="Button30"@7895; Text="."@7955; Location=Point(638, 163)@7878; Size=Size(30, 30)@7921; TabIndex=289@7938; ImeMode=0@7847; UseVisualStyleBackColor=1@7968; FlatStyle=0@7834 |
| System.Windows.Forms.Button | Button4 | Name="Button4"@11628; Text="ΓåÉ Bksp"@11688; Location=Point(474, 19)@11611; Size=Size(62, 30)@11654; TabIndex=256@11671; ImeMode=0@11583; UseVisualStyleBackColor=1@11701; FlatStyle=0@11570 |
| System.Windows.Forms.Button | Button5 | Name="Button5"@11484; Text="Enter"@11544; Location=Point(471, 91)@11467; Size=Size(65, 30)@11510; TabIndex=262@11527; ImeMode=0@11439; UseVisualStyleBackColor=1@11557; FlatStyle=0@11426 |
| System.Windows.Forms.Button | Button7 | Name="Button7"@11196; Text="Ctrl"@11256; Location=Point(6, 163)@11179; Size=Size(42, 30)@11222; TabIndex=266@11239; ImeMode=0@11152; UseVisualStyleBackColor=1@11269; FlatStyle=0@11139 |
| System.Windows.Forms.Button | Button8 | Name="Button8"@11070; Location=Point(54, 163)@11053; Size=Size(42, 30)@11096; TabIndex=267@11113; Image=Win@11012; ImeMode=0@11025; UseVisualStyleBackColor=1@11126; FlatStyle=0@10995 |
| System.Windows.Forms.Button | Button9 | Name="Button9"@10909; Text="Alt"@10969; Location=Point(102, 163)@10892; Size=Size(42, 30)@10935; TabIndex=268@10952; ImeMode=0@10864; UseVisualStyleBackColor=1@10982; FlatStyle=0@10851 |
| System.Windows.Forms.DataGridViewTextBoxColumn | Column1 | Name="Column1"@15256 |
| System.Windows.Forms.DataGridViewTextBoxColumn | Column2 | Name="Column2"@15334 |
| System.Windows.Forms.GroupBox | GroupBox1 | Name="GroupBox1"@7270; Text="Layout"@7349; Location=Point(6, 6)@7253; Size=Size(713, 207)@7302; TabIndex=213@7319; TabStop=0@7332 |
| System.Windows.Forms.GroupBox | GroupBox2 | Name="GroupBox2"@2067; Text="Layout Informations"@2143; Location=Point(8, 47)@2050; Size=Size(735, 101)@2096; TabIndex=213@2113; TabStop=0@2126 |
| System.Windows.Forms.GroupBox | GroupBox3 | Name="GroupBox3"@2257; Text="Icon Preview"@2327; Location=Point(593, 22)@2240; Size=Size(88, 59)@2283; TabIndex=13@2297; TabStop=0@2310 |
| System.Windows.Forms.Label | Label1 | Name="Label1"@3982; Text="Layout Name"@4038; Location=Point(6, 22)@3965; Size=Size(70, 13)@4008; TabIndex=0@4021; AutoSize=1@3928; ImeMode=0@3941 |
| System.Windows.Forms.Label | Label10 | Name="Label10"@13417; Text="or"@13474; Location=Point(470, 33)@13400; Size=Size(16, 13)@13443; TabIndex=14@13457; AutoSize=1@13359; ImeMode=0@13372 |
| System.Windows.Forms.Label | Label11 | Name="Label11"@13289; Text="or"@13346; Location=Point(470, 68)@13272; Size=Size(16, 13)@13315; TabIndex=15@13329; AutoSize=1@13231; ImeMode=0@13244 |
| System.Windows.Forms.Label | Label12 | Name="Label12"@14621; Text="Comma Separated Hex Code"@14680; Location=Point(533, 12)@14604; Size=Size(144, 13)@14650; TabIndex=3@14663; AutoSize=1@14563; ImeMode=0@14576 |
| System.Windows.Forms.Label | Label13 | Name="Label13"@12758; Text="row(s)"@12815; Location=Point(505, 166)@12741; Size=Size(35, 13)@12784; TabIndex=19@12798; AutoSize=1@12710 |
| System.Windows.Forms.Label | Label2 | Name="Label2"@3859; Text="Shortcut Key"@3915; Location=Point(6, 52)@3842; Size=Size(68, 13)@3885; TabIndex=2@3898; AutoSize=1@3805; ImeMode=0@3818 |
| System.Windows.Forms.Label | Label3 | Name="Label3"@3736; Text="Icon Name"@3792; Location=Point(6, 78)@3719; Size=Size(59, 13)@3762; TabIndex=4@3775; AutoSize=1@3682; ImeMode=0@3695 |
| System.Windows.Forms.Label | Label4 | Name="Label4"@3526; Text="e.g.- Bijoy Classic, Bijoy Unicode..."@3585; Location=Point(298, 22)@3509; Size=Size(169, 13)@3555; TabIndex=6@3568; AutoSize=1@3468; ImeMode=0@3481 |
| System.Windows.Forms.Label | Label5 | Name="Label5"@3396; Text="e.g.- Alt + Ctrl + B (Shortcut key will be blocked)"@3455; Location=Point(298, 52)@3379; Size=Size(231, 13)@3425; TabIndex=7@3438; AutoSize=1@3338; ImeMode=0@3351 |
| System.Windows.Forms.Label | Label6 | Name="Label6"@3266; Text="Name of Icon in Icons Folder, e.g.- Classic, Unicode..."@3325; Location=Point(298, 78)@3249; Size=Size(261, 13)@3295; TabIndex=8@3308; AutoSize=1@3208; ImeMode=0@3221 |
| System.Windows.Forms.Label | Label7 | Name="Label7"@4287; Text="Current Layouts"@4347; Location=Point(12, 15)@4270; Size=Size(81, 13)@4313; TabIndex=215@4330; AutoSize=1@4232; ImeMode=0@4245 |
| System.Windows.Forms.Label | Label8 | Name="Label8"@14751; Text="Sequence"@14807; Location=Point(276, 33)@14734; Size=Size(56, 13)@14777; TabIndex=3@14790; AutoSize=1@14693; ImeMode=0@14706 |
| System.Windows.Forms.Label | Label9 | Name="Label9"@14397; Text="Combination"@14453; Location=Point(276, 71)@14380; Size=Size(65, 13)@14423; TabIndex=5@14436; AutoSize=1@14339; ImeMode=0@14352 |
| BijoyBayanno.myButton | MyButton1 | Name="MyButton1"@23942; Location=Point(75, 91)@23925; Size=Size(30, 30)@24041; TabIndex=0@24054; ForeColor=ControlText@23900; NormalKey="a"@23959; ShiftKey="A"@23989; ShiftState=0@24015; Tag="65"@24071 |
| BijoyBayanno.myButton | MyButton10 | Name="MyButton10"@20942; Location=Point(382, 127)@20925; Size=Size(30, 30)@21041; TabIndex=229@21058; NormalKey="."@20959; ShiftKey=">"@20989; ShiftState=0@21015; Tag="190"@21075 |
| BijoyBayanno.myButton | MyButton11 | Name="MyButton11"@21120; Location=Point(346, 127)@21103; Size=Size(30, 30)@21219; TabIndex=228@21236; NormalKey=","@21137; ShiftKey="<"@21167; ShiftState=0@21193; Tag="188"@21253 |
| BijoyBayanno.myButton | MyButton12 | Name="MyButton12"@21298; Location=Point(310, 127)@21281; Size=Size(30, 30)@21397; TabIndex=13@21411; NormalKey="m"@21315; ShiftKey="M"@21345; ShiftState=0@21371; Tag="77"@21428 |
| BijoyBayanno.myButton | MyButton13 | Name="MyButton13"@21473; Location=Point(274, 127)@21456; Size=Size(30, 30)@21572; TabIndex=14@21586; NormalKey="n"@21490; ShiftKey="N"@21520; ShiftState=0@21546; Tag="78"@21603 |
| BijoyBayanno.myButton | MyButton14 | Name="MyButton14"@21648; Location=Point(238, 127)@21631; Size=Size(30, 30)@21747; TabIndex=2@21760; NormalKey="b"@21665; ShiftKey="B"@21695; ShiftState=0@21721; Tag="66"@21777 |
| BijoyBayanno.myButton | MyButton15 | Name="MyButton15"@21822; Location=Point(202, 127)@21805; Size=Size(30, 30)@21921; TabIndex=22@21935; NormalKey="v"@21839; ShiftKey="V"@21869; ShiftState=0@21895; Tag="86"@21952 |
| BijoyBayanno.myButton | MyButton16 | Name="MyButton16"@21997; Location=Point(166, 127)@21980; Size=Size(30, 30)@22096; TabIndex=3@22109; NormalKey="c"@22014; ShiftKey="C"@22044; ShiftState=0@22070; Tag="67"@22126 |
| BijoyBayanno.myButton | MyButton17 | Name="MyButton17"@22171; Location=Point(130, 127)@22154; Size=Size(30, 30)@22270; TabIndex=24@22284; NormalKey="x"@22188; ShiftKey="X"@22218; ShiftState=0@22244; Tag="88"@22301 |
| BijoyBayanno.myButton | MyButton18 | Name="MyButton18"@22360; Location=Point(94, 127)@22343; Size=Size(30, 30)@22459; TabIndex=26@22473; ForeColor=ControlText@22318; NormalKey="z"@22377; ShiftKey="Z"@22407; ShiftState=0@22433; Tag="90"@22490 |
| BijoyBayanno.myButton | MyButton19 | Name="MyButton19"@19357; Location=Point(348, 55)@19340; Size=Size(30, 30)@19456; TabIndex=15@19470; NormalKey="o"@19374; ShiftKey="O"@19404; ShiftState=0@19430; Tag="79"@19487 |
| BijoyBayanno.myButton | MyButton2 | Name="MyButton2"@23753; Location=Point(111, 91)@23736; Size=Size(30, 30)@23852; TabIndex=19@23866; NormalKey="s"@23770; ShiftKey="S"@23800; ShiftState=0@23826; Tag="83"@23883 |
| BijoyBayanno.myButton | MyButton20 | Name="MyButton20"@19532; Location=Point(312, 55)@19515; Size=Size(30, 30)@19631; TabIndex=9@19645; NormalKey="i"@19549; ShiftKey="I"@19579; ShiftState=0@19605; Tag="73"@19662 |
| BijoyBayanno.myButton | MyButton21 | Name="MyButton21"@19707; Location=Point(276, 55)@19690; Size=Size(30, 30)@19806; TabIndex=21@19820; NormalKey="u"@19724; ShiftKey="U"@19754; ShiftState=0@19780; Tag="85"@19837 |
| BijoyBayanno.myButton | MyButton22 | Name="MyButton22"@19882; Location=Point(240, 55)@19865; Size=Size(30, 30)@19981; TabIndex=25@19995; NormalKey="y"@19899; ShiftKey="Y"@19929; ShiftState=0@19955; Tag="89"@20012 |
| BijoyBayanno.myButton | MyButton23 | Name="MyButton23"@20057; Location=Point(204, 55)@20040; Size=Size(30, 30)@20156; TabIndex=20@20170; NormalKey="t"@20074; ShiftKey="T"@20104; ShiftState=0@20130; Tag="84"@20187 |
| BijoyBayanno.myButton | MyButton24 | Name="MyButton24"@20232; Location=Point(168, 55)@20215; Size=Size(30, 30)@20331; TabIndex=18@20345; NormalKey="r"@20249; ShiftKey="R"@20279; ShiftState=0@20305; Tag="82"@20362 |
| BijoyBayanno.myButton | MyButton25 | Name="MyButton25"@20407; Location=Point(132, 55)@20390; Size=Size(30, 30)@20506; TabIndex=5@20519; NormalKey="e"@20424; ShiftKey="E"@20454; ShiftState=0@20480; Tag="69"@20536 |
| BijoyBayanno.myButton | MyButton26 | Name="MyButton26"@20578; Location=Point(96, 55)@20561; Size=Size(30, 30)@20677; TabIndex=23@20691; NormalKey="w"@20595; ShiftKey="W"@20625; ShiftState=0@20651; Tag="87"@20708 |
| BijoyBayanno.myButton | MyButton27 | Name="MyButton27"@20767; Location=Point(60, 55)@20750; Size=Size(30, 30)@20866; TabIndex=17@20880; ForeColor=ControlText@20725; NormalKey="q"@20784; ShiftKey="Q"@20814; ShiftState=0@20840; Tag="81"@20897 |
| BijoyBayanno.myButton | MyButton28 | Name="MyButton28"@19182; Location=Point(384, 55)@19165; Size=Size(30, 30)@19281; TabIndex=16@19295; NormalKey="p"@19199; ShiftKey="P"@19229; ShiftState=0@19255; Tag="80"@19312 |
| BijoyBayanno.myButton | MyButton29 | Name="MyButton29"@17394; Location=Point(366, 19)@17377; Size=Size(30, 30)@17493; TabIndex=249@17510; NormalKey="0"@17411; ShiftKey=")"@17441; ShiftState=0@17467; Tag="48"@17527 |
| BijoyBayanno.myButton | MyButton3 | Name="MyButton3"@23582; Location=Point(147, 91)@23565; Size=Size(30, 30)@23681; TabIndex=4@23694; NormalKey="d"@23599; ShiftKey="D"@23629; ShiftState=0@23655; Tag="68"@23711 |
| BijoyBayanno.myButton | MyButton30 | Name="MyButton30"@17572; Location=Point(330, 19)@17555; Size=Size(30, 30)@17671; TabIndex=248@17688; NormalKey="9"@17589; ShiftKey="("@17619; ShiftState=0@17645; Tag="57"@17705 |
| BijoyBayanno.myButton | MyButton31 | Name="MyButton31"@17750; Location=Point(294, 19)@17733; Size=Size(30, 30)@17849; TabIndex=247@17866; NormalKey="8"@17767; ShiftKey="*"@17797; ShiftState=0@17823; Tag="56"@17883 |
| BijoyBayanno.myButton | MyButton32 | Name="MyButton32"@17928; Location=Point(258, 19)@17911; Size=Size(30, 30)@18027; TabIndex=246@18044; NormalKey="7"@17945; ShiftKey="&"@17975; ShiftState=0@18001; Tag="55"@18061 |
| BijoyBayanno.myButton | MyButton33 | Name="MyButton33"@18106; Location=Point(222, 19)@18089; Size=Size(30, 30)@18205; TabIndex=245@18222; NormalKey="6"@18123; ShiftKey="^"@18153; ShiftState=0@18179; Tag="54"@18239 |
| BijoyBayanno.myButton | MyButton34 | Name="MyButton34"@18284; Location=Point(186, 19)@18267; Size=Size(30, 30)@18383; TabIndex=244@18400; NormalKey="5"@18301; ShiftKey="%"@18331; ShiftState=0@18357; Tag="53"@18417 |
| BijoyBayanno.myButton | MyButton35 | Name="MyButton35"@18462; Location=Point(150, 19)@18445; Size=Size(30, 30)@18561; TabIndex=243@18578; NormalKey="4"@18479; ShiftKey="$"@18509; ShiftState=0@18535; Tag="52"@18595 |
| BijoyBayanno.myButton | MyButton36 | Name="MyButton36"@18637; Location=Point(114, 19)@18620; Size=Size(30, 30)@18736; TabIndex=242@18753; NormalKey="3"@18654; ShiftKey="#"@18684; ShiftState=0@18710; Tag="51"@18770 |
| BijoyBayanno.myButton | MyButton37 | Name="MyButton37"@18812; Location=Point(78, 19)@18795; Size=Size(30, 30)@18911; TabIndex=241@18928; NormalKey="2"@18829; ShiftKey="@"@18859; ShiftState=0@18885; Tag="50"@18945 |
| BijoyBayanno.myButton | MyButton38 | Name="MyButton38"@19004; Location=Point(42, 19)@18987; Size=Size(30, 30)@19103; TabIndex=240@19120; ForeColor=ControlText@18962; NormalKey="1"@19021; ShiftKey="!"@19051; ShiftState=0@19077; Tag="49"@19137 |
| BijoyBayanno.myButton | MyButton39 | Name="MyButton39"@17216; Location=Point(6, 19)@17199; Size=Size(30, 30)@17315; TabIndex=251@17332; ForeColor=ControlText@17175; NormalKey="`"@17233; ShiftKey="~"@17263; ShiftState=0@17289; Tag="192"@17349 |
| BijoyBayanno.myButton | MyButton4 | Name="MyButton4"@23408; Location=Point(183, 91)@23391; Size=Size(30, 30)@23507; TabIndex=6@23520; NormalKey="f"@23425; ShiftKey="F"@23455; ShiftState=0@23481; Tag="70"@23537 |
| BijoyBayanno.myButton | MyButton40 | Name="MyButton40"@17025; Location=Point(402, 19)@17008; Size=Size(30, 30)@17124; TabIndex=254@17141; NormalKey="-"@17042; ShiftKey="_"@17072; ShiftState=0@17098; Tag="189"@17158 |
| BijoyBayanno.myButton | MyButton41 | Name="MyButton41"@16847; Location=Point(438, 19)@16830; Size=Size(30, 30)@16946; TabIndex=255@16963; NormalKey="="@16864; ShiftKey="+"@16894; ShiftState=0@16920; Tag="187"@16980 |
| BijoyBayanno.myButton | MyButton42 | Name="MyButton42"@16669; Location=Point(420, 55)@16652; Size=Size(30, 30)@16768; TabIndex=257@16785; NormalKey="["@16686; ShiftKey="{"@16716; ShiftState=0@16742; Tag="219"@16802 |
| BijoyBayanno.myButton | MyButton43 | Name="MyButton43"@16491; Location=Point(456, 55)@16474; Size=Size(30, 30)@16590; TabIndex=258@16607; NormalKey="]"@16508; ShiftKey="}"@16538; ShiftState=0@16564; Tag="221"@16624 |
| BijoyBayanno.myButton | MyButton44 | Name="MyButton44"@16313; Location=Point(492, 55)@16296; Size=Size(44, 30)@16412; TabIndex=259@16429; NormalKey="\\\\"@16330; ShiftKey="\|"@16360; ShiftState=0@16386; Tag="220"@16446 |
| BijoyBayanno.myButton | MyButton45 | Name="MyButton45"@16135; Location=Point(399, 91)@16118; Size=Size(30, 30)@16234; TabIndex=260@16251; NormalKey=";"@16152; ShiftKey=":"@16182; ShiftState=0@16208; Tag="186"@16268 |
| BijoyBayanno.myButton | MyButton46 | Name="MyButton46"@15957; Location=Point(435, 91)@15940; Size=Size(30, 30)@16056; TabIndex=261@16073; NormalKey="'"@15974; ShiftKey="\\\""@16004; ShiftState=0@16030; Tag="222"@16090 |
| BijoyBayanno.myButton | MyButton47 | Name="MyButton47"@15779; Location=Point(418, 127)@15762; Size=Size(30, 30)@15878; TabIndex=263@15895; NormalKey="/"@15796; ShiftKey="?"@15826; ShiftState=0@15852; Tag="191"@15912 |
| BijoyBayanno.myButton | MyButton48 | Name="MyButton48"@15602; Location=Point(150, 163)@15585; Size=Size(195, 30)@15700; TabIndex=265@15717; ForeColor=ControlText@15554; NormalKey=""@15619; ShiftKey=null@15645; ShiftState=0@15671; Tag="32"@15734 |
| BijoyBayanno.myButton | MyButton5 | Name="MyButton5"@23234; Location=Point(219, 91)@23217; Size=Size(30, 30)@23333; TabIndex=7@23346; NormalKey="g"@23251; ShiftKey="G"@23281; ShiftState=0@23307; Tag="71"@23363 |
| BijoyBayanno.myButton | MyButton6 | Name="MyButton6"@23060; Location=Point(255, 91)@23043; Size=Size(30, 30)@23159; TabIndex=8@23172; NormalKey="h"@23077; ShiftKey="H"@23107; ShiftState=0@23133; Tag="72"@23189 |
| BijoyBayanno.myButton | MyButton7 | Name="MyButton7"@22885; Location=Point(291, 91)@22868; Size=Size(30, 30)@22984; TabIndex=10@22998; NormalKey="j"@22902; ShiftKey="J"@22932; ShiftState=0@22958; Tag="74"@23015 |
| BijoyBayanno.myButton | MyButton8 | Name="MyButton8"@22710; Location=Point(327, 91)@22693; Size=Size(30, 30)@22809; TabIndex=11@22823; NormalKey="k"@22727; ShiftKey="K"@22757; ShiftState=0@22783; Tag="75"@22840 |
| BijoyBayanno.myButton | MyButton9 | Name="MyButton9"@22535; Location=Point(363, 91)@22518; Size=Size(30, 30)@22634; TabIndex=12@22648; NormalKey="l"@22552; ShiftKey="L"@22582; ShiftState=0@22608; Tag="76"@22665 |
| System.Windows.Forms.TabControl | TabControl1 | Name="TabControl1"@4996; Location=Point(8, 154)@4979; Size=Size(735, 272)@5041; TabIndex=220@5058; SelectedIndex=0@5009 |
| System.Windows.Forms.TabPage | TabPage1 | Name="TabPage1"@5145; Text="Key Mapping"@5230; Location=Point(4, 22)@5128; Size=Size(727, 246)@5200; TabIndex=0@5213; UseVisualStyleBackColor=1@5243; Padding=Padding(3)@5168 |
| System.Windows.Forms.TabPage | TabPage2 | Name="TabPage2"@12599; Text="Conjuncts List"@12684; Location=Point(4, 22)@12582; Size=Size(727, 246)@12654; TabIndex=1@12667; UseVisualStyleBackColor=1@12697; Padding=Padding(3)@12622 |
| System.Windows.Forms.ToolTip | ToolTips | ToolTipIcon=1@15520; ToolTipTitle="Editing Information"@15537 |
| System.Windows.Forms.Button | btnAdd | Name="btnAdd"@14257; Text="&Add"@14313; Location=Point(277, 127)@14240; Size=Size(81, 26)@14283; TabIndex=7@14296; ImeMode=0@14212; UseVisualStyleBackColor=1@14326 |
| System.Windows.Forms.Button | btnCancel | Name="btnCancel"@15434; Text="&Finish Editing"@15494; Location=Point(368, 8)@15417; Size=Size(88, 26)@15460; TabIndex=221@15477; Enabled=0@15377; ImeMode=0@15390; UseVisualStyleBackColor=1@15507 |
| System.Windows.Forms.Button | btnDel | Name="btnDel"@13737; Text="De&lete Selection"@13797; Location=Point(277, 191)@13720; Size=Size(184, 26)@13766; TabIndex=11@13780; ImeMode=0@13689; UseVisualStyleBackColor=1@13810 |
| System.Windows.Forms.Button | btnDown | Name="btnDown"@13871; Text="Move &Down (1)"@13928; Location=Point(364, 159)@13854; Size=Size(97, 26)@13897; TabIndex=10@13911; ImeMode=0@13823; UseVisualStyleBackColor=1@13941 |
| System.Windows.Forms.Button | btnEdit | Name="btnEdit"@4417; Text="&Edit Layout"@4477; Location=Point(273, 8)@4400; Size=Size(88, 26)@4443; TabIndex=216@4460; Enabled=0@4360; ImeMode=0@4373; UseVisualStyleBackColor=1@4490 |
| System.Windows.Forms.Button | btnFont | Name="btnFont"@4690; Text="Display &Font..."@4750; Location=Point(651, 7)@4673; Size=Size(88, 26)@4716; TabIndex=219@4733; ImeMode=0@4646; UseVisualStyleBackColor=1@4763 |
| System.Windows.Forms.Button | btnInsert | Name="btnInsert"@12991; Text="&Insert"@13048; Location=Point(451, 127)@12974; Size=Size(81, 26)@13017; TabIndex=17@13031; ImeMode=0@12946; UseVisualStyleBackColor=1@13061 |
| System.Windows.Forms.Button | btnLShift | Name="btnLShift"@11768; Text="Shift"@11828; Location=Point(6, 127)@11751; Size=Size(82, 30)@11794; TabIndex=253@11811; ImeMode=0@11727; UseVisualStyleBackColor=1@11841; FlatStyle=0@11714 |
| System.Windows.Forms.Button | btnNew | Name="btnNew"@4547; Text="&New Layout"@4607; Location=Point(557, 8)@4530; Size=Size(88, 26)@4573; TabIndex=217@4590; ImeMode=0@4503; UseVisualStyleBackColor=1@4620 |
| System.Windows.Forms.Button | btnRShift | Name="btnRShift"@11340; Text="Shift"@11400; Location=Point(454, 127)@11323; Size=Size(82, 30)@11366; TabIndex=264@11383; ImeMode=0@11295; UseVisualStyleBackColor=1@11413; FlatStyle=0@11282 |
| System.Windows.Forms.Button | btnSave | Name="btnSave"@4833; Text="&Save Layout"@4893; Location=Point(463, 8)@4816; Size=Size(88, 26)@4859; TabIndex=218@4876; Enabled=0@4776; ImeMode=0@4789; UseVisualStyleBackColor=1@4906 |
| System.Windows.Forms.Button | btnUp | Name="btnUp"@14002; Text="Move &Up (1)"@14059; Location=Point(277, 159)@13985; Size=Size(81, 26)@14028; TabIndex=9@14042; ImeMode=0@13954; UseVisualStyleBackColor=1@14072 |
| System.Windows.Forms.Button | btnUpdate | Name="btnUpdate"@14130; Text="&Update"@14186; Location=Point(364, 127)@14113; Size=Size(81, 26)@14156; TabIndex=8@14169; ImeMode=0@14085; UseVisualStyleBackColor=1@14199 |
| System.Windows.Forms.CheckBox | chkAlt | Name="chkAlt"@3125; Text="Alt +"@3182; Location=Point(96, 51)@3108; Size=Size(47, 17)@3151; TabIndex=9@3165; AutoSize=1@3070; ImeMode=0@3083; UseVisualStyleBackColor=1@3195 |
| System.Windows.Forms.CheckBox | chkCtrl | Name="chkCtrl"@2987; Text="Ctrl +"@3044; Location=Point(141, 51)@2970; Size=Size(50, 17)@3013; TabIndex=10@3027; AutoSize=1@2929; ImeMode=0@2942; UseVisualStyleBackColor=1@3057 |
| System.Windows.Forms.CheckBox | chkKey | Name="chkKey"@5314; Text="Trace Keyboard Stroke"@5377; Location=Point(12, 222)@5297; Size=Size(136, 17)@5343; TabIndex=293@5360; AutoSize=1@5256; ImeMode=0@5269; UseVisualStyleBackColor=1@5390 |
| System.Windows.Forms.CheckBox | chkLShift | Name="chkLShift"@7752; Location=Point(16, 135)@7735; Size=Size(15, 14)@7778; TabIndex=290@7795; AutoSize=1@7680; TabStop=0@7808; ImeMode=0@7707; UseVisualStyleBackColor=0@7821 |
| System.Windows.Forms.CheckBox | chkListG | Name="chkListG"@13145; Text="Generator existing entry from list (Recommended)"@13205; Location=Point(279, 104)@13128; Size=Size(256, 17)@13174; TabIndex=16@13188; AutoSize=1@13074; UseVisualStyleBackColor=1@13218 |
| System.Windows.Forms.CheckBox | chkRShift | Name="chkRShift"@7598; Location=Point(464, 135)@7581; Size=Size(15, 14)@7624; TabIndex=291@7641; AutoSize=1@7523; TabStop=0@7654; ImeMode=0@7550; UseVisualStyleBackColor=0@7667 |
| System.Windows.Forms.CheckBox | chkShift | Name="chkShift"@2846; Text="Shift +"@2903; Location=Point(190, 51)@2829; Size=Size(56, 17)@2872; TabIndex=11@2886; AutoSize=1@2788; ImeMode=0@2801; UseVisualStyleBackColor=1@2916 |
| System.Windows.Forms.ComboBox | comKey | Name="comKey"@2735; Location=Point(247, 49)@2718; Size=Size(41, 21)@2761; TabIndex=12@2775; FormattingEnabled=1@2690 |
| System.Windows.Forms.ComboBox | comLayouts | Name="comLayouts"@4177; Location=Point(103, 12)@4160; Size=Size(158, 21)@4206; TabIndex=0@4219; FormattingEnabled=1@4135 |
| System.Windows.Forms.DataGridView | dgJuks | Name="dgJuks"@15085; Location=Point(6, 6)@15055; Size=Size(236, 234)@15195; TabIndex=2@15208 |
| System.Windows.Forms.Label | lblNotFound | Name="lblNotFound"@2394; Text="File Not Found"@2450; Location=Point(7, 27)@2377; Size=Size(76, 13)@2420; TabIndex=2@2433; AutoSize=1@2340; ImeMode=0@2353 |
| System.Windows.Forms.PictureBox | picIco16 | Name="picIco16"@2518; Location=Point(56, 30)@2501; Size=Size(16, 16)@2544; TabIndex=1@2557; TabStop=0@2570; ImeMode=0@2476 |
| System.Windows.Forms.PictureBox | picIco24 | Name="picIco24"@2625; Location=Point(17, 22)@2608; Size=Size(24, 24)@2651; TabIndex=0@2664; TabStop=0@2677; ImeMode=0@2583 |
| System.Windows.Forms.TextBox | txtCom | Name="txtCom"@14498; Location=Point(363, 68)@14481; Size=Size(98, 20)@14524; TabIndex=6@14537 |
| System.Windows.Forms.TextBox | txtComHex | Name="txtComHex"@13519; Location=Point(492, 68)@13502; Size=Size(222, 20)@13548; TabIndex=13@13562 |
| System.Windows.Forms.TextBox | txtCounter | Name="txtCounter"@12863; Text="1"@12920; Location=Point(468, 163)@12846; Size=Size(35, 20)@12889; TabIndex=18@12903 |
| System.Windows.Forms.TextBox | txtIco | Name="txtIco"@3627; Location=Point(96, 75)@3610; Size=Size(192, 20)@3656; TabIndex=3@3669 |
| System.Windows.Forms.TextBox | txtName | Name="txtName"@4080; Location=Point(96, 19)@4063; Size=Size(192, 20)@4109; TabIndex=1@4122 |
| System.Windows.Forms.TextBox | txtSeq | Name="txtSeq"@14852; Location=Point(363, 30)@14835; Size=Size(98, 20)@14878; TabIndex=4@14891 |
| System.Windows.Forms.TextBox | txtSeqHex | Name="txtSeqHex"@13620; Location=Point(493, 30)@13603; Size=Size(221, 20)@13649; TabIndex=12@13663 |

### frmLayoutCreator - event wiring (VB Handles, observed in set_*/constructor IL)

| sender | event | handler | wired in |
| --- | --- | --- | --- |
| frmLayoutCreator | Activated | frmLayoutCreator_Activated  [0x0600016E] | BijoyBayanno.frmLayoutCreator::.ctor |
| frmLayoutCreator | KeyDown | frmLayoutCreator_KeyDown  [0x0600016F] | BijoyBayanno.frmLayoutCreator::.ctor |
| frmLayoutCreator | Load | frmLayoutCreator_Load  [0x06000170] | BijoyBayanno.frmLayoutCreator::.ctor |
| btnAdd | Click | btnAdd_Click  [0x06000186] | BijoyBayanno.frmLayoutCreator::set_btnAdd |
| btnCancel | Click | btnCancel_Click  [0x0600018E] | BijoyBayanno.frmLayoutCreator::set_btnCancel |
| btnDel | Click | btnDel_Click  [0x06000187] | BijoyBayanno.frmLayoutCreator::set_btnDel |
| btnDown | Click | btnDown_Click  [0x06000184] | BijoyBayanno.frmLayoutCreator::set_btnDown |
| btnEdit | Click | btnEdit_Click  [0x06000173] | BijoyBayanno.frmLayoutCreator::set_btnEdit |
| btnFont | Click | btnFont_Click  [0x06000174] | BijoyBayanno.frmLayoutCreator::set_btnFont |
| btnInsert | Click | btnInsert_Click  [0x06000192] | BijoyBayanno.frmLayoutCreator::set_btnInsert |
| btnLShift | Click | btnLShift_Click  [0x0600017A] | BijoyBayanno.frmLayoutCreator::set_btnLShift |
| btnNew | Click | btnNew_Click  [0x06000178] | BijoyBayanno.frmLayoutCreator::set_btnNew |
| btnRShift | Click | btnRShift_Click  [0x0600017B] | BijoyBayanno.frmLayoutCreator::set_btnRShift |
| btnSave | Click | btnSave_Click  [0x06000179] | BijoyBayanno.frmLayoutCreator::set_btnSave |
| btnUp | Click | btnUp_Click  [0x06000183] | BijoyBayanno.frmLayoutCreator::set_btnUp |
| btnUpdate | Click | btnUpdate_Click  [0x06000185] | BijoyBayanno.frmLayoutCreator::set_btnUpdate |
| chkAlt | CheckedChanged | chkAlt_CheckedChanged  [0x06000176] | BijoyBayanno.frmLayoutCreator::set_chkAlt |
| chkCtrl | CheckedChanged | chkCtrl_CheckedChanged  [0x06000177] | BijoyBayanno.frmLayoutCreator::set_chkCtrl |
| chkKey | CheckedChanged | chkKey_CheckedChanged  [0x0600017D] | BijoyBayanno.frmLayoutCreator::set_chkKey |
| chkLShift | CheckedChanged | chkLShift_CheckedChanged  [0x0600017C] | BijoyBayanno.frmLayoutCreator::set_chkLShift |
| chkRShift | Click | chkRShift_Click  [0x0600017E] | BijoyBayanno.frmLayoutCreator::set_chkRShift |
| comLayouts | TextChanged | comLayouts_TextChanged  [0x06000172] | BijoyBayanno.frmLayoutCreator::set_comLayouts |
| comLayouts | MouseClick | comLayouts_MouseClick  [0x06000171] | BijoyBayanno.frmLayoutCreator::set_comLayouts |
| dgJuks | SelectionChanged | dgJuks_SelectionChanged  [0x0600017F] | BijoyBayanno.frmLayoutCreator::set_dgJuks |
| dlgFont | Apply | dlgFont_Apply  [0x06000175] | BijoyBayanno.frmLayoutCreator::set_dlgFont |
| txtCom | TextChanged | txtCom_TextChanged  [0x0600018C] | BijoyBayanno.frmLayoutCreator::set_txtCom |
| txtComHex | TextChanged | txtComHex_TextChanged  [0x0600018A] | BijoyBayanno.frmLayoutCreator::set_txtComHex |
| txtCounter | TextChanged | txtCounter_TextChanged  [0x06000194] | BijoyBayanno.frmLayoutCreator::set_txtCounter |
| txtCounter | MouseClick | txtCounter_MouseClick  [0x06000193] | BijoyBayanno.frmLayoutCreator::set_txtCounter |
| txtIco | TextChanged | txtIco_TextChanged  [0x06000180] | BijoyBayanno.frmLayoutCreator::set_txtIco |
| txtName | TextChanged | txtName_TextChanged  [0x0600018D] | BijoyBayanno.frmLayoutCreator::set_txtName |
| txtSeq | TextChanged | txtSeq_TextChanged  [0x0600018B] | BijoyBayanno.frmLayoutCreator::set_txtSeq |
| txtSeq | KeyUp | txtSeq_KeyUp  [0x06000181] | BijoyBayanno.frmLayoutCreator::set_txtSeq |
| txtSeqHex | TextChanged | txtSeqHex_TextChanged  [0x06000189] | BijoyBayanno.frmLayoutCreator::set_txtSeqHex |
| txtSeqHex | KeyUp | txtSeqHex_KeyUp  [0x06000188] | BijoyBayanno.frmLayoutCreator::set_txtSeqHex |

### frmLayoutCreator - z-order from Controls.Add call order

Listed in Add() call order. Verified on .NET Framework WinForms: index 0 is topmost and BringToFront sets index 0; therefore FIRST added is TOPMOST and last added is bottommost (inferred from this checked behavior):

GroupBox3 (top) -> comKey (top) -> chkShift (top) -> chkCtrl (top) -> chkAlt (top) -> Label6 (top) -> Label5 (top) -> Label4 (top) -> txtIco (top) -> Label3 (top) -> Label2 (top) -> Label1 (top) -> txtName (top) -> lblNotFound (top) -> picIco16 (top) -> picIco24 (top) -> TabPage1 (top) -> TabPage2 (top) -> chkKey (top) -> GroupBox1 (top) -> Button21 (top) -> chkRShift (top) -> chkLShift (top) -> Button30 (top) -> Button29 (top) -> Button28 (top) -> Button27 (top) -> Button26 (top) -> Button23 (top) -> Button24 (top) -> Button25 (top) -> Button20 (top) -> Button22 (top) -> Button17 (top) -> Button18 (top) -> Button19 (top) -> Button16 (top) -> Button15 (top) -> Button14 (top) -> Button11 (top) -> Button13 (top) -> Button12 (top) -> Button10 (top) -> Button9 (top) -> Button8 (top) -> Button7 (top) -> MyButton48 (top) -> btnRShift (top) -> MyButton47 (top) -> Button5 (top) -> MyButton46 (top) -> MyButton45 (top) -> MyButton44 (top) -> MyButton43 (top) -> MyButton42 (top) -> Button4 (top) -> MyButton41 (top) -> MyButton40 (top) -> btnLShift (top) -> Button2 (top) -> MyButton39 (top) -> Button1 (top) -> MyButton29 (top) -> MyButton30 (top) -> MyButton31 (top) -> MyButton32 (top) -> MyButton33 (top) -> MyButton34 (top) -> MyButton35 (top) -> MyButton36 (top) -> MyButton37 (top) -> MyButton38 (top) -> MyButton28 (top) -> MyButton19 (top) -> MyButton20 (top) -> MyButton21 (top) -> MyButton22 (top) -> MyButton23 (top) -> MyButton24 (top) -> MyButton25 (top) -> MyButton26 (top) -> MyButton27 (top) -> MyButton10 (top) -> MyButton11 (top) -> MyButton12 (top) -> MyButton13 (top) -> MyButton14 (top) -> MyButton15 (top) -> MyButton16 (top) -> MyButton17 (top) -> MyButton18 (top) -> MyButton9 (top) -> MyButton8 (top) -> MyButton7 (top) -> MyButton6 (top) -> MyButton5 (top) -> MyButton4 (top) -> MyButton3 (top) -> MyButton2 (top) -> MyButton1 (top) -> Label13 (top) -> txtCounter (top) -> btnInsert (top) -> chkListG (top) -> Label11 (top) -> Label10 (top) -> txtComHex (top) -> txtSeqHex (top) -> btnDel (top) -> btnDown (top) -> btnUp (top) -> btnUpdate (top) -> btnAdd (top) -> Label9 (top) -> txtCom (top) -> Label12 (top) -> Label8 (top) -> txtSeq (top) -> dgJuks (top) -> btnCancel (top) -> TabControl1 (top) -> btnFont (top) -> btnSave (top) -> btnNew (top) -> btnEdit (top) -> Label7 (top) -> comLayouts (top) -> GroupBox2 (bottom)

## Form/type: BijoyBayanno.frmRegistration

- Initializer method: 0x06000227 (InitializeComponent), RVA 0xe1b34, IL bytes 2424, IL SHA-256 af75f696ee54f61e00ae66979396dca1acdb2fc4e37efef50a6654cf265317a8 (ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4).
- Designer resources: BijoyBayanno.frmRegistration.resources, 130664 B, SHA-256 c089d200ba40bb1a4323a415e6b609f280c034aada22757f6cb20f0182c8bac4.
- Backing fields (observed in metadata ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4): _LogoPictureBox [class:109], _UsernameLabel [class:61], _PasswordLabel [class:61], _IDTextBox [class:65], _PasswordTextBox [class:65], _OK [class:69], _Cancel [class:69], _Label1 [class:61], _PictureBox1 [class:109], _PasswordTextBox4 [class:65], _PasswordTextBox3 [class:65], _PasswordTextBox2 [class:65], _PasswordTextBox1 [class:65], MechineID [string], passColl [string], rHide [bool].

### frmRegistration - form-level properties

| property | value | evidence |
| --- | --- | --- |
| AutoScaleDimensions | SizeF(6, 13) | IL@2003 |
| AutoScaleMode | 1 | IL@2011 |
| BackColor | AppWorkspace | IL@2023 |
| ClientSize | Size(364, 248) | IL@2063 |
| FormBorderStyle | 3 | IL@2305 |
| MaximizeBox | 0 | IL@2313 |
| MinimizeBox | 0 | IL@2321 |
| Name | "frmRegistration" | IL@2333 |
| ShowInTaskbar | 0 | IL@2341 |
| SizeGripStyle | 2 | IL@2349 |
| StartPosition | 1 | IL@2357 |
| Text | "Registration Form" | IL@2369 |
| TopMost | 1 | IL@2377 |
| AcceptButton | OK | IL@1976 |
| CancelButton | Cancel | IL@2036 |

### frmRegistration - child controls

| observed/inferred type | control (setter target) | properties (value@IL offset) |
| --- | --- | --- |
| System.Windows.Forms.Button | Cancel | Name="Cancel"@1007; Text="&Cancel"@1063; Location=Point(33, 204)@990; Size=Size(94, 23)@1033; TabIndex=6@1046; DialogResult=2@962 |
| System.Windows.Forms.TextBox | IDTextBox | Name="IDTextBox"@624; Location=Point(32, 63)@607; Size=Size(220, 20)@666; TabIndex=1@679 |
| System.Windows.Forms.Label | Label1 | Name="Label1"@1118; Text="Label1"@1174; Location=Point(92, 47)@1101; Size=Size(39, 13)@1144; TabIndex=6@1157; AutoSize=1@1076 |
| System.Windows.Forms.PictureBox | LogoPictureBox | Name="LogoPictureBox"@266; Location=Point(0, 0)@249; Size=Size(286, 72)@295; TabIndex=0@308; Image=GetObject("LogoPictureBox.Image")@226; TabStop=0@321 |
| System.Windows.Forms.Button | OK | Name="OK"@893; Text="&Activate"@949; Location=Point(242, 204)@876; Size=Size(94, 23)@919; TabIndex=5@932 |
| System.Windows.Forms.Label | PasswordLabel | Name="PasswordLabel"@508; Text="&Activation Code"@568; Location=Point(29, 123)@491; Size=Size(220, 23)@537; TabIndex=10@551; Font=.ctor("Times New Roman", 9, 0, 3, 0)@466 |
| System.Windows.Forms.TextBox | PasswordTextBox | Name="PasswordTextBox"@793; Location=Point(31, 144)@763; Size=Size(61, 20)@819; TabIndex=0@832; Font=.ctor("Times New Roman", 8.25, 0, 3, 0)@735 |
| System.Windows.Forms.TextBox | PasswordTextBox1 | Name="PasswordTextBox1"@1911; Location=Point(92, 144)@1881; Size=Size(61, 20)@1937; TabIndex=1@1950; Font=.ctor("Times New Roman", 8.25, 0, 3, 0)@1853 |
| System.Windows.Forms.TextBox | PasswordTextBox2 | Name="PasswordTextBox2"@1758; Location=Point(153, 144)@1728; Size=Size(61, 20)@1784; TabIndex=2@1797; Font=.ctor("Times New Roman", 8.25, 0, 3, 0)@1697 |
| System.Windows.Forms.TextBox | PasswordTextBox3 | Name="PasswordTextBox3"@1602; Location=Point(214, 144)@1572; Size=Size(61, 20)@1628; TabIndex=3@1641; Font=.ctor("Times New Roman", 8.25, 0, 3, 0)@1541 |
| System.Windows.Forms.TextBox | PasswordTextBox4 | Name="PasswordTextBox4"@1446; Location=Point(275, 144)@1416; Size=Size(61, 20)@1472; TabIndex=4@1485; Font=.ctor("Times New Roman", 8.25, 0, 3, 0)@1385 |
| System.Windows.Forms.PictureBox | PictureBox1 | Name="PictureBox1"@1287; Location=Point(0, 0)@1270; Size=Size(363, 88)@1316; TabIndex=7@1329; BackColor=InactiveCaptionText@1191; Image=GetObject("PictureBox1.Image")@1219; InitialImage=GetObject("PictureBox1.InitialImage")@1247; TabStop=0@1342 |
| System.Windows.Forms.Label | UsernameLabel | Name="UsernameLabel"@363; Text="&Mechine ID"@422; Location=Point(30, 43)@346; Size=Size(220, 23)@392; TabIndex=0@405 |

### frmRegistration - event wiring (VB Handles, observed in set_*/constructor IL)

| sender | event | handler | wired in |
| --- | --- | --- | --- |
| frmRegistration | Activated | frmRegistration_Activated  [0x06000236] | BijoyBayanno.frmRegistration::.ctor |
| frmRegistration | Load | frmRegistration_Load  [0x06000237] | BijoyBayanno.frmRegistration::.ctor |
| Cancel | Click | Cancel_Click  [0x06000235] | BijoyBayanno.frmRegistration::set_Cancel |
| OK | Click | OK_Click  [0x06000234] | BijoyBayanno.frmRegistration::set_OK |
| PasswordLabel | Click | PasswordLabel_Click  [0x06000239] | BijoyBayanno.frmRegistration::set_PasswordLabel |

### frmRegistration - z-order from Controls.Add call order

Listed in Add() call order. Verified on .NET Framework WinForms: index 0 is topmost and BringToFront sets index 0; therefore FIRST added is TOPMOST and last added is bottommost (inferred from this checked behavior):

PasswordTextBox4 (top) -> PasswordTextBox3 (top) -> PasswordTextBox2 (top) -> PasswordTextBox1 (top) -> PictureBox1 (top) -> Label1 (top) -> Cancel (top) -> OK (top) -> PasswordTextBox (top) -> IDTextBox (top) -> PasswordLabel (top) -> UsernameLabel (top) -> LogoPictureBox (bottom)

## Form/type: BijoyBayanno.frmDlg

- Initializer method: 0x06000042 (InitializeComponent), RVA 0xd19dc, IL bytes 1767, IL SHA-256 67ef56493c30d19b9a4f1564f315c1a139e6a3e12dfbaad0e9f467fbb63b2e41 (ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4).
- Designer resources: BijoyBayanno.frmDlg.resources, 180 B, SHA-256 e13ed2c59366d0eea74863fd71a81f0cb977cce1edfde304fc538690a4f6ac89.
- Backing fields (observed in metadata ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4): _TextBox1 [class:65], _OK_Button [class:69], _Cancel_Button [class:69], _TextBox2 [class:65], _Label1 [class:61], _Label2 [class:61], _Label3 [class:61], _btnExpand [class:69], _ToolTip [class:73], _Label4 [class:61], _Label5 [class:61], _TextBox3 [class:65], oStr [string], Options [string], flagChar [bool], flagHex [bool].

### frmDlg - form-level properties

| property | value | evidence |
| --- | --- | --- |
| AutoScaleDimensions | SizeF(6, 13) | IL@1460 |
| AutoScaleMode | 1 | IL@1468 |
| ClientSize | Size(184, 135) | IL@1494 |
| FormBorderStyle | 5 | IL@1700 |
| MaximizeBox | 0 | IL@1708 |
| MinimizeBox | 0 | IL@1716 |
| Name | "frmDlg" | IL@1728 |
| ShowInTaskbar | 0 | IL@1736 |
| StartPosition | 4 | IL@1744 |

### frmDlg - child controls

| observed/inferred type | control (setter target) | properties (value@IL offset) |
| --- | --- | --- |
| System.Windows.Forms.Button | Cancel_Button | Name="Cancel_Button"@437; Text="Cancel"@492; Location=Point(96, 100)@420; Size=Size(60, 23)@462; TabIndex=3@475; DialogResult=2@395 |
| System.Windows.Forms.Label | Label1 | Name="Label1"@646; Text="Value"@701; Location=Point(12, 16)@629; Size=Size(34, 13)@671; TabIndex=5@684; AutoSize=1@604 |
| System.Windows.Forms.Label | Label2 | Name="Label2"@759; Text="Advance Option"@814; Location=Point(214, 16)@742; Size=Size(84, 13)@784; TabIndex=6@797; AutoSize=1@714 |
| System.Windows.Forms.Label | Label3 | Name="Label3"@872; Text="See Manual for details"@927; Location=Point(205, 63)@855; Size=Size(112, 13)@897; TabIndex=7@910; AutoSize=1@827 |
| System.Windows.Forms.Label | Label4 | Name="Label4"@1172; Text="Hex Code"@1228; Location=Point(9, 68)@1155; Size=Size(54, 13)@1197; TabIndex=9@1211; AutoSize=1@1130 |
| System.Windows.Forms.Label | Label5 | Name="Label5"@1283; Text="or"@1339; Location=Point(104, 43)@1266; Size=Size(16, 13)@1308; TabIndex=10@1322; AutoSize=1@1241 |
| System.Windows.Forms.Button | OK_Button | Name="OK_Button"@327; Text="OK"@382; Location=Point(30, 100)@310; Size=Size(60, 23)@352; TabIndex=2@365 |
| System.Windows.Forms.TextBox | TextBox1 | Name="TextBox1"@234; Location=Point(69, 8)@217; Size=Size(87, 30)@259; TabIndex=1@272; Font=.ctor("Vrinda", 12, 0, 3, 0)@193 |
| System.Windows.Forms.TextBox | TextBox2 | Name="TextBox2"@537; Location=Point(193, 32)@520; Size=Size(140, 20)@565; TabIndex=4@578 |
| System.Windows.Forms.TextBox | TextBox3 | Name="TextBox3"@1381; Location=Point(69, 65)@1364; Size=Size(87, 20)@1406; TabIndex=11@1420 |
| System.Windows.Forms.ToolTip | ToolTip | AutoPopDelay=5000@1056; InitialDelay=500@1073; ReshowDelay=100@1087; ToolTipIcon=1@1100; ToolTipTitle="Advance Option"@1117 |
| System.Windows.Forms.Button | btnExpand | Name="btnExpand"@971; Text=">"@1026; Location=Point(164, 8)@954; Size=Size(15, 77)@996; TabIndex=8@1009; UseVisualStyleBackColor=1@1039 |

### frmDlg - event wiring (VB Handles, observed in set_*/constructor IL)

| sender | event | handler | wired in |
| --- | --- | --- | --- |
| frmDlg | Load | frmDlg_Load  [0x0600005E] | BijoyBayanno.frmDlg::.ctor |
| btnExpand | Click | btnExpand_Click  [0x0600005D] | BijoyBayanno.frmDlg::set_btnExpand |
| Cancel_Button | Click | Cancel_Button_Click  [0x0600005C] | BijoyBayanno.frmDlg::set_Cancel_Button |
| OK_Button | Click | OK_Button_Click  [0x0600005B] | BijoyBayanno.frmDlg::set_OK_Button |
| TextBox1 | TextChanged | TextBox1_TextChanged  [0x0600005F] | BijoyBayanno.frmDlg::set_TextBox1 |
| TextBox3 | TextChanged | TextBox3_TextChanged  [0x06000060] | BijoyBayanno.frmDlg::set_TextBox3 |

### frmDlg - z-order from Controls.Add call order

Listed in Add() call order. Verified on .NET Framework WinForms: index 0 is topmost and BringToFront sets index 0; therefore FIRST added is TOPMOST and last added is bottommost (inferred from this checked behavior):

TextBox3 (top) -> Label5 (top) -> Label4 (top) -> btnExpand (top) -> Label3 (top) -> Label2 (top) -> Label1 (top) -> TextBox2 (top) -> Cancel_Button (top) -> OK_Button (top) -> TextBox1 (bottom)

## Form/type: BijoyBayanno.frmDictionary

- Initializer method: 0x06000039 (InitializeComponent), RVA 0xd15f8, IL bytes 521, IL SHA-256 0ab887323f217bfb2ba1d74d4bceea09c32ba3edc8309259af22b332508134bb (ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4).
- Designer resources: BijoyBayanno.frmDictionary.resources, 180 B, SHA-256 e13ed2c59366d0eea74863fd71a81f0cb977cce1edfde304fc538690a4f6ac89.
- Backing fields (observed in metadata ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4): _lblEnglish [class:61], _Label1 [class:61].

### frmDictionary - form-level properties

| property | value | evidence |
| --- | --- | --- |
| AutoScaleDimensions | SizeF(6, 13) | IL@386 |
| AutoScaleMode | 1 | IL@394 |
| BackgroundImage | Bar | IL@406 |
| ClientSize | Size(159, 64) | IL@430 |
| FormBorderStyle | 0 | IL@474 |
| Name | "frmDictionary" | IL@486 |
| Text | "frmDictionary" | IL@498 |

### frmDictionary - child controls

| observed/inferred type | control (setter target) | properties (value@IL offset) |
| --- | --- | --- |
| System.Windows.Forms.Label | Label1 | Name="Label1"@303; Text="evsjv"@359; Location=Point(11, 37)@286; Size=Size(42, 23)@329; TabIndex=1@342; Font=.ctor("SutonnyMJ", 14.25, 0, 3, 0)@244; BackColor=Transparent@214; ForeColor=HighlightText@261; AutoSize=1@197 |
| System.Windows.Forms.Label | lblEnglish | Name="lblEnglish"@128; Text="English"@184; Location=Point(12, 9)@111; Size=Size(49, 18)@154; TabIndex=0@167; Font=.ctor("Trebuchet MS", 9.75, 0, 3, 0)@86; BackColor=Transparent@56; AutoSize=1@39 |

### frmDictionary - event wiring (VB Handles, observed in set_*/constructor IL)

_none recovered_

### frmDictionary - z-order from Controls.Add call order

Listed in Add() call order. Verified on .NET Framework WinForms: index 0 is topmost and BringToFront sets index 0; therefore FIRST added is TOPMOST and last added is bottommost (inferred from this checked behavior):

Label1 (top) -> lblEnglish (bottom)

## Form/type: BijoyBayanno.myButton

- Initializer method: 0x0600027d (InitializeComponent), RVA 0xe3030, IL bytes 232, IL SHA-256 81d5db0f1e7cdc54cc23efac281420912347cc3e9520d7a9b67f0493b8b2bc1a (ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4).
- Designer resources: BijoyBayanno.myButton.resources, 180 B, SHA-256 e13ed2c59366d0eea74863fd71a81f0cb977cce1edfde304fc538690a4f6ac89.
- Backing fields (observed in metadata ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4): _mButton [class:69], nKey [string], nKeyOption [string], sKey [string], sKeyOption [string], kState [bool].

### myButton - form-level properties

| property | value | evidence |
| --- | --- | --- |
| AutoScaleDimensions | SizeF(6, 13) | IL@158 |
| AutoScaleMode | 1 | IL@166 |
| Name | "myButton" | IL@196 |

### myButton - child controls

| observed/inferred type | control (setter target) | properties (value@IL offset) |
| --- | --- | --- |
| System.Windows.Forms.Button | mButton | Name="mButton"@80; Location=Point(0, 0)@63; Size=Size(35, 35)@105; TabIndex=2@118; Dock=5@27; UseVisualStyleBackColor=1@131; FlatStyle=0@40 |

### myButton - event wiring (VB Handles, observed in set_*/constructor IL)

| sender | event | handler | wired in |
| --- | --- | --- | --- |
| mButton | Click | mButton_Click  [0x0600028A] | BijoyBayanno.myButton::set_mButton |
| mButton | KeyPress | mButton_KeyPress  [0x0600028B] | BijoyBayanno.myButton::set_mButton |

### myButton - z-order from Controls.Add call order

Listed in Add() call order. Verified on .NET Framework WinForms: index 0 is topmost and BringToFront sets index 0; therefore FIRST added is TOPMOST and last added is bottommost (inferred from this checked behavior):

mButton (bottom)

## Runtime-only UI mutations (observed in handlers, not in designer)

| form/method | IL constant(s) | effect (inferred from called setter) |
| --- | --- | --- |
| frmMain::frmMain_Load | ToolTip strings: Keyboard Layout Editor..., Options..., Goto SysTray, Exit BijoyBayanno | SetToolTip on btnLEditor/btnOptions/btnMinimize/btnClose |
| frmMain::frmMain_Load | English, index 0 | adds English to comLayouts.Items and selects index 0; inserts ToolStripSeparator + English ToolStripMenuItem at NotifyMenu.Items index 0 with Main16 icon |
| frmMain::frmMain_Load | Top=0, Height=26 | set_Top/set_Height on main window (topbar mode) |
| frmMain::FadeTimer_Tick | Opacity steps of 0.01; 1.0 and 0.0 endpoints; -2 sentinel | fade animation; timer interval 10 ms from designer |
| frmSplash::FadeTimer_Tick | Opacity step 0.01; 10000 ms persistence; 100 ms constant | splash fade-in/out; timer interval 10 ms |
| frmDlg::frmDlg_Load | Width=350 if TextBox2 has text else 190; btnExpand.Text > or <; tooltips Click here for (hide) Advance Option | expands/collapses dialog at runtime |
| frmOptions::frmSettings_Load | registry values; comKey.Text=F; length 12 | check boxes/radio buttons and shortcut combo populated from HKCU |

## Reproduce / verify

node _tools/dump-dotnet-resources.js ; compile+run _tools/ResDump.cs ; node _tools/il-disasm.js ; node _tools/il-parse-ui.js ; node _tools/il-events.js ; node _tools/ui-extra.js ; node _tools/write-ui-spec.js

All extracted bytes are under _assets/raw/; no original file was modified.
