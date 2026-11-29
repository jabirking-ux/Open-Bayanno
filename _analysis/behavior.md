# Behavior / logic specification - Bijoy Bayanno (BijoyBayanno.exe)

Target: BijoyBayanno.exe, VB.NET WinForms, .NET Framework 4.5, assembly version 1.0.0.2, SHA-256 30fa4653077c24537ba499bd8cdbce07a6482d4441f1b74af54186bd26f58060, MVID 7184203e-31e2-49dd-9c2e-814b3d46cb49, PE32 / IL-only / requires-32-bit, no strong name. The executable was never run. All statements below are derived from static evidence only.

## Evidence IDs used in this document

| ID | Source | What it proves |
|---|---|---|
| EV-MD | _rea/managed-members.json (evidence_id ev_50fede1c...) | Type/field/method/member-ref inventory, signatures, IL anchors, call edges, field accesses, user-string tokens |
| EV-ART | _rea/managed-artifact.json (evidence_id ev_2f1f2988...) | Assembly identity, 8 references, 9 embedded resources, metadata table counts, custom attributes |
| EV-PERES | _rea/pe-resources.json (evidence_id ev_ca7315c7...) | PE icon groups / icon sizes / hashes |
| EV-PINV | REA CLI inspect-managed-native-boundaries (evidence_id ev_81b96a77...) | 14 P/Invoke declarations, DLL names, imported names |
| EV-IL | Derived: CIL decoded from file bytes at each method body file_offset (header skipped: +1 tiny / +12 fat, confirmed by matching the recorded il_sha256 for all 644 decodable bodies; all 14,073 REA IL anchors match decoded opcodes) | Exact constants, branch structure, call order within a method |
| EV-US | Derived: #US heap decoded directly as UTF-16LE for all 528 string tokens (3 REA values were mojibake: see section 11) | Exact string literals |
| EV-CONST | Derived: Constant metadata table parsed (41 rows) | Exact values of literal fields / Win32 constants |

Critical static limit: EV-IL proves what a method contains, not the order in which forms/events fire, actual wall-clock timing, or OS scheduler behavior. Timings are computed from constants and framework defaults, not measured. Items labelled Inferred are reasoning, not observed runtime behavior.

---

## 1. Assembly shape, resources, UI inventory

- Assembly BijoyBayanno, v1.0.0.2, culture-neutral, IL-only, 32-bit required, CLR entry point 0x06000003 (My.MyApplication.Main). References: mscorlib 4.0, Microsoft.VisualBasic 10.0, System.Windows.Forms 4.0, System 4.0, System.Drawing 4.0, System.Xml 4.0, Microsoft.VisualBasic.Compatibility 10.0, System.Management 4.0. [EV-ART]
- 9 embedded managed resources: frmOptions (3,116 B), Resources (320,549 B), frmLayoutCreator (18,508 B), myButton (180 B), frmRegistration (130,664 B), frmDlg (180 B), frmDictionary (180 B), frmMain (300,431 B), frmSplash (64,127 B). [EV-ART]
- PE resources: icon group RT_GROUP_ICON/32512 references 5 images: 128x128, 96x96, 64x64, 48x48, 32x32, all 32 bpp, RT_ICON ids 2-6; also RT_MANIFEST/1. [EV-PERES]
- Resource accessor BijoyBayanno.My.Resources.Resources exposes icons/bitmaps: BanN, Bar, Capture, Close, Close2, Close3, DragBar, kb, Main, Main16, Minimize, show, SysTray, tools, TopBar, Win, XKey plus ResourceManager/Culture. [EV-MD]
- Forms: frmRegistration ("Registration Form"), frmSplash ("Splash"), frmMain ("Bijoy Bayanno :D" / "Bijoy Bayanno"), frmOptions ("Options"), frmLayoutCreator ("Keyboard Layout Editor 1.0.1"), frmDlg ("Enter Value" at runtime), frmDictionary ("frmDictionary", labels "English" / "evsjv" in fonts Trebuchet MS / SutonnyMJ). [EV-MD, EV-US]

---

## 2. Startup, splash, main form, tray

### 2.1 Application bootstrap (observed IL)
- My.MyApplication..ctor(): WindowsFormsApplicationBase::.ctor(0); sets IsSingleInstance = true, EnableVisualStyles = true, SaveMySettingsOnExit = true, ShutdownStyle = 0. [EV-IL]
- My.MyApplication.Main(string[]): Application.SetCompatibleTextRenderingDefault(MyApplication.UseCompatibleTextRendering), then My.Project.Application.Run(args). OnCreateMainForm() sets MainForm = My.Forms.frmRegistration. Therefore the registration form is the first form, not the splash. [EV-IL]
- My.MySettings defines no app-specific settings properties (only defaultInstance, addedHandler, addedHandlerLockObject); AutoSaveSettings calls ApplicationSettingsBase.Save() only when SaveMySettingsOnExit is true. [EV-MD, EV-IL]

### 2.2 Registration gate to splash (observed IL)
- frmRegistration..ctor() wires Activated and Load, initializes rHide = false. [EV-IL]
- frmRegistration_Load(object, EventArgs):
  1. Opacity = 0 (designer also stores form opacity 0).
  2. Creates new System.Management.ManagementClass("Win32_PhysicalMedia") and stores it in a local that is never read again (the only use of System.Management in the assembly). [EV-IL, EV-MD]
  3. Reads registry HKEY_CURRENT_USER\SOFTWARE\BijoyBayanno\Options / Password (default "").
  4. Sets static myFunctions.Password = "MJ52GT22R88TS93FBB15" (hard-coded activation code).
  5. If stored password equals that literal: My.Forms.frmSplash.Show(), rHide = true; frmRegistration_Activated then calls Hide() whenever rHide is true. Otherwise (not equal) Opacity = 1, so registration UI remains visible. [EV-IL, EV-US]
- frmRegistration.OK_Click:
  - Re-sets myFunctions.Password to the same literal.
  - Concatenates 5 text boxes: PasswordTextBox, PasswordTextBox1..PasswordTextBox4 into passColl.
  - Valid condition: PasswordTextBox.Text.Length > 2 AND passColl.ToUpper() == myFunctions.Password (case-insensitive on typed input).
  - On success: writes registry Password, shows frmSplash, hides registration. On failure: Interaction.MsgBox("Wrong Password", 16, Nothing) - style 16 = MsgBoxStyle.Critical. [EV-IL, EV-US]
- frmRegistration.Cancel_Click simply Close(); frmRegistration.Compress(string, int) (pair-wise ChrW(sum of two chars) compression) and field MechineID have no callers (dead code). [EV-MD call graph, EV-IL]

### 2.3 Splash timing (exact constants)
frmSplash has one System.Windows.Forms.Timer FadeTimer, interval 10 ms, enabled in InitializeComponent; its Tick is frmSplash.FadeTimer_Tick(object, EventArgs). Designer sets Opacity = 0, ShowInTaskbar = false, StartPosition = 1, text "Splash". Field i starts at 0. [EV-IL, EV-US]

FadeTimer_Tick per tick, in this order:
1. If Opacity < 1.0 then Opacity += 0.01 (VB On Error fallback sets Opacity = 1).
2. Else if i < 10000 then i += 100.
3. Else FadeTimer.Enabled = false, then:
   - modKeyboard.defLayout = CInt(Registry.GetValue("HKEY_CURRENT_USER\SOFTWARE\BijoyBayanno\Options", "DefaultLayout", Nothing))
   - frmMain.Left = CInt(Registry.GetValue(..., "Position", 250)) - note default 250 for this read
   - frmMain.CheckHandle.Enabled = CBool(Registry.GetValue(..., "LAM", false))
   - myFunctions.TrayMode = CBool(Registry.GetValue(..., "TrayMode", false))
   - modKeyboard.AM = CInt(Registry.GetValue(..., "ApplicationMode", 1))
   - Mode dispatch: AM == 3 sets NotifyIcon.Visible = true, frmMain.Opacity = 0, frmMain.Visible = false; AM == 2 sets Opacity = 1, Visible = true; otherwise if TrayMode then tray/hidden, else Opacity = 1 / Visible = true, then AM = 1.
   - Finally My.Forms.frmMain.Show(). [EV-IL]

Computed (not measured): fade-in = 100 ticks x 10 ms = about 1000 ms; hold = 100 ticks x 10 ms = about 1000 ms; splash-to-main about 2000 ms after the first tick. [EV-IL + inference]

### 2.4 Main form load and tray (observed IL)
frmMain..ctor wires: NotifyIcon.MouseClick, NotifyIcon.MouseDoubleClick, NotifyMenu.ItemClicked, context-item Click handlers, FadeTimer.Tick, picture/button Click, MouseHover, MouseLeave, MouseDown, comLayouts.SelectedIndexChanged, CheckHandle.Tick. [EV-IL]

frmMain_Load(object, EventArgs):
- Tooltips: btnLEditor -> "Keyboard Layout Editor...", btnOptions -> "Options...", btnMinimize -> "Goto SysTray", btnClose -> "Exit BijoyBayanno".
- Writes registry: ApplicationMode = modKeyboard.AM, Password = myFunctions.Password, TrayMode = myFunctions.TrayMode, DefaultLayout = modKeyboard.defLayout, Position = frmMain.Left, LAM = frmMain.CheckHandle.Enabled (all wrapped in VB On Error swallow).
- frmSplash.Hide(); adds "English" to comLayouts, selects index 0; inserts a ToolStripSeparator and a checked ToolStripMenuItem "English" (image Resources.Main16, Tag = 1) at the top of NotifyMenu.
- modFindLayouts.Find(); sets Top = 0, Height = 26; modKeyboard.HookKeyboard(); Focus(). [EV-IL, EV-US]

Tray/context behavior:
- NotifyIcon_MouseClick reacts only to MouseButtons.Middle (value 1048576): if current layout index is 0 it selects defLayout and calls mHandleInfo.AddInfo(GetForegroundWindow(), Layout(defLayout)); otherwise selects index 0. NotifyIcon_MouseDoubleClick is empty. [EV-IL]
- NotifyMenu_ItemClicked sets comLayouts.SelectedIndex = CInt(clickedItem.Tag) - 1 when Tag is non-null. [EV-IL]
- ShowToolStripMenuItem_Click: Visible = true, FadeStatus = false, FadeTimer.Enabled = true, myFunctions.TrayMode = false, Focus(). [EV-IL]
- btnMinimize_Click: sets FadeStatus = true, starts FadeTimer, sets TrayMode = true. btnClose_Click: starts same fade-out, spins Application.DoEvents() while FadeTimer.Enabled, then ExitToolStripMenuItem.PerformClick(). [EV-IL]
- ExitToolStripMenuItem_Click: NotifyIcon.Dispose(), modKeyboard.UnhookKeyboard(), Close(), Dispose(), ProjectData.EndApp(). [EV-IL]
- frmMain_FormClosing re-writes all six registry values listed above. It does not unhook the keyboard. [EV-IL]
- btnOptions_Click is effectively empty (only VB error-handling scaffolding); OptionToolStripMenuItem_Click / LayoutEditorToolStripMenuItem_Click have no incoming event wiring in metadata (dead handlers), while btnLEditor_Click is wired and shows frmLayoutCreator. [EV-IL, EV-MD call edges]
- btnDrag_MouseDown -> myFunctions.Drag(this) -> ReleaseCapture(); SendMessage(handle, 161 WM_NCLBUTTONDOWN, 2 HTCAPTION, 0); Top = 0. [EV-IL, EV-CONST]

### 2.5 Main fade + foreground-watch timers
- frmMain.FadeTimer interval 10 ms (literal ldc.i4.s 10 in InitializeComponent). FadeTimer_Tick: if FadeStatus == true, while Opacity > 0 do Opacity -= 0.01; when 0 disable timer, Visible = false, NotifyIcon.Visible = true. Else while Opacity < 1 do Opacity += 0.01; when 1 disable timer, NotifyIcon.Visible = false. About 100 ticks = about 1000 ms per full fade. [EV-IL, inference]
- frmMain.CheckHandle timer: created in InitializeComponent and wired to CheckHandle_Tick, but no set_Interval call exists in any IL body, so interval is the WinForms default (100 ms) by inference, not an observed constant. CheckHandle_Tick reads GetForegroundWindow(); if it differs from lastHandle, sets comLayouts.SelectedIndex = mHandleInfo.FindInfo(handle).ID + 1 (on error falls back to index 0), then updates lastHandle. [EV-IL, EV-MD]
- mHandleInfo: ArrayList layInfo of clsHandleInfo{Handle:int, Status:clsLayouts}; AddInfo(long, clsLayouts) removes duplicates, appends, and prunes entries whose IsWindow(handle) == 0; FindInfo(long) returns clsLayouts or null; RemoveInfo(long) removes one; IsWindow(int) is a P/Invoke to user32. [EV-IL, EV-PINV]

---

## 3. Layout discovery, XML schema, per-layout persistence

- modFindLayouts.Find() -> bool: base = myFunctions.VerifyPath(My.Application.Info.DirectoryPath) (appends backslash if absent) then "Layouts". If DirectoryExists false, MsgBox("'Layouts' folder not found", 16, Nothing) + ProjectData.EndApp(); if GetFiles(dir, SearchOption.SearchAllSubDirectories, "*.xml") is empty, MsgBox("No file found under 'Layouts' folder", 16, Nothing) + EndApp(). [EV-IL, EV-US]
- LayoutNumber = files.Count + 1; Layout = new clsLayouts[LayoutNumber - 1] (index 0 = "English").
- For each XML file: new clsLayouts -> Init(path) -> Path = path; adds Name to frmMain.comLayouts; creates ToolStripMenuItem with text Name, image from <appdir>Icons\<IconName>.ico loaded as new Icon(..., 16, 16) then ToBitmap() (errors swallowed), ID = i, Tag = i + 2, inserted at tray menu position 0. [EV-IL]
- clsLayouts fields: Name:string, IconName:string, ID:int, Key:Dictionary<int,ArrayList>, Juk:Dictionary<string,string>, Shortcut:LayoutShortcut{Alt,Ctrl,Shift:bool; KeyCode:int}, Path:string. [EV-MD]
- clsLayouts.Init(string) / Update() read XML with XmlReaderSettings{CheckCharacters=true, CloseInput=true}. Structure (exact element/attribute names): KeyLayout -> Name, Shortcut(Alt, Ctrl, Shift, KeyCode), IconName, Keys -> repeated Key KeyCode="int" Normal_Option="..." Shift_Option="..." with child elements Normal and Shift, Juks -> repeated Juk with Seq and Out. Key[code] ArrayList is built as [Normal, Shift, Normal_Option, Shift_Option] (Add option strings, then Insert at 0/1). Update() clears both dictionaries first. [EV-IL, EV-US]
- Shortcut override quirk (observed): Init checks registry boolean HKEY_CURRENT_USER\SOFTWARE\BijoyBayanno\Options\<Name>KeyCode before overriding all four shortcut fields; Update checks <Name>Alt instead and then reads <Name>Alt/Ctrl/Shift/KeyCode. [EV-IL]
- frmLayoutCreator.SaveLayout(string) writes same XML with XmlWriterSettings{CheckCharacters=true, CloseOutput=true, Indent=true}, comments "Start of Layout", "Creator Designed by Rifat", "End of Layout"; shortcut collision message is "Alt + " / "Ctrl + " / "Shift + " + key + " is already assigned to " + name + " Layout\r\nPlease, Change this Shortcut Key." (style 16). [EV-IL, EV-US]
- frmLayoutCreator.SaveAndLoad() -> bool: requires non-empty txtName else MsgBox("You must type a Layout Name", 64, Nothing); for a new layout path is VerifyPath(DirectoryPath) + "Layouts\" + Format(comLayouts.Items.Count + 1, "00") + " " + txtName.Text + ".xml"; after save updates Layout[], tray menu (Tag = ID + 2), both combo boxes, and calls Init. [EV-IL, EV-US]
- Icons are external files <appdir>Icons\<IconName>.ico (16x16 tray, 24x24 picIco); on failure fallback is Resources.BanN / Resources.Main. [EV-IL]

---

## 4. Keyboard hook, key interception, output injection

### 4.1 Hook installation
- modKeyboard.HookKeyboard() -> void: callback = new KeyboardHookDelegate(KeyboardCallback); SetWindowsHookEx(13 WH_KEYBOARD_LL, callback, Marshal.GetHINSTANCE(Assembly.GetExecutingAssembly().GetModules()[0]).ToInt32(), 0); result stored in KeyboardHandle; then CheckHooked(). [EV-IL, EV-CONST]
- CheckHooked() writes debug strings "Keyboard hooked" / ("Keyboard hook failed: " + Err.LastDllError) via Debug.WriteLine; Hooked() -> object is KeyboardHandle <> 0; UnhookKeyboard() calls UnhookWindowsHookEx only when hooked. [EV-IL, EV-US]
- P/Invokes: SetWindowsHookExA, UnhookWindowsHookEx, CallNextHookEx, GetForegroundWindow, GetAsyncKeyState (declared, no call sites), keybd_event (declared, no call sites), SendMessage, IsWindow, NativeMethods.SendInput. No SendKeys, clipboard API, or WM_SETTEXT call appears in metadata/call graph (WM_SETTEXT constant exists but unused). [EV-MD, EV-IL]

### 4.2 Low-level callback (observed IL)
modKeyboard.KeyboardCallback(int nCode, int wParam, ref KBDLLHOOKSTRUCT lParam) -> int:
- If nCode == 0 AND wParam == 256 (WM_KEYDOWN) AND Pass == false, calls IsHooked(ref lParam); if it returns true the callback returns 1 (swallows the keystroke).
- Otherwise CallNextHookEx(KeyboardHandle, nCode, wParam, lParam).
- Debug string "Calling IsHooked". [EV-IL, EV-US, EV-CONST]

### 4.3 Conversion pipeline inside modKeyboard.IsHooked(ref KBDLLHOOKSTRUCT) -> bool
1. Shortcut scan (loop from LayoutNumber - 2 down to 0): compares My.Computer.Keyboard.CtrlKeyDown/AltKeyDown/ShiftKeyDown with layout Shortcut flags and lParam.vkCode == Shortcut.KeyCode. On match, if current combo index equals ID + 1, records defLayout = SelectedIndex, removes current window handle mapping and selects index 0; otherwise selects ID + 1, adds mHandleInfo.AddInfo(GetForegroundWindow(), layout), sets Que = 20 repetitions of U+2660 (SPADE SUIT), returns true (swallowed). [EV-IL, EV-US]
2. No-modifier guard: requires !CtrlKeyDown AND !AltKeyDown AND curLayout != -1, where curLayout = comLayouts.SelectedIndex - 1. Otherwise returns false. [EV-IL]
3. Special physical keys (queued, not mapped): vkCode == 8 (backspace) -> ReQue("♠"); vkCode == 13 -> ReQue(CRLF); vkCode == 32 when layout has no key 32 -> ReQue(" "). [EV-IL, EV-US, EV-CONST]
4. Shift branch: if ShiftKeyDown and vk has mapping, take Key[vk][3] (Shift_Option); non-shift takes Key[vk][2] (Normal_Option), with Key[vk][0/1] (normal/shift literal) used in the MoveL cursor-motion path. Mapping tokens: "DeInc" (decrement delay counter / inject backspace via DoKeyBoardA(0/2, 8) = VK_BACK), "MoveL" (inject VK_LEFT/VK_RIGHT via DoKeyBoardA(0/2, 37/39)), "Delay" (queue one output char and set delayTimer = 5), "Xtra" (queue U+200C ZERO WIDTH NON-JOINER). [EV-IL, EV-US]
5. Delay state machine (fields delayKey:bool, delayTimer:int, delayOut:string, lastDelayOut:string): counters 3/4/5 control when queued output is emitted; when the Juk output contains U+200C the code executes Thread.Sleep(10) per iteration before injecting backspaces. delayTimer decrements by 1 per handled key when > 0. [EV-IL]
6. Juk (sequence) lookup: examines last 5 chars of Que (Strings.Right(Que, 5)) and walks back toward 2 chars if the match contains U+200C, looking up Juk(sequence) -> output; output sent via SendKey and re-queued via ReQue. [EV-IL]
7. Returns true only if a key was handled/swallowed, otherwise false. [EV-IL]

### 4.4 Output injection and queue (observed IL)
- ReQue(string) -> bool: Que = Que + s; Que = Strings.Right(Que, 20); returns an uninitialized local, effectively false; callers ignore the value. [EV-IL]
- SendKey(string) -> void: for each 1-based VB Mid char, SendKeyByte(CShort(AscW(ch))). [EV-IL]
- SendKeyByte(short) -> void: Pass = true, DoKeyBoard(KEYEVENTF_UNICODE=4, code), DoKeyBoard(KEYEVENTF_KEYUP=2, code), Pass = false. Pass prevents the callback re-processing injected keys. [EV-IL, EV-CONST]
- DoKeyBoard(KEYEVENTF, int) / DoKeyBoardA(KEYEVENTF, short): build INPUT{dwType=1 (KEYBOARD), ki=KEYBDINPUT{wVk or wScan, time=0, dwFlags=arg, dwExtraInfo=IntPtr.Zero}}, call NativeMethods.SendInput(1, ref input, Marshal.SizeOf(typeof(INPUT))); on 0 return, Debug.WriteLine(Marshal.GetLastWin32Error()). [EV-IL, EV-PINV]
- Constant values recovered: KEYEVENTF_EXTENDEDKEY=1, KEYEVENTF_KEYUP=2, KEYEVENTF_UNICODE=4, KEYEVENTF_SCANCODE=8, WH_KEYBOARD_LL=13, HC_ACTION=0, LLKHF_EXTENDED=1, LLKHF_INJECTED=16, LLKHF_ALTDOWN=32, LLKHF_UP=128, WM_KEYDOWN=256, WM_KEYUP=257, VK_TAB=9, VK_CONTROL=17, VK_ESCAPE=27, VK_DELETE=46, WM_SETTEXT=12, WM_NCLBUTTONDOWN=161, HTCAPTION=2, GWL_STYLE=-16, ES_UPPERCASE=8, ES_NUMBER=8192; MOUSEEVENTF and InputType constants listed in the inventory. [EV-CONST]
- Unicode/ANSI note: output is injected as Unicode (AscW + KEYEVENTF_UNICODE). The only encoding switch visible is the layout editor dialog Unicode-text / comma-separated-hex view (section 7), plus ANSI font strings "SutonnyMJ"/"evsjv" in frmDictionary. No global Unicode/ANSI toggle string or call was found. Inference: *_Option columns are likely alternate/ANSI candidates, but metadata does not name such a mode. [EV-MD, EV-IL]

---

## 5. Options, configuration, paths

All configuration is registry-based (Microsoft.VisualBasic.Devices.ServerComputer.Registry / RegistryProxy), not files, except Layouts\*.xml and Icons\*.ico files. [EV-ART, EV-IL]

| Key (under HKEY_CURRENT_USER\SOFTWARE\BijoyBayanno) | Value name | Type / values | Read in | Written in |
|---|---|---|---|---|
| ...\Options | ApplicationMode | int; 1=Automatic, 2=Top Bar, 3=System Tray | frmSplash.FadeTimer_Tick (default 1) | frmMain_Load, frmMain_FormClosing |
| ...\Options | TrayMode | bool | frmSplash.FadeTimer_Tick (default false) | frmMain_Load, frmMain_FormClosing, tray handlers |
| ...\Options | DefaultLayout | int | frmSplash.FadeTimer_Tick (no default passed) | frmMain_Load, frmMain_FormClosing |
| ...\Options | Position | int (left edge) | frmSplash.FadeTimer_Tick (default 250) | frmMain_Load, frmMain_FormClosing |
| ...\Options | LAM | bool; enables CheckHandle | frmSplash.FadeTimer_Tick (default false) | frmMain_Load, frmMain_FormClosing, frmOptions.OK_Button_Click |
| ...\Options | Password | string activation code | frmRegistration_Load | frmRegistration.OK_Click, frmMain_Load / FormClosing |
| ...\Options\<LayoutName> | Alt, Ctrl, Shift, KeyCode | bool/bool/bool/int shortcut override | clsLayouts.Init (gated by ...KeyCode), clsLayouts.Update (gated by ...Alt) | frmOptions.OK_Button_Click |
| HKEY_CURRENT_USER\SOFTWARE\Microsoft\Windows\CurrentVersion\Run | BijoyBayanno | string path or "" | frmOptions.frmSettings_Load | frmOptions.OK_Button_Click |

Filesystem paths (anchored at My.Application.Info.DirectoryPath through myFunctions.VerifyPath): <appdir>\Layouts\*.xml, <appdir>\Icons\<IconName>.ico. [EV-IL, EV-US]

frmOptions.frmSettings_Load: rWindow.Checked = frmMain.CheckHandle.Enabled; rAM2.Checked = (AM == 2); rAM3.Checked = (AM == 3); chkStart.Checked = (Run\BijoyBayanno <> ""); copies layout names from frmMain.comLayouts (skipping index 0), fills comKey with F1..F12; calls SetControlStyle(comKey, ES_UPPERCASE=8). [EV-IL]

frmOptions.OK_Button_Click: CheckHandle.Enabled = rWindow.Checked; AM = 1/2/3 from rAM1/rAM2/else; Run registry write as above; if chkAlt.Enabled updates WorkLay.Shortcut from chkAlt/chkCtrl/chkShift and comKey.Text (AscW for normal char, DefineKey for F1..F12 -> 112..123), checks all layouts for shortcut collisions, then writes the four per-layout registry values. [EV-IL]
chkAlt_CheckedChanged / chkCtrl_CheckedChanged rebuild comKey: if any modifier checked, ASCII 48..57 and 65..90; if Ctrl && Shift (Alt unchecked), F1..F12; else unchanged. [EV-IL]
comLayouts_SelectedIndexChanged selects WorkLay = Layout[selectedIndex], reflects shortcut flags, and shows Chr(KeyCode) or "F" + (KeyCode - 111). [EV-IL]

---

## 6. Registration / licensing summary

No trial countdown, no date/time APIs, no nag timer found anywhere in metadata/call graph. Licensing is a single hard-coded code "MJ52GT22R88TS93FBB15" stored in myFunctions.Password and persisted in registry Password; validation is the 5-box concatenation in section 2.2. [EV-MD, EV-IL - observed absence]
Registry read at startup gates the splash; wrong/absent code leaves registration form visible. [EV-IL]
frmRegistration.Compress(string,int), MechineID, and Win32_PhysicalMedia object are unused remnants (possible machine-ID scheme removed from this build - inference). [EV-MD, EV-IL]

---

## 7. Layout editor, value dialog, dictionary

- frmLayoutCreator owns 138 designer fields; key controls: txtName, txtIco, comLayouts, comKey, chkAlt/chkCtrl/chkShift, chkLShift/chkRShift, chkKey, dgJuks, txtSeq, txtCom, txtSeqHex, txtComHex, txtCounter, dlgFont, btnEdit/btnNew/btnSave/btnCSave/btnAdd/btnInsert/btnUpdate/btnDel/btnUp/btnDown/btnCancel, plus 48 myButton instances. [EV-MD]
- Each myButton has NormalKey, ShiftKey, NormalKeyOption, ShiftKeyOption, ShiftState, and Tag holding a virtual-key code. frmLayoutCreator_Load populates blankLayout: Dictionary<int,string[]> from all myButton controls with non-empty Tag; ResetLayout() restores each button and sets its font to form font and forecolor black. [EV-IL]
- frmLayoutCreator_KeyDown matches KeyEventArgs.KeyCode against myButton.Tag and calls PerformClick(). [EV-IL]
- myButton.mButton_Click opens frmDlg titled "Enter Value". If ShiftState edits ShiftKey/ShiftKeyOption, else NormalKey/NormalKeyOption; uses frmLayoutCreator.dlgFont.Font; updates values only when dialog fields are non-empty. [EV-IL]
- frmDlg fields: TextBox1 (Unicode value -> oStr), TextBox2 (Options), TextBox3 (comma-separated hex). TextBox1_TextChanged converts typed Unicode chars to Hex(AscW(ch)) + "," in TextBox3; TextBox3_TextChanged converts Convert.ToInt16(token, 16) back to ChrW characters in TextBox1; flags flagChar/flagHex prevent feedback loops. btnExpand_Click toggles width 190 <-> 350 and button text ">" / "<" with tooltips "Click here for Advance Option" / "Click here for hide Advance Option". [EV-IL, EV-US]
- SetControlStyle(control, style) reads GetWindowLong(hwnd, -16), ORs the style, calls SetWindowLong and Refresh(); used with ES_UPPERCASE=8 (combo boxes) and ES_NUMBER=8192 (txtCounter). [EV-IL, EV-CONST]
- Juk grid: btnInsert_Click rejects blanks ("Can't add blank Sequence/Combination", style 16) and duplicates ("Sequence Already Exsist!", style 16), inserts [txtSeq.Text, txtCom.Text, ""] after selected row; btnUpdate_Click updates columns 0/1; btnDel_Click removes selected row; txtSeq_KeyUp / txtSeqHex_KeyUp (when chkListG) search grid and replace text. [EV-IL, EV-US]
- btnSave_Click calls SaveAndLoad(); on success sets title "Keyboard Layout Editor 1.0.1 || Currently editing - " + WorkLay.Name + " layout". btnCancel_Click resets title and re-enables controls. [EV-IL, EV-US]
- frmDictionary contains only InitializeComponent plus 2 labels ("English" / "evsjv") and is never shown by any call edge in this build. [EV-MD, EV-IL - observed absence]

---

## 8. Every timer, interval, sleep, and UI timing loop

| # | Member | Kind / interval | Behavior | Evidence |
|---|---|---|---|---|
| 1 | frmSplash.FadeTimer (System.Windows.Forms.Timer) | 10 ms (literal ldc.i4.s 10 in InitializeComponent), enabled there | Fade in 0.01/tick; then i += 100 until 10000; then registry load + frmMain.Show() | EV-IL |
| 2 | frmMain.FadeTimer | 10 ms (literal ldc.i4.s 10) | +/-0.01 opacity per tick; hide to tray / show from tray; about 100 ticks per full fade | EV-IL |
| 3 | frmMain.CheckHandle | No set_Interval in IL -> WinForms default 100 ms (inferred, not observed) | Poll foreground window and switch layout via mHandleInfo.FindInfo | EV-IL + inference |
| 4 | Thread.Sleep(10) inside modKeyboard.IsHooked | 10 ms, once per loop iteration when matched Juk sequence contains U+200C, before injecting backspaces | Only explicit sleep in assembly | EV-IL |
| 5 | Application.DoEvents() in frmMain.btnClose_Click | No delay value; busy-pumps messages while FadeTimer.Enabled until fade-out completes | Blocks until fade finishes (about 1 s by computation) | EV-IL + inference |
| 6 | frmSplash hold counter | 10000 / 100 = 100 ticks (about 1000 ms at 10 ms) | Delay before main form appears after fade-in | EV-IL |

No other timer, Thread.Sleep, Task, background worker, or date/time comparison exists in metadata/call graph. [EV-MD - observed absence]

---

## 9. Error handling, threads, native boundaries

- VB6-style error handling pervasive: ProjectData.ClearProjectError / SetProjectError / CreateProjectError(-2146828237) in try/catch/finally-shaped IL (frmMain.FadeTimer_Tick, frmMain.OptionToolStripMenuItem_Click, clsLayouts.Init/Update, frmRegistration.Compress). Many handlers silently swallow errors (registry writes, icon loads). [EV-IL]
- User messages (Interaction.MsgBox, style 16 = Critical unless noted): "Wrong Password", "'Layouts' folder not found", "No file found under 'Layouts' folder", "Not enough privilege", "Please Contact Ananda Computers\r\n+88(0171)-530452", "Please, Change this Shortcut Key.", "Sequence Already Exsist!", "Can't add blank Sequence/Combination", "Can't update blank Sequence/Combination" (style 16); "You must type a Layout Name" (style 64 = Information). [EV-IL, EV-US]
- Threading: no explicit System.Threading.Thread creation. My.MyProject uses ThreadSafeObjectProvider<T> with ThreadStatic; __ENCList helpers use Monitor.Enter/Exit; only deliberate wait is 10 ms sleep inside low-level keyboard callback (hook callback thread). WinForms timers run on UI thread. [EV-MD, EV-IL, EV-PINV]
- P/Invoke declarations: user32.dll: SendInput, IsWindow, SendMessage; user32: UnhookWindowsHookEx, SetWindowsHookEx -> SetWindowsHookExA, GetAsyncKeyState, CallNextHookEx, GetForegroundWindow, keybd_event, SendMessage -> SendMessageA, ReleaseCapture, FindWindowEx -> FindWindowExA, GetWindowLong -> GetWindowLongA, SetWindowLong -> SetWindowLongA.
- GetAsyncKeyState and keybd_event declared but no call sites; injection uses SendInput exclusively. No clipboard access, no Process start, no Encoding use, no SendKeys, no WM_SETTEXT call. [EV-MD call graph, EV-IL]

---

## 10. Observed facts vs inferences vs unknowns

Observed (static evidence): assembly identity/resources; all type/field/method names and signatures; literal values (strings, constants, intervals, VK codes); IL control flow within each method; call/field-access edges; P/Invoke declarations; registry key/value names; XML element names; registration code literal; timer interval literals; 10 ms sleep.

Inferences: splash-to-main about 2 s and main fades about 1 s from 10 ms x 0.01 steps and 10000/100 counter; CheckHandle interval = 100 ms (framework default); AM values 1/2/3 from option radio labels; *_Option columns are alternate output candidates; Win32_PhysicalMedia / Compress / MechineID are remnants of removed machine-ID scheme.

Unknowns (cannot be proven without execution or source): runtime ordering of form events and hook callback thread context; whether sentinel values U+2660 / U+200C are interpreted differently by a native/ANSI helper; intended glyphs behind U+2660 and U+200C in layout data; runtime behavior of the 9 embedded resources; whether external Layouts/ and Icons/ folders exist in an installed deployment.

---

## 11. String-literal fidelity note

REA user_strings values for three tokens are mojibake. Direct #US heap decoding (EV-US) gives exact UTF-16 literals used by IL:
- 0x70000b45: REA "ΓåÉ Bksp" -> actual "← Bksp" (U+2190).
- 0x700026dd: REA "ΓÖá" -> actual "♠" (U+2660, used as the 20-char queue sentinel).
- 0x7000270f: REA "ΓÇî" -> actual U+200C ZERO WIDTH NON-JOINER (used by Xtra token / Juk matching).
All other 525 literals match REA exactly. This spec uses corrected values.
