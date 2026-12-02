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
const ES_AUTOHSCROLL: u32 = 0x0080;
const WM_CREATE: u32 = 1;
const WM_COMMAND: u32 = 0x0111;
const WM_DESTROY: u32 = 2;
const WM_PAINT: u32 = 0x000F;
const PBM_SETRANGE: u32 = 0x0401;
const PBM_SETPOS: u32 = 0x0402;
const ID_EDIT: usize = 1001;
const ID_BROWSE: usize = 1002;
const ID_NEXT: usize = 1003;
const ID_CANCEL: usize = 1004;
const ID_PROGRESS: u32 = 1005;
const ID_STATUS: u32 = 1006;
const ID_BACK: usize = 1007;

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
    fn TranslateMessage(m: *const MSG) -> i32;
    fn DispatchMessageW(m: *const MSG) -> LRESULT;
    fn DefWindowProcW(h: HWND, m: u32, w: WPARAM, l: LPARAM) -> LRESULT;
    fn PostQuitMessage(code: i32);
    fn LoadImageW(inst: *mut c_void, name: *const u16, typ: u32, cx: i32, cy: i32, flags: u32) -> *mut c_void;
    fn SendMessageW(h: HWND, m: u32, w: WPARAM, l: LPARAM) -> LRESULT;
    fn SetWindowTextW(h: HWND, t: *const u16) -> i32;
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

fn wide(s: &str) -> Vec<u16> { s.encode_utf16().chain(std::iter::once(0)).collect() }
fn default_dir() -> PathBuf {
    let l = env::var("LOCALAPPDATA").unwrap_or_else(|_| env::temp_dir().to_string_lossy().to_string());
    Path::new(&l).join("Programs").join("Bijoy Bayanno")
}
fn set_text(h: HWND, t: &str) { let w = wide(t); unsafe { SetWindowTextW(h, w.as_ptr()); } }

fn shortcut(dir: &Path, name: &str, target: &Path) {
    let link = dir.join(name);
    let exe = target.to_string_lossy();
    let work = target.parent().unwrap_or(target).to_string_lossy();
    let ps = format!(
        "$s=New-Object -ComObject WScript.Shell; $l=$s.CreateShortcut('{link}'); $l.TargetPath='{exe}'; $l.WorkingDirectory='{work}'; $l.IconLocation='{icon},0'; $l.Save()",
        link = link.to_string_lossy(), exe = exe, work = work, icon = dir.join("Bijoy52.ico").to_string_lossy());
    let _ = std::process::Command::new("powershell")
        .args(["-NoProfile", "-ExecutionPolicy", "Bypass", "-Command", &ps]).output();
}

fn install_to(target: &Path, shortcuts: bool, progress: HWND, status: HWND) -> Result<usize, String> {
    fs::create_dir_all(target).map_err(|e| e.to_string())?;
    let mut a = ZipArchive::new(Cursor::new(PAYLOAD)).map_err(|e| e.to_string())?;
    unsafe { SendMessageW(progress, PBM_SETRANGE, 0, a.len() as LPARAM); }
    let mut n = 0usize;
    for i in 0..a.len() {
        let mut e = a.by_index(i).map_err(|x| x.to_string())?;
        let name = e.name().replace('\\', "/");
        if name.contains("..") { continue; }
        set_text(status, &format!("Extracting {}", name));
        let path = target.join(&name);
        if e.is_dir() { let _ = fs::create_dir_all(&path); }
        else {
            if let Some(p) = path.parent() { let _ = fs::create_dir_all(p); }
            let mut o = File::create(&path).map_err(|x| x.to_string())?;
            io::copy(&mut e, &mut o).map_err(|x| x.to_string())?;
            o.flush().ok();
            n += 1;
        }
        unsafe { SendMessageW(progress, PBM_SETPOS, (i + 1) as WPARAM, 0); }
    }
    if shortcuts {
        set_text(status, "Creating shortcuts...");
        let exe = target.join(EXE);
        if let Ok(p) = env::var("USERPROFILE") {
            let d = Path::new(&p).join("Desktop");
            if d.exists() { shortcut(&d, "Bijoy Bayanno.lnk", &exe); }
        }
        if let Ok(p) = env::var("APPDATA") {
            let d = Path::new(&p).join("Microsoft").join("Windows").join("Start Menu").join("Programs");
            if d.exists() { shortcut(&d, "Bijoy Bayanno.lnk", &exe); }
        }
    }
    Ok(n)
}

static mut EDIT: HWND = ptr::null_mut();
static mut PROGRESS: HWND = ptr::null_mut();
static mut STATUS: HWND = ptr::null_mut();
static mut NEXT: HWND = ptr::null_mut();
static mut BACK: HWND = ptr::null_mut();
static mut BROWSE: HWND = ptr::null_mut();
static mut PAGE: i32 = 0;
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

unsafe fn paint(h: HWND) {
    let mut ps: PAINTSTRUCT = std::mem::zeroed();
    let dc = BeginPaint(h, &mut ps);
    let w = ps.rc.right - ps.rc.left;
    let hgt = ps.rc.bottom - ps.rc.top;
    let banner_w = 165;
    let bar_top = hgt - 46;

    // flat fills, no gradients
    let purple = CreateSolidBrush(0x5B3A6E);
    let r = RECT { left: 0, top: 0, right: banner_w, bottom: bar_top };
    FillRect(dc, &r, purple);
    DeleteObject(purple);

    let gray = CreateSolidBrush(0x00F0F0F0);
    let r2 = RECT { left: 0, top: bar_top, right: w, bottom: hgt };
    FillRect(dc, &r2, gray);
    DeleteObject(gray);

    // banner artwork in white line art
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
              "This wizard will guide you through the installation of Bijoy Bayanno.\n\nIt installs the application, the keyboard layouts and the native conversion bridge.\n\nClick Next to continue."),
        1 => ("Choose Destination Location",
              "Select the folder where Bijoy Bayanno should be installed.\n\nClick Next to begin installation."),
        2 => ("Installing Bijoy Bayanno",
              "Please wait while the installer copies files and creates shortcuts."),
        _ => ("Installation Complete",
              "Bijoy Bayanno has been installed successfully.\n\nClick Finish to close the wizard."),
    };

    SetBkMode(dc, 1);
    SetTextColor(dc, 0x00000000);
    SelectObject(dc, TITLE_FONT as *mut c_void);
    let mut tr = RECT { left: 184, top: 26, right: w - 18, bottom: 92 };
    let t = wide(title);
    DrawTextW(dc, t.as_ptr(), -1, &mut tr, 0x0010);
    SelectObject(dc, BODY_FONT as *mut c_void);
    let mut br = RECT { left: 184, top: 104, right: w - 18, bottom: bar_top - 8 };
    let b = wide(body);
    DrawTextW(dc, b.as_ptr(), -1, &mut br, 0x0010);

    EndPaint(h, &ps);
}

unsafe fn set_page(h: HWND, page: i32) {
    PAGE = page;
    ShowWindow(EDIT, if page == 1 { 5 } else { 0 });
    ShowWindow(BROWSE, if page == 1 { 5 } else { 0 });
    ShowWindow(PROGRESS, if page == 2 { 5 } else { 0 });
    ShowWindow(STATUS, if page == 2 { 5 } else { 0 });
    ShowWindow(BACK, if page == 1 { 5 } else { 0 });
    set_text(NEXT, match page { 0 => "Next >", 1 => "Install", 2 => "Next >", _ => "Finish" });
    EnableWindow(NEXT, if page == 2 { 0 } else { 1 });
    InvalidateRect(h, ptr::null(), 1);
}

unsafe extern "system" fn proc(h: HWND, msg: u32, wp: WPARAM, lp: LPARAM) -> LRESULT {
    match msg {
        WM_CREATE => {
            let inst = GetModuleHandleW(ptr::null());
            let f = wide("Segoe UI");
            TITLE_FONT = CreateFontW(-20, 0, 0, 0, 700, 0, 0, 0, 0, 0, 0, 0, 0, f.as_ptr());
            BODY_FONT = CreateFontW(-14, 0, 0, 0, 400, 0, 0, 0, 0, 0, 0, 0, 0, f.as_ptr());
            let cls = wide("Button");
            NEXT = CreateWindowExW(0, cls.as_ptr(), wide("Next >").as_ptr(),
                WS_CHILD | WS_VISIBLE | WS_TABSTOP, 336, 305, 84, 26, h,
                ID_NEXT as *mut c_void, inst, ptr::null_mut());
            BACK = CreateWindowExW(0, cls.as_ptr(), wide("< Back").as_ptr(),
                WS_CHILD | WS_TABSTOP, 240, 305, 84, 26, h,
                ID_BACK as *mut c_void, inst, ptr::null_mut());
            let c = CreateWindowExW(0, cls.as_ptr(), wide("Cancel").as_ptr(),
                WS_CHILD | WS_VISIBLE | WS_TABSTOP, 428, 305, 72, 26, h,
                ID_CANCEL as *mut c_void, inst, ptr::null_mut());
            let _ = c;
            let cls = wide("Edit");
            EDIT = CreateWindowExW(WS_BORDER, cls.as_ptr(), ptr::null(),
                WS_CHILD | WS_TABSTOP | ES_AUTOHSCROLL, 184, 196, 226, 24, h,
                ID_EDIT as *mut c_void, inst, ptr::null_mut());
            let cls = wide("Button");
            BROWSE = CreateWindowExW(0, cls.as_ptr(), wide("Browse...").as_ptr(),
                WS_CHILD | WS_TABSTOP, 416, 196, 84, 24, h,
                ID_BROWSE as *mut c_void, inst, ptr::null_mut());
            let cls = wide("msctls_progress32");
            PROGRESS = CreateWindowExW(0, cls.as_ptr(), ptr::null(), WS_CHILD,
                184, 196, 316, 22, h, ID_PROGRESS as *mut c_void, inst, ptr::null_mut());
            let cls = wide("Static");
            STATUS = CreateWindowExW(0, cls.as_ptr(), ptr::null(), WS_CHILD,
                184, 228, 316, 20, h, ID_STATUS as *mut c_void, inst, ptr::null_mut());
            set_page(h, 0);
            0
        }
        WM_PAINT => { paint(h); 0 }
        WM_COMMAND => {
            let id = wp & 0xffff;
            if id == ID_CANCEL { PostQuitMessage(0); return 0; }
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
                    set_page(h, 2);
                    let target = TARGET.get().unwrap().lock().unwrap().clone();
                    match install_to(&target, true, PROGRESS, STATUS) {
                        Ok(n) => {
                            let m = wide(&format!("Installation complete. {} files installed.", n));
                            let c = wide("Bijoy Bayanno Setup");
                            MessageBoxW(h, m.as_ptr(), c.as_ptr(), 0x40);
                            set_page(h, 3);
                        }
                        Err(e) => {
                            let m = wide(&format!("Installation failed: {}", e));
                            let c = wide("Bijoy Bayanno Setup");
                            MessageBoxW(h, m.as_ptr(), c.as_ptr(), 0x10);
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

fn silent(dir: Option<PathBuf>, shortcuts: bool) -> i32 {
    let start = Instant::now();
    let target = dir.unwrap_or_else(default_dir);
    match install_to(&target, shortcuts, ptr::null_mut(), ptr::null_mut()) {
        Ok(n) => { println!("Installed {} files to {} in {} ms", n, target.display(), start.elapsed().as_millis()); 0 }
        Err(e) => { eprintln!("installation failed: {}", e); 2 }
    }
}

fn main() {
    TARGET.set(Mutex::new(default_dir())).unwrap();
    let args: Vec<String> = env::args().skip(1).collect();
    if args.iter().any(|a| a == "--help" || a == "-h") {
        println!("Bijoy Bayanno Setup");
        println!("Usage: [TARGET_DIR] [--silent] [--no-shortcuts]");
        return;
    }
    let sil = args.iter().any(|a| a == "--silent" || a == "-s");
    let no = args.iter().any(|a| a == "--no-shortcuts");
    let dir = args.iter().find(|a| !a.starts_with("--")).map(PathBuf::from);
    if sil { std::process::exit(silent(dir, !no)); }

    let icon_path = std::env::temp_dir().join("bijoybayanno-setup-icon.ico");
    let _ = std::fs::write(&icon_path, APP_ICON);
    let icon_path_w = wide(&icon_path.to_string_lossy());
    let app_icon = unsafe { LoadImageW(ptr::null_mut(), icon_path_w.as_ptr(), 1, 32, 32, 0x0000) };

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
            100, 80, 520, 380, ptr::null_mut(), ptr::null_mut(), inst, ptr::null_mut());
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
