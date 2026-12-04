// NSIS-style wizard installer in Rust.
use std::env;
use std::ffi::c_void;
use std::fs::{self, File};
use std::io::{self, Cursor, Write};
use std::path::{Path, PathBuf};
use std::ptr;
use std::sync::{Mutex, OnceLock};
use std::time::Instant;
use zip::ZipArchive;

const PAYLOAD: &[u8] = include_bytes!("../payload.zip");
const EXE: &str = "BijoyBayanno.exe";
const APP_ICON: &[u8] = include_bytes!("../../Assets/Bijoy52.ico");

type HWND = *mut c_void;
type WPARAM = usize;
type LPARAM = isize;
type LRESULT = isize;

const WS_CHILD: u32 = 0x4000_0000;
const WS_VISIBLE: u32 = 0x1000_0000;
const WS_BORDER: u32 = 0x0080_0000;
const WS_TABSTOP: u32 = 0x0001_0000;
const BS_AUTOCHECKBOX: u32 = 0x0003;
const CBS_DROPDOWNLIST: u32 = 0x0003;
const ES_AUTOHSCROLL: u32 = 0x0080;

const WM_CREATE: u32 = 1;
const WM_COMMAND: u32 = 0x0111;
const WM_DESTROY: u32 = 2;
const WM_PAINT: u32 = 0x000F;
const WM_QUIT: u32 = 0x0012;
const PBM_SETRANGE32: u32 = 0x0406;
const PBM_SETPOS: u32 = 0x0402;
const BM_GETCHECK: u32 = 0x00F0;
const BM_SETCHECK: u32 = 0x00F1;
const CB_ADDSTRING: u32 = 0x0143;
const CB_GETCURSEL: u32 = 0x0147;
const CB_SETCURSEL: u32 = 0x014E;
const CBN_SELCHANGE: u32 = 1;
const PM_REMOVE: u32 = 0x0001;

const HKEY_CURRENT_USER: *mut c_void = 0x8000_0001usize as *mut c_void;
const KEY_READ: u32 = 0x0002_0019;
const KEY_WRITE: u32 = 0x0002_0006;
const REG_SZ: u32 = 1;
const REG_DWORD: u32 = 4;

const ID_EDIT: usize = 1001;
const ID_BROWSE: usize = 1002;
const ID_NEXT: usize = 1003;
const ID_CANCEL: usize = 1004;
const ID_PROGRESS: u32 = 1005;
const ID_STATUS: u32 = 1006;
const ID_BACK: usize = 1007;
const ID_THEME: usize = 1008;
const ID_DESKTOP: usize = 1009;
const ID_START: usize = 1010;
const ID_CLASSIC: usize = 1011;
const ID_UNICODE_LAYOUT: usize = 1012;
const ID_PROBHAT: usize = 1013;

#[repr(C)] struct RECT { left: i32, top: i32, right: i32, bottom: i32 }
#[repr(C)] struct PAINTSTRUCT { hdc: *mut c_void, erase: i32, rc: RECT, restore: i32, inc: i32, reserved: [u8; 32] }
#[repr(C)] struct WNDCLASSEXW {
    cb: u32, style: u32,
    proc: Option<unsafe extern "system" fn(HWND, u32, WPARAM, LPARAM) -> LRESULT>,
    ce: i32, we: i32, inst: *mut c_void, icon: *mut c_void, cursor: *mut c_void,
    bg: *mut c_void, menu: *const u16, cls: *const u16, icon_sm: *mut c_void,
}
#[repr(C)] struct MSG { hwnd: HWND, msg: u32, wp: WPARAM, lp: LPARAM, time: u32, x: i32, y: i32 }
#[repr(C)] struct ICC { size: u32, icc: u32 }
#[repr(C)] struct BrowseInfoW {
    owner: HWND, root: *mut c_void, display: *mut u16, title: *const u16,
    flags: u32, cb: Option<extern "system" fn(HWND, u32, WPARAM, LPARAM, isize) -> i32>,
    param: isize, image: i32,
}

#[link(name = "user32")]
extern "system" {
    fn RegisterClassExW(w: *const WNDCLASSEXW) -> u16;
    fn CreateWindowExW(ex: u32, cls: *const u16, name: *const u16, style: u32,
        x: i32, y: i32, w: i32, h: i32, parent: HWND, menu: *mut c_void,
        inst: *mut c_void, param: *mut c_void) -> HWND;
    fn ShowWindow(h: HWND, cmd: i32) -> i32;
    fn UpdateWindow(h: HWND) -> i32;
    fn InvalidateRect(h: HWND, r: *const RECT, e: i32) -> i32;
    fn GetMessageW(m: *mut MSG, h: HWND, min: u32, max: u32) -> i32;
    fn PeekMessageW(m: *mut MSG, h: HWND, min: u32, max: u32, remove: u32) -> i32;
    fn TranslateMessage(m: *const MSG) -> i32;
    fn DispatchMessageW(m: *const MSG) -> LRESULT;
    fn DefWindowProcW(h: HWND, m: u32, w: WPARAM, l: LPARAM) -> LRESULT;
    fn PostQuitMessage(code: i32);
    fn LoadImageW(inst: *mut c_void, name: *const u16, typ: u32, cx: i32, cy: i32, flags: u32) -> *mut c_void;
    fn SendMessageW(h: HWND, m: u32, w: WPARAM, l: LPARAM) -> LRESULT;
    fn SetWindowTextW(h: HWND, t: *const u16) -> i32;
    fn SetFocus(h: HWND) -> HWND;
    fn CreateRoundRectRgn(x1: i32, y1: i32, x2: i32, y2: i32, w: i32, h: i32) -> *mut c_void;
    fn SetWindowRgn(hwnd: HWND, rgn: *mut c_void, redraw: i32) -> i32;
    fn EnableWindow(h: HWND, e: i32) -> i32;
    fn MessageBoxW(h: HWND, t: *const u16, c: *const u16, typ: u32) -> i32;
    fn BeginPaint(h: HWND, ps: *mut PAINTSTRUCT) -> *mut c_void;
    fn EndPaint(h: HWND, ps: *const PAINTSTRUCT) -> i32;
}
#[link(name = "gdi32")]
extern "system" {
    fn FillRect(hdc: *mut c_void, r: *const RECT, brush: *mut c_void) -> i32;
    fn CreateSolidBrush(color: u32) -> *mut c_void;
    fn GetStockObject(i: i32) -> *mut c_void;
    fn DeleteObject(o: *mut c_void) -> i32;
    fn SetTextColor(hdc: *mut c_void, color: u32) -> u32;
    fn SetBkMode(hdc: *mut c_void, mode: i32) -> i32;
    fn CreateFontW(h: i32, w: i32, esc: i32, ori: i32, weight: i32, italic: u32,
        under: u32, strike: u32, charset: u32, out_prec: u32, clip: u32,
        quality: u32, pitch: u32, name: *const u16) -> *mut c_void;
    fn SelectObject(hdc: *mut c_void, o: *mut c_void) -> *mut c_void;
    fn DrawTextW(hdc: *mut c_void, text: *const u16, len: i32, rect: *mut RECT, flags: u32) -> i32;
    fn CreatePen(style: i32, width: i32, color: u32) -> *mut c_void;
    fn MoveToEx(hdc: *mut c_void, x: i32, y: i32, old: *mut i32) -> i32;
    fn LineTo(hdc: *mut c_void, x: i32, y: i32) -> i32;
    fn Rectangle(hdc: *mut c_void, l: i32, t: i32, r: i32, b: i32) -> i32;
}
#[link(name = "comctl32")]
extern "system" { fn InitCommonControlsEx(c: *const ICC) -> i32; }
#[link(name = "shell32")]
extern "system" {
    fn SHBrowseForFolderW(b: *mut BrowseInfoW) -> *mut c_void;
    fn SHGetPathFromIDListW(p: *const c_void, buf: *mut u16) -> i32;
}
#[link(name = "ole32")]
extern "system" { fn CoTaskMemFree(p: *mut c_void); }
#[link(name = "kernel32")]
extern "system" { fn GetModuleHandleW(n: *const u16) -> *mut c_void; }
#[link(name = "advapi32")]
extern "system" {
    fn RegOpenKeyExW(key: *mut c_void, sub: *const u16, options: u32, rights: u32, result: *mut *mut c_void) -> i32;
    fn RegCreateKeyExW(key: *mut c_void, sub: *const u16, reserved: u32, class: *const u16,
        options: u32, rights: u32, security: *mut c_void, result: *mut *mut c_void, disp: *mut u32) -> i32;
    fn RegQueryValueExW(key: *mut c_void, name: *const u16, reserved: *mut u32, typ: *mut u32,
        data: *mut u8, size: *mut u32) -> i32;
    fn RegSetValueExW(key: *mut c_void, name: *const u16, reserved: u32, typ: u32,
        data: *const u8, size: u32) -> i32;
    fn RegCloseKey(key: *mut c_void) -> i32;
}
#[link(name = "uxtheme")]
extern "system" { fn SetWindowTheme(hwnd: HWND, sub_app: *const u16, sub_id: *const u16) -> i32; }

fn wide(s: &str) -> Vec<u16> { s.encode_utf16().chain(std::iter::once(0)).collect() }
fn rgb(r: u32, g: u32, b: u32) -> u32 { r | (g << 8) | (b << 16) }
fn default_dir() -> PathBuf {
    let l = env::var("LOCALAPPDATA").unwrap_or_else(|_| env::temp_dir().to_string_lossy().to_string());
    Path::new(&l).join("Programs").join("Bijoy Bayanno")
}
fn set_text(h: HWND, t: &str) { if !h.is_null() { let w = wide(t); unsafe { SetWindowTextW(h, w.as_ptr()); } } }
fn set_status(h: HWND, s: &str) { set_text(h, s); }
fn set_progress(h: HWND, pos: usize) {
    if !h.is_null() { unsafe { SendMessageW(h, PBM_SETPOS, pos, 0); } }
}

// ---- Theme: same registry value as the application -------------------------
// HKCU\SOFTWARE\BijoyBayanno\Options\Theme (REG_SZ): Light | Dark | System.
#[derive(Clone, Copy, PartialEq, Debug)]
enum ThemeMode { Light, Dark, System }

fn theme_registry_path() -> Vec<u16> { wide("SOFTWARE\\BijoyBayanno\\Options") }

fn parse_theme(s: &str) -> ThemeMode {
    if s.eq_ignore_ascii_case("Dark") { ThemeMode::Dark }
    else if s.eq_ignore_ascii_case("System") { ThemeMode::System }
    else { ThemeMode::Light }
}

fn read_theme() -> ThemeMode {
    unsafe {
        let sub = theme_registry_path();
        let mut k: *mut c_void = ptr::null_mut();
        if RegOpenKeyExW(HKEY_CURRENT_USER, sub.as_ptr(), 0, KEY_READ, &mut k) != 0 {
            return ThemeMode::Light;
        }
        let name = wide("Theme");
        let mut typ = 0u32;
        let mut buf = [0u16; 32];
        let mut size = (buf.len() * 2) as u32;
        let rc = RegQueryValueExW(k, name.as_ptr(), ptr::null_mut(), &mut typ,
            buf.as_mut_ptr() as *mut u8, &mut size);
        RegCloseKey(k);
        if rc != 0 || typ != REG_SZ { return ThemeMode::Light; }
        let used = (size as usize / 2).min(buf.len());
        let s = String::from_utf16_lossy(&buf[..used]);
        parse_theme(s.trim_end_matches('\0'))
    }
}

fn write_theme(mode: ThemeMode) {
    let text = match mode { ThemeMode::Light => "Light", ThemeMode::Dark => "Dark", ThemeMode::System => "System" };
    let val = wide(text);
    let name = wide("Theme");
    let sub = theme_registry_path();
    unsafe {
        let mut k: *mut c_void = ptr::null_mut();
        if RegCreateKeyExW(HKEY_CURRENT_USER, sub.as_ptr(), 0, ptr::null(), 0, KEY_WRITE,
            ptr::null_mut(), &mut k, ptr::null_mut()) != 0 { return; }
        RegSetValueExW(k, name.as_ptr(), 0, REG_SZ, val.as_ptr() as *const u8, (val.len() * 2) as u32);
        RegCloseKey(k);
    }
}

fn resolve_theme(mode: ThemeMode) -> bool {
    match mode {
        ThemeMode::Light => false,
        ThemeMode::Dark => true,
        ThemeMode::System => unsafe {
            let sub = wide("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize");
            let name = wide("AppsUseLightTheme");
            let mut k: *mut c_void = ptr::null_mut();
            if RegOpenKeyExW(HKEY_CURRENT_USER, sub.as_ptr(), 0, KEY_READ, &mut k) != 0 { return false; }
            let mut typ = 0u32;
            let mut value = 1u32;
            let mut size = 4u32;
            let rc = RegQueryValueExW(k, name.as_ptr(), ptr::null_mut(), &mut typ,
                &mut value as *mut u32 as *mut u8, &mut size);
            RegCloseKey(k);
            rc == 0 && typ == REG_DWORD && value == 0
        },
    }
}

// ---- Install choices -------------------------------------------------------
#[derive(Clone, Copy)]
struct Choices {
    desktop: bool,
    start_menu: bool,
    classic: bool,
    unicode_layout: bool,
    probhat: bool,
}

fn layout_kind(name: &str) -> Option<u8> {
    let n = name.replace('\\', "/").to_lowercase();
    if !n.starts_with("layouts/") || !n.ends_with(".xml") { return None; }
    if n.contains("classic") { Some(0) }
    else if n.contains("unicode") { Some(1) }
    else if n.contains("probhat") { Some(2) }
    else { None }
}

fn shortcut(dir: &Path, name: &str, target: &Path, icon: &Path) {
    let link = dir.join(name);
    let exe = target.to_string_lossy();
    let work = target.parent().unwrap_or(target).to_string_lossy();
    let ps = format!(
        "$s=New-Object -ComObject WScript.Shell; $l=$s.CreateShortcut('{link}'); $l.TargetPath='{exe}'; $l.WorkingDirectory='{work}'; $l.IconLocation='{icon},0'; $l.Save()",
        link = link.to_string_lossy(), exe = exe, work = work, icon = icon.to_string_lossy());
    let _ = std::process::Command::new("powershell")
        .args(["-NoProfile", "-ExecutionPolicy", "Bypass", "-Command", &ps]).output();
}

unsafe fn pump() {
    let mut m: MSG = std::mem::zeroed();
    while PeekMessageW(&mut m, ptr::null_mut(), 0, 0, PM_REMOVE) != 0 {
        if m.msg == WM_QUIT { PostQuitMessage(0); break; }
        TranslateMessage(&m);
        DispatchMessageW(&m);
    }
}

fn install_to(target: &Path, c: Choices, progress: HWND, status: HWND) -> Result<usize, String> {
    fs::create_dir_all(target).map_err(|e| e.to_string())?;
    let mut a = ZipArchive::new(Cursor::new(PAYLOAD)).map_err(|e| e.to_string())?;
    let total = a.len() + 1; // +1 for the embedded wizard icon
    if !progress.is_null() {
        unsafe { SendMessageW(progress, PBM_SETRANGE32, 0, total as LPARAM); }
        set_progress(progress, 0);
    }
    let mut n = 0usize;
    for i in 0..a.len() {
        if unsafe { CANCELLED } { return Err("cancelled".into()); }
        let mut e = a.by_index(i).map_err(|x| x.to_string())?;
        let name = e.name().replace('\\', "/");
        if name.contains("..") { continue; }
        // Skip only the layout XML the user unchecked; everything else is copied.
        let skip = match layout_kind(&name) {
            Some(0) => !c.classic,
            Some(1) => !c.unicode_layout,
            Some(2) => !c.probhat,
            _ => false,
        };
        if skip {
            set_status(status, &format!("Skipping {}", name));
        } else {
            set_status(status, &format!("Extracting {}", name));
            let path = target.join(&name);
            if e.is_dir() { let _ = fs::create_dir_all(&path); }
            else {
                if let Some(p) = path.parent() { let _ = fs::create_dir_all(p); }
                let mut o = File::create(&path).map_err(|x| x.to_string())?;
                io::copy(&mut e, &mut o).map_err(|x| x.to_string())?;
                o.flush().ok();
                n += 1;
            }
        }
        set_progress(progress, i + 1);
        if !progress.is_null() { unsafe { pump(); } }
    }
    // Always ship the original Bijoy icon next to the exe so shortcuts use it.
    set_status(status, "Writing application icon...");
    let icon = target.join("Bijoy52.ico");
    if let Ok(mut o) = File::create(&icon) { let _ = o.write_all(APP_ICON); n += 1; }
    set_progress(progress, total);
    if !progress.is_null() { unsafe { pump(); } }

    let exe = target.join(EXE);
    // Add/Remove Programs entry pointing at the shipped uninstaller.
    set_status(status, "Registering uninstaller...");
    let uninstall = target.join("RemoveBayanno.exe");
    if uninstall.exists() {
        let ps = format!(r#"$k='HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Open Bayanno'; New-Item -Force -Path $k | Out-Null; Set-ItemProperty -Path $k -Name DisplayName -Value 'Open Bayanno'; Set-ItemProperty -Path $k -Name DisplayVersion -Value '1.0'; Set-ItemProperty -Path $k -Name InstallDir -Value '{0}'; Set-ItemProperty -Path $k -Name UninstallString -Value '{1}'; Set-ItemProperty -Path $k -Name DisplayIcon -Value '{1},0'"#,
            target.to_string_lossy(), uninstall.to_string_lossy());
        let _ = std::process::Command::new("powershell")
            .args(["-NoProfile", "-ExecutionPolicy", "Bypass", "-Command", &ps]).output();
    }

    if c.desktop {
        set_status(status, "Creating desktop shortcut...");
        if let Ok(p) = env::var("USERPROFILE") {
            let d = Path::new(&p).join("Desktop");
            if d.exists() { shortcut(&d, "Bijoy Bayanno.lnk", &exe, &icon); }
        }
    }
    if c.start_menu {
        set_status(status, "Creating Start Menu shortcut...");
        if let Ok(p) = env::var("APPDATA") {
            let d = Path::new(&p).join("Microsoft").join("Windows").join("Start Menu").join("Programs");
            if d.exists() { shortcut(&d, "Bijoy Bayanno.lnk", &exe, &icon); }
        }
    }
    Ok(n)
}

// ---- Wizard state ----------------------------------------------------------
static mut EDIT: HWND = ptr::null_mut();
static mut PROGRESS: HWND = ptr::null_mut();
static mut STATUS: HWND = ptr::null_mut();
static mut NEXT: HWND = ptr::null_mut();
static mut BACK: HWND = ptr::null_mut();
static mut BROWSE: HWND = ptr::null_mut();
static mut CANCEL_BTN: HWND = ptr::null_mut();
static mut COMBO: HWND = ptr::null_mut();
static mut DESKTOP_CB: HWND = ptr::null_mut();
static mut START_CB: HWND = ptr::null_mut();
static mut CLASSIC_CB: HWND = ptr::null_mut();
static mut UNICODE_CB: HWND = ptr::null_mut();
static mut PROBHAT_CB: HWND = ptr::null_mut();
static mut PAGE: i32 = 0;
static mut CANCELLED: bool = false;
static mut THEME_MODE: ThemeMode = ThemeMode::Light;
static mut TITLE_FONT: *mut c_void = ptr::null_mut();
static mut BODY_FONT: *mut c_void = ptr::null_mut();
static TARGET: OnceLock<Mutex<PathBuf>> = OnceLock::new();

unsafe fn browse(owner: HWND) -> Option<PathBuf> {
    let mut disp = [0u16; 260];
    let title = wide("Select destination folder");
    let mut bi = BrowseInfoW {
        owner, root: ptr::null_mut(), display: disp.as_mut_ptr(),
        title: title.as_ptr(), flags: 0x41, cb: None, param: 0, image: 0,
    };
    let p = SHBrowseForFolderW(&mut bi);
    if p.is_null() { return None; }
    let mut buf = [0u16; 1024];
    let ok = SHGetPathFromIDListW(p, buf.as_mut_ptr());
    CoTaskMemFree(p);
    if ok == 0 { return None; }
    let s = String::from_utf16_lossy(&buf[..buf.iter().position(|&c| c == 0).unwrap_or(buf.len())]);
    Some(PathBuf::from(s))
}

unsafe fn checked(h: HWND) -> bool { !h.is_null() && SendMessageW(h, BM_GETCHECK, 0, 0) == 1 }
unsafe fn read_choices() -> Choices {
    Choices {
        desktop: checked(DESKTOP_CB),
        start_menu: checked(START_CB),
        classic: checked(CLASSIC_CB),
        unicode_layout: checked(UNICODE_CB),
        probhat: checked(PROBHAT_CB),
    }
}

unsafe fn apply_control_theme(dark: bool) {
    let sub = if dark { wide("DarkMode_Explorer") } else { wide("Explorer") };
    for &h in &[NEXT, BACK, CANCEL_BTN, EDIT, BROWSE, COMBO, DESKTOP_CB, START_CB,
                CLASSIC_CB, UNICODE_CB, PROBHAT_CB, PROGRESS, STATUS] {
        if !h.is_null() { SetWindowTheme(h, sub.as_ptr(), ptr::null()); }
    }
}

unsafe fn paint(h: HWND) {
    let mut ps: PAINTSTRUCT = std::mem::zeroed();
    let dc = BeginPaint(h, &mut ps);
    let w = ps.rc.right - ps.rc.left;
    let hgt = ps.rc.bottom - ps.rc.top;
    let banner_w = 165;
    let bar_top = hgt - 46;
    let dark = resolve_theme(THEME_MODE);

    let (body_col, bar_col, text_col, border_col, banner_col) = if dark {
        (rgb(32, 35, 40), rgb(48, 52, 58), rgb(235, 238, 242), rgb(96, 100, 108), rgb(62, 42, 74))
    } else {
        (rgb(255, 255, 255), rgb(240, 240, 240), rgb(0, 0, 0), rgb(170, 170, 170), 0x5B3A6E)
    };

    // Flat fills only - no gradients, no translucency.
    let brush = CreateSolidBrush(banner_col);
    FillRect(dc, &RECT { left: 0, top: 0, right: banner_w, bottom: bar_top }, brush);
    DeleteObject(brush);
    let brush = CreateSolidBrush(bar_col);
    FillRect(dc, &RECT { left: 0, top: bar_top, right: w, bottom: hgt }, brush);
    DeleteObject(brush);
    let brush = CreateSolidBrush(body_col);
    FillRect(dc, &RECT { left: banner_w, top: 0, right: w, bottom: bar_top }, brush);
    DeleteObject(brush);

    // Thin, readable border between body and button bar.
    let border_pen = CreatePen(0, 1, border_col);
    let old_pen = SelectObject(dc, border_pen as *mut c_void);
    MoveToEx(dc, 0, bar_top, ptr::null_mut());
    LineTo(dc, w, bar_top);
    if PAGE == 1 {
        Rectangle(dc, 178, 272, 548, 376);
    }
    SelectObject(dc, old_pen);
    DeleteObject(border_pen);

    // Banner artwork in white line art.
    let pen = CreatePen(0, 2, 0x00FFFFFF);
    let old_pen = SelectObject(dc, pen as *mut c_void);
    let old_brush = SelectObject(dc, GetStockObject(5));
    Rectangle(dc, 28, 30, 100, 102);
    Rectangle(dc, 40, 42, 88, 90);
    for &(x1, y1, x2, y2) in &[(28,30,100,102), (40,42,88,90), (64,30,64,102), (28,66,100,66)] {
        MoveToEx(dc, x1, y1, ptr::null_mut());
        LineTo(dc, x2, y2);
    }
    MoveToEx(dc, 64, 134, ptr::null_mut());
    LineTo(dc, 64, 200);
    MoveToEx(dc, 48, 184, ptr::null_mut());
    LineTo(dc, 64, 202);
    LineTo(dc, 80, 184);
    Rectangle(dc, 20, 210, 144, 278);
    Rectangle(dc, 56, 282, 108, 292);
    SelectObject(dc, old_brush);
    SelectObject(dc, old_pen);
    DeleteObject(pen);

    let (title, body) = match PAGE {
        0 => ("Welcome to the Bijoy Bayanno Setup Wizard",
              "This wizard installs Bijoy Bayanno, the keyboard layouts and the native conversion bridge.\n\nChoose how the wizard looks, then click Next to continue."),
        1 => ("Choose Destination Location",
              "Select the folder, shortcuts and keyboard layouts, then click Install."),
        2 => ("Installing Bijoy Bayanno",
              "Please wait while the installer copies files and creates shortcuts."),
        _ => ("Installation Complete",
              "Bijoy Bayanno has been installed successfully.\n\nClick Finish to close the wizard."),
    };

    SetBkMode(dc, 1);
    SetTextColor(dc, text_col);
    SelectObject(dc, TITLE_FONT as *mut c_void);
    let mut tr = RECT { left: 184, top: 26, right: w - 18, bottom: 92 };
    let t = wide(title);
    DrawTextW(dc, t.as_ptr(), -1, &mut tr, 0x0010);
    SelectObject(dc, BODY_FONT as *mut c_void);
    let mut br = RECT { left: 184, top: 104, right: w - 18, bottom: bar_top - 8 };
    let b = wide(body);
    DrawTextW(dc, b.as_ptr(), -1, &mut br, 0x0010);

    // Static labels drawn flat so they inherit the active palette.
    if PAGE == 0 {
        let mut r = RECT { left: 184, top: 298, right: 240, bottom: 322 };
        let s = wide("Theme:");
        DrawTextW(dc, s.as_ptr(), -1, &mut r, 0x0010);
    }
    if PAGE == 1 {
        let mut r = RECT { left: 184, top: 166, right: 548, bottom: 190 };
        let s = wide("Destination folder:");
        DrawTextW(dc, s.as_ptr(), -1, &mut r, 0x0010);
        let mut r = RECT { left: 190, top: 276, right: 540, bottom: 294 };
        let s = wide("Components:");
        DrawTextW(dc, s.as_ptr(), -1, &mut r, 0x0010);
    }

    EndPaint(h, &ps);
}

unsafe fn set_page(h: HWND, page: i32) {
    PAGE = page;
    let on1 = if page == 1 { 5 } else { 0 };
    ShowWindow(EDIT, on1);
    ShowWindow(BROWSE, on1);
    ShowWindow(DESKTOP_CB, on1);
    ShowWindow(START_CB, on1);
    ShowWindow(CLASSIC_CB, on1);
    ShowWindow(UNICODE_CB, on1);
    ShowWindow(PROBHAT_CB, on1);
    ShowWindow(COMBO, if page == 0 { 5 } else { 0 });
    ShowWindow(PROGRESS, if page == 2 { 5 } else { 0 });
    ShowWindow(STATUS, if page == 2 { 5 } else { 0 });
    ShowWindow(BACK, on1);
    set_text(NEXT, match page { 0 => "Next >", 1 => "Install", 2 => "Next >", _ => "Finish" });
    EnableWindow(NEXT, if page == 2 { 0 } else { 1 });
    if page == 0 { set_text(CANCEL_BTN, "Cancel"); EnableWindow(CANCEL_BTN, 1); }
    InvalidateRect(h, ptr::null(), 1);
}

unsafe extern "system" fn proc(h: HWND, msg: u32, wp: WPARAM, lp: LPARAM) -> LRESULT {
    match msg {
        WM_CREATE => {
            let inst = GetModuleHandleW(ptr::null());
            let f = wide("Segoe UI");
            TITLE_FONT = CreateFontW(-20, 0, 0, 0, 700, 0, 0, 0, 0, 0, 0, 0, 0, f.as_ptr());
            BODY_FONT = CreateFontW(-14, 0, 0, 0, 400, 0, 0, 0, 0, 0, 0, 0, 0, f.as_ptr());

            NEXT = CreateWindowExW(0, wide("Button").as_ptr(), wide("Next >").as_ptr(),
                WS_CHILD | WS_VISIBLE | WS_TABSTOP, 392, 370, 84, 26, h,
                ID_NEXT as *mut c_void, inst, ptr::null_mut());
            BACK = CreateWindowExW(0, wide("Button").as_ptr(), wide("< Back").as_ptr(),
                WS_CHILD | WS_TABSTOP, 304, 370, 84, 26, h,
                ID_BACK as *mut c_void, inst, ptr::null_mut());
            CANCEL_BTN = CreateWindowExW(0, wide("Button").as_ptr(), wide("Cancel").as_ptr(),
                WS_CHILD | WS_VISIBLE | WS_TABSTOP, 476, 370, 72, 26, h,
                ID_CANCEL as *mut c_void, inst, ptr::null_mut());

            SetFocus(NEXT);
            EDIT = CreateWindowExW(WS_BORDER, wide("Edit").as_ptr(), ptr::null(),
                WS_CHILD | WS_TABSTOP | ES_AUTOHSCROLL, 184, 192, 272, 24, h,
                ID_EDIT as *mut c_void, inst, ptr::null_mut());
            BROWSE = CreateWindowExW(0, wide("Button").as_ptr(), wide("Browse...").as_ptr(),
                WS_CHILD | WS_TABSTOP, 464, 192, 80, 24, h,
                ID_BROWSE as *mut c_void, inst, ptr::null_mut());

            COMBO = CreateWindowExW(0, wide("ComboBox").as_ptr(), ptr::null(),
                WS_CHILD | WS_TABSTOP | CBS_DROPDOWNLIST, 244, 296, 150, 100, h,
                ID_THEME as *mut c_void, inst, ptr::null_mut());
            for s in ["Light", "Dark", "System"] {
                SendMessageW(COMBO, CB_ADDSTRING, 0, wide(s).as_ptr() as LPARAM);
            }
            THEME_MODE = read_theme();
            SendMessageW(COMBO, CB_SETCURSEL, match THEME_MODE {
                ThemeMode::Light => 0, ThemeMode::Dark => 1, ThemeMode::System => 2,
            }, 0);
            apply_control_theme(resolve_theme(THEME_MODE));

            let bs = WS_CHILD | WS_TABSTOP | BS_AUTOCHECKBOX;
            DESKTOP_CB = CreateWindowExW(0, wide("Button").as_ptr(), wide("Create Desktop shortcut").as_ptr(),
                bs, 184, 206, 320, 20, h, ID_DESKTOP as *mut c_void, inst, ptr::null_mut());
            START_CB = CreateWindowExW(0, wide("Button").as_ptr(), wide("Create Start Menu shortcut").as_ptr(),
                bs, 184, 232, 320, 20, h, ID_START as *mut c_void, inst, ptr::null_mut());
            CLASSIC_CB = CreateWindowExW(0, wide("Button").as_ptr(), wide("Classic layout").as_ptr(),
                bs, 196, 298, 320, 20, h, ID_CLASSIC as *mut c_void, inst, ptr::null_mut());
            UNICODE_CB = CreateWindowExW(0, wide("Button").as_ptr(), wide("Unicode layout").as_ptr(),
                bs, 196, 322, 320, 20, h, ID_UNICODE_LAYOUT as *mut c_void, inst, ptr::null_mut());
            PROBHAT_CB = CreateWindowExW(0, wide("Button").as_ptr(), wide("Probhat layout").as_ptr(),
                bs, 196, 346, 320, 20, h, ID_PROBHAT as *mut c_void, inst, ptr::null_mut());
            for &cb in &[DESKTOP_CB, START_CB, CLASSIC_CB, UNICODE_CB, PROBHAT_CB] {
                SendMessageW(cb, BM_SETCHECK, 1, 0); // all choices default to checked
            }
            apply_control_theme(resolve_theme(THEME_MODE));

            PROGRESS = CreateWindowExW(0, wide("msctls_progress32").as_ptr(), ptr::null(), WS_CHILD,
                184, 200, 360, 22, h, ID_PROGRESS as *mut c_void, inst, ptr::null_mut());
            STATUS = CreateWindowExW(0, wide("Static").as_ptr(), ptr::null(), WS_CHILD,
                184, 232, 360, 20, h, ID_STATUS as *mut c_void, inst, ptr::null_mut());
            set_text(EDIT, &TARGET.get().unwrap().lock().unwrap().to_string_lossy());
            set_page(h, 0);
            0
        }
        WM_PAINT => { paint(h); 0 }
        WM_COMMAND => {
            let id = wp & 0xffff;
            let code = (wp >> 16) & 0xffff;
            if id == ID_THEME && code == CBN_SELCHANGE as WPARAM {
                let idx = SendMessageW(COMBO, CB_GETCURSEL, 0, 0);
                THEME_MODE = match idx { 1 => ThemeMode::Dark, 2 => ThemeMode::System, _ => ThemeMode::Light };
                write_theme(THEME_MODE);
                apply_control_theme(resolve_theme(THEME_MODE));
                InvalidateRect(h, ptr::null(), 1);
                return 0;
            }
            if id == ID_CANCEL {
                if PAGE == 2 && !CANCELLED {
                    CANCELLED = true;
                    set_text(CANCEL_BTN, "Canceling...");
                    EnableWindow(CANCEL_BTN, 0);
                    return 0;
                }
                PostQuitMessage(0);
                return 0;
            }
            if id == ID_BACK { if PAGE == 1 { set_page(h, 0); } return 0; }
            if id == ID_BROWSE {
                if let Some(p) = browse(h) {
                    set_text(EDIT, &p.to_string_lossy());
                    *TARGET.get().unwrap().lock().unwrap() = p;
                }
                return 0;
            }
            if id == ID_NEXT {
                if PAGE == 0 { set_page(h, 1); return 0; }
                if PAGE == 1 {
                    let mut c = read_choices();
                    if !c.classic && !c.unicode_layout && !c.probhat {
                        let m = wide("No keyboard layouts were selected. All three will be installed so the app works correctly.");
                        let t = wide("Bijoy Bayanno Setup");
                        MessageBoxW(h, m.as_ptr(), t.as_ptr(), 0x30);
                        c.classic = true; c.unicode_layout = true; c.probhat = true;
                    }
                    let target = TARGET.get().unwrap().lock().unwrap().clone();
                    CANCELLED = false;
                    set_page(h, 2);
                    match install_to(&target, c, PROGRESS, STATUS) {
                        Ok(n) => {
                            let m = wide(&format!("Installation complete. {} files installed.", n));
                            let t = wide("Bijoy Bayanno Setup");
                            MessageBoxW(h, m.as_ptr(), t.as_ptr(), 0x40);
                            set_page(h, 3);
                        }
                        Err(e) if e == "cancelled" => { PostQuitMessage(0); }
                        Err(e) => {
                            let m = wide(&format!("Installation failed: {}", e));
                            let t = wide("Bijoy Bayanno Setup");
                            MessageBoxW(h, m.as_ptr(), t.as_ptr(), 0x10);
                            set_page(h, 1);
                        }
                    }
                    return 0;
                }
                if PAGE == 3 { PostQuitMessage(0); }
                return 0;
            }
            0
        }
        WM_DESTROY => { PostQuitMessage(0); 0 }
        _ => DefWindowProcW(h, msg, wp, lp),
    }
}

fn silent(dir: Option<PathBuf>, c: Choices) -> i32 {
    let start = Instant::now();
    let target = dir.unwrap_or_else(default_dir);
    let mut c = c;
    if !c.classic && !c.unicode_layout && !c.probhat {
        eprintln!("warning: no layouts selected; installing all three");
        c.classic = true; c.unicode_layout = true; c.probhat = true;
    }
    let _ = std::process::Command::new("taskkill")
        .args(["/F", "/IM", "BijoyBayanno.exe", "/IM", "BijoyBayanno-x64.exe", "/IM", "BijoyBayanno-x86.exe", "/T"])
        .output();
    match install_to(&target, c, ptr::null_mut(), ptr::null_mut()) {
        Ok(n) => {
            println!("Installed {} files to {} in {} ms", n, target.display(), start.elapsed().as_millis());
            let _ = std::process::Command::new(target.join("BijoyBayanno.exe")).spawn();
            0
        }
        Err(e) => { eprintln!("installation failed: {}", e); 2 }
    }
}

fn main() {
    TARGET.set(Mutex::new(default_dir())).unwrap();
    let args: Vec<String> = env::args().skip(1).collect();
    if args.iter().any(|a| a == "--help" || a == "-h") {
        println!("Bijoy Bayanno Setup");
        println!("Usage: [TARGET_DIR] [--silent] [--no-shortcuts]");
        println!("       [--no-desktop] [--no-start-menu]");
        println!("       [--no-classic] [--no-unicode] [--no-probhat]");
        println!("       [--theme=Light|Dark|System]");
        return;
    }
    let sil = args.iter().any(|a| a == "--silent" || a == "-s");
    let no = args.iter().any(|a| a == "--no-shortcuts");
    let dir = args.iter().find(|a| !a.starts_with("--")).map(PathBuf::from);
    if let Some(a) = args.iter().find(|a| a.starts_with("--theme=")) {
        let m = parse_theme(&a[8..]);
        write_theme(m);
        if sil { println!("Theme set to {:?}", m); }
    }
    if sil {
        let c = Choices {
            desktop: !no && !args.iter().any(|a| a == "--no-desktop"),
            start_menu: !no && !args.iter().any(|a| a == "--no-start-menu"),
            classic: !args.iter().any(|a| a == "--no-classic"),
            unicode_layout: !args.iter().any(|a| a == "--no-unicode"),
            probhat: !args.iter().any(|a| a == "--no-probhat"),
        };
        std::process::exit(silent(dir, c));
    }

    // The original Bijoy icon is embedded and used for the window + shortcuts.
    let icon_path = std::env::temp_dir().join("bijoybayanno-setup-icon.ico");
    let _ = std::fs::write(&icon_path, APP_ICON);
    let icon_path_w = wide(&icon_path.to_string_lossy());
    let app_icon = unsafe { LoadImageW(ptr::null_mut(), icon_path_w.as_ptr(), 1, 32, 32, 0x0010) }; // LR_LOADFROMFILE

    unsafe {
        let icc = ICC { size: std::mem::size_of::<ICC>() as u32, icc: 0x20 };
        InitCommonControlsEx(&icc);
        let inst = GetModuleHandleW(ptr::null());
        let cls = wide("BijoyInstallerWizard");
        let mut wc = WNDCLASSEXW {
            cb: std::mem::size_of::<WNDCLASSEXW>() as u32, style: 0, proc: Some(proc),
            ce: 0, we: 0, inst, icon: app_icon, cursor: ptr::null_mut(),
            bg: (6usize) as *mut c_void, menu: ptr::null(), cls: cls.as_ptr(), icon_sm: app_icon,
        };
        RegisterClassExW(&wc);
        let title = wide("Bijoy Bayanno Setup");
        let h = CreateWindowExW(0, cls.as_ptr(), title.as_ptr(), 0x00C0_0000,
            100, 60, 560, 440, ptr::null_mut(), ptr::null_mut(), inst, ptr::null_mut());
        let rgn = CreateRoundRectRgn(0, 0, 560, 440, 24, 24);
        if !rgn.is_null() { SetWindowRgn(h, rgn, 1); }
        ShowWindow(h, 5);
        UpdateWindow(h);
        let mut m: MSG = std::mem::zeroed();
        while GetMessageW(&mut m, ptr::null_mut(), 0, 0) > 0 {
            TranslateMessage(&m);
            DispatchMessageW(&m);
        }
        let _ = &mut wc;
    }
}
