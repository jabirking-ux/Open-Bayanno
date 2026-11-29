# Source highlights - BijoyBayanno.exe (clone-oriented map)

All paths are relative to `C:\Users\User\Documents\Open Bayanno\_decompiled\project\`. Line numbers refer to the **decompiled C#** files, not original VB source. Short quotes are verbatim from those files.

## 1. Startup / activation chain

| Concern | File:line | Method |
| --- | --- | --- |
| Entry point | `BijoyBayanno\My\MyApplication.cs:61` | `MyApplication.Main` |
| App bootstrap config | `BijoyBayanno\My\MyApplication.cs:74` | `MyApplication` ctor |
| Initial main form | `BijoyBayanno\My\MyApplication.cs:85` | `OnCreateMainForm` |
| Password gate | `BijoyBayanno\frmRegistration.cs:545` | `OK_Click` |
| Splash + settings apply | `BijoyBayanno\frmSplash.cs:136` | `FadeTimer_Tick` |
| Main form init + hook | `BijoyBayanno\frmMain.cs:734` | `frmMain_Load` |

- `My\MyApplication.cs:70,78-87`: `MyProject.Application.Run(Args);` ... `IsSingleInstance = true;` ... `MainForm = MyProject.Forms.frmRegistration;` — the app starts at the registration form, not at the editor.
- `frmRegistration.cs:547-562` (hard-coded activation string): `myFunctions.Password = "MJ52GT22R88TS93FBB15";` ... if input matches, `MyProject.Forms.frmSplash.Show(); Hide();`.
- `frmSplash.cs:164-194`: loads `DefaultLayout`, `Position`, `LAM`, `TrayMode`, `ApplicationMode` from `HKEY_CURRENT_USER\SOFTWARE\BijoyBayanno\Options` and chooses tray/topbar/window visibility; `:202` `MyProject.Forms.frmMain.Show();`.
- `frmMain.cs:742-747`: writes `ApplicationMode`, `Password`, `TrayMode`, `DefaultLayout`, `Position`, `LAM` back to the same registry key; `:756-769` adds the `English` entry, calls `modFindLayouts.Find();`, sets `Top = 0; Height = 26;`, then `modKeyboard.HookKeyboard();`.

## 2. Layout discovery and loading (XML model)

| Concern | File:line | Method |
| --- | --- | --- |
| Scan `Layouts\*.xml` | `BijoyBayanno\modFindLayouts.cs:17` | `modFindLayouts.Find` |
| Parse layout XML | `BijoyBayanno\clsLayouts.cs:43` | `clsLayouts.Init` |
| Reload layout XML | `BijoyBayanno\clsLayouts.cs:111` | `clsLayouts.Update` |
| Per-window layout map | `BijoyBayanno\mHandleInfo.cs:16,49,61` | `AddInfo` / `FindInfo` / `RemoveInfo` |
| Window-focus reaction | `BijoyBayanno\frmMain.cs:1403` | `CheckHandle_Tick` |

- `modFindLayouts.cs:19-26`: `text = myFunctions.VerifyPath(MyProject.Application.Info.DirectoryPath); text += "Layouts";` then `GetFiles(text, SearchOption.SearchAllSubDirectories, "*.xml")`; message boxes and `ProjectData.EndApp()` when folder/files missing.
- `modFindLayouts.cs:34-49`: allocates `modKeyboard.Layout` and calls `Init(files[num2])` for each file, adding names to `frmMain.comLayouts`.
- `clsLayouts.cs:29-33` (the data model to reproduce): `public Dictionary<int, ArrayList> Key; public Dictionary<string, string> Juk; public LayoutShortcut Shortcut; public string Path;`
- `clsLayouts.cs:51-57,67-97`: reads `<KeyLayout><Name><Shortcut>...<IconName><Keys><Key KeyCode= Normal_Option= Shift_Option=><Normal/><Shift/>...</Keys><Juks><Juk><Seq/><Out/>...`; shortcut overrides come from `...\Options\<layout name>` registry values.
- `mHandleInfo.cs:11,34-37`: `layInfo` is an `ArrayList` of `clsHandleInfo {Handle, Status}`; used when Application Mode = window-based.
- `frmMain.cs:1405-1410`: on foreground window change, `comLayouts.SelectedIndex = mHandleInfo.FindInfo(GetForegroundWindow()).ID + 1;` (falls back to `0`).

## 3. Keyboard hook and conversion engine (core of the clone)

| Concern | File:line | Method |
| --- | --- | --- |
| Hook structures/state | `BijoyBayanno\modKeyboard.cs:16-60` | `KBDLLHOOKSTRUCT`, `KeyboardHookDelegate`, `Layout[]`, `Que` |
| Install/uninstall hook | `BijoyBayanno\modKeyboard.cs:509,533` | `HookKeyboard` / `UnhookKeyboard` |
| Hook callback | `BijoyBayanno\modKeyboard.cs:496` | `KeyboardCallback` |
| Shortcut + key conversion | `BijoyBayanno\modKeyboard.cs:159` | `IsHooked` |
| Juk (sequence) substitution | `BijoyBayanno\modKeyboard.cs:362-440` | inside `IsHooked` |
| Synthetic keystroke output | `BijoyBayanno\modKeyboard.cs:115,133,467,488` | `DoKeyBoard`, `DoKeyBoardA`, `SendKey`, `SendKeyByte` |
| Native `SendInput` | `BijoyBayanno\NativeMethods.cs:9,103` | `INPUT`, `SendInput` |

- `modKeyboard.cs:498-506`: `if ((Code == 0 && wParam == 256) & !Pass) { ... if (IsHooked(ref lParam)) return 1; } return CallNextHookEx(...);` — key-down only, swallow when converted.
- `modKeyboard.cs:512`: `KeyboardHandle = SetWindowsHookEx(13, callback, Marshal.GetHINSTANCE(...).ToInt32(), 0);` — `13` is `WH_KEYBOARD_LL`.
- `modKeyboard.cs:176`: shortcut match uses `CtrlKeyDown/AltKeyDown/ShiftKeyDown` plus `Hookstruct.vkCode == Layout[num2].Shortcut.KeyCode`; `:186-188` selects layout, adds window mapping and resets `Que = new string('♠', 20)`.
- `modKeyboard.cs:212-268` (shift path): `text = Layout[curLayout].Key[vkCode][3]` selects the shift option; array slots are `[0]=Normal`, `[1]=Shift`, `[2]=Normal_Option`, `[3]=Shift_Option`; `ReQue(text2); SendKey(text2);`.
- `modKeyboard.cs:215-286` special control tokens encoded in option fields: `DeInc<n>`, `MoveL`, `Delay`, `Xtra` — they synthesize backspace/arrow keys, defer output, or inject U+200C instead of emitting text.
- `modKeyboard.cs:364-372,402,431`: longest-match loop over the 20-char `Que` buffer: `string text2 = Strings.Right(Que, num5); if (Layout[curLayout].Juk.ContainsKey(text2)) ... text2 = Layout[curLayout].Juk[text2]; ... SendKey(text2); ReQue(text2);` (num5 counts down 5 -> 2).
- `modKeyboard.cs:479-491`: `SendKeyByte` sets `Pass = true`, sends `KEYEVENTF.UNICODE` then `KEYEVENTF.KEYUP` via `SendInput`, and clears `Pass` — prevents the hook from re-processing injected keys.

## 4. Layout editor and XML writer

| Concern | File:line | Method |
| --- | --- | --- |
| New layout | `BijoyBayanno\frmLayoutCreator.cs:4968` | `btnNew_Click` |
| Save layout | `BijoyBayanno\frmLayoutCreator.cs:4988,5814` | `btnSave_Click` / `btnCSave_Click` |
| Write XML | `BijoyBayanno\frmLayoutCreator.cs:5631` | `SaveLayout` |
| Commit + reload into app | `BijoyBayanno\frmLayoutCreator.cs:5762` | `SaveAndLoad` |
| Add/edit Juk row | `BijoyBayanno\frmLayoutCreator.cs:5819` | `btnInsert_Click` |
| Key value dialog | `BijoyBayanno\myButton.cs:218`; `BijoyBayanno\frmDlg.cs:501` | `mButton_Click`, `OK_Button_Click` |

- `frmLayoutCreator.cs:5772`: new files are named `Layouts\NN <name>.xml` using `Support.Format(comLayouts.Items.Count + 1, "00")`; existing layouts are rewritten in place via `WorkLay.Path`.
- `frmLayoutCreator.cs:5674-5744`: writes the exact XML schema consumed by `clsLayouts.Init`, including `<Key KeyCode=... Normal_Option=... Shift_Option=...><Normal/><Shift/></Key>` and `<Juk><Seq/><Out/></Juk>`.
- `frmLayoutCreator.cs:5697-5698`: only keys differing from `blankLayout[tag]` (or carrying options) are written, so the XML stays small.
- `myButton.cs:218-255`: clicking a key button opens `frmDlg` and stores `NormalKey`/`ShiftKey`/`NormalKeyOption`/`ShiftKeyOption` — these become the XML attributes/elements above.

## 5. Settings / registry persistence

| Concern | File:line | Method |
| --- | --- | --- |
| Load settings UI | `BijoyBayanno\frmOptions.cs:1093` | `frmSettings_Load` |
| Save settings UI | `BijoyBayanno\frmOptions.cs:997` | `OK_Button_Click` |
| Shortcut duplication check | `BijoyBayanno\frmOptions.cs:1061-1063` | inside `OK_Button_Click` |
| Encrypt / key helpers | `BijoyBayanno\myFunctions.cs:62,106` | `Encrypt`, `DefineKey` |

- `frmOptions.cs:1095-1098`: reads `CheckHandle.Enabled` (LAM), `modKeyboard.AM`, and the `HKCU\...\CurrentVersion\Run\BijoyBayanno` value for the start-with-Windows checkbox.
- `frmOptions.cs:1021-1028`: writes/deletes the Run key; failure shows `Not enough privilege`.
- `frmOptions.cs:1039-1049,1070-1073`: updates `WorkLay.Shortcut` and persists `Alt`, `Ctrl`, `Shift`, `KeyCode` under `HKCU\SOFTWARE\BijoyBayanno\Options\<layout name>`.
- `myFunctions.cs:62-84`: `Encrypt` (reverse + digit-folding routine used for activation codes); `:106-124`: `DefineKey` maps `F1`-`F12` to virtual keys 112-123.

## 6. Main UI handlers worth cloning

- `frmMain.cs:681` `ExitToolStripMenuItem_Click`, `:690` `NotifyIcon_MouseClick`, `:715` `frmMain_FormClosing` (persists the same six settings; no explicit unhook), `:773` `ShowToolStripMenuItem_Click`, `:782` `FadeTimer_Tick` (show/hide fade).
- `frmMain.cs:933` `btnClose_Click`, `:944` `btnMinimize_Click`, `:988` `comLayouts_SelectedIndexChanged` (sets `modKeyboard.curLayout = SelectedIndex - 1` and tray/icon images), `:1040` `NotifyMenu_ItemClicked`.
- `frmMain.cs:1053` `OptionToolStripMenuItem_Click`, `:1246` `LayoutEditorToolStripMenuItem_Click`, `:1398` `btnDrag_MouseDown` -> `myFunctions.Drag(this)` (`myFunctions.cs:44` uses `ReleaseCapture` + `SendMessage(WM_NCLBUTTONDOWN, HTCAPTION)`).
- `frmOptions.cs:1135` `btnLayout_Click` opens the layout editor; `frmLayoutCreator.cs:4647-4722` activation/load/combo handlers; `frmLayoutCreator.cs:5241` `ResetLayout`.
- `My\Resources\Resources.cs` plus `BijoyBayanno.Resources.resx` hold the icon/bitmap assets (`Main`, `Main16`, `BanN`, `kb`, `SysTray`, `TopBar`, `XKey`, `F1`-`F12`, etc.) used by the UI and tray menu.
