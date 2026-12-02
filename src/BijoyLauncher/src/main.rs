// Tiny 32-bit launcher: runs on x86 and x64 Windows, picks the right build.
use std::env;
use std::ffi::c_void;
use std::path::PathBuf;
use std::ptr;

type HANDLE = *mut c_void;

#[repr(C)]
struct STARTUPINFOW {
    cb: u32, reserved: *const u16, desktop: *const u16, title: *const u16,
    x: u32, y: u32, x_size: u32, y_size: u32,
    console_flags: u32, show_window: u16, reserved2: u16,
    reserved2_ptr: *const u8, std_input: HANDLE, std_output: HANDLE, std_error: HANDLE,
}
#[repr(C)]
struct PROCESS_INFORMATION {
    process: HANDLE, thread: HANDLE, process_id: u32, thread_id: u32,
}

#[link(name = "kernel32")]
extern "system" {
    fn GetNativeSystemInfo(info: *mut SYSTEM_INFO);
    fn GetEnvironmentVariableW(name: *const u16, buf: *mut u16, size: u32) -> u32;
    fn SetEnvironmentVariableW(name: *const u16, value: *const u16) -> i32;
    fn CreateProcessW(app: *const u16, cmd: *mut u16, proc_attr: *const c_void,
        thread_attr: *const c_void, inherit: i32, flags: u32, env: *const c_void,
        cwd: *const u16, si: *const STARTUPINFOW, pi: *mut PROCESS_INFORMATION) -> i32;
}
#[repr(C)]
struct SYSTEM_INFO { arch: u16, reserved: u16, page_size: u32, min_addr: *const c_void,
    max_addr: *const c_void, active_mask: usize, processors: u32, processor_type: u32,
    level: u32, revision: u32 }

fn wide(s: &str) -> Vec<u16> { s.encode_utf16().chain(std::iter::once(0)).collect() }

fn is_x64() -> bool {
    unsafe {
        let mut info: SYSTEM_INFO = std::mem::zeroed();
        GetNativeSystemInfo(&mut info);
        // PROCESSOR_ARCHITECTURE_AMD64 = 9, IA64 = 6, ARM64 = 12
        info.arch == 9 || info.arch == 6 || info.arch == 12
    }
}

fn launch(exe: &PathBuf) -> bool {
    let mut cmd = wide(&format!("\"{}\"", exe.to_string_lossy()));
    let mut si: STARTUPINFOW = unsafe { std::mem::zeroed() };
    si.cb = std::mem::size_of::<STARTUPINFOW>() as u32;
    let mut pi: PROCESS_INFORMATION = unsafe { std::mem::zeroed() };
    let cwd = wide(&exe.parent().unwrap_or(exe).to_string_lossy());
    let arch_name = wide(if is_x64() { "AMD64" } else { "x86" });
    let arch_var = wide("PROCESSOR_ARCHITECTURE");
    let mut old_arch = [0u16; 64];
    let old_len = unsafe { GetEnvironmentVariableW(arch_var.as_ptr(), old_arch.as_mut_ptr(), 64) };
    unsafe { SetEnvironmentVariableW(arch_var.as_ptr(), arch_name.as_ptr()); }
    let ok = unsafe {
        CreateProcessW(ptr::null(), cmd.as_mut_ptr(), ptr::null(), ptr::null(), 0, 0,
            ptr::null(), cwd.as_ptr(), &si, &mut pi)
    };
    if old_len > 0 { unsafe { SetEnvironmentVariableW(arch_var.as_ptr(), old_arch.as_ptr()); } }
    else { unsafe { SetEnvironmentVariableW(arch_var.as_ptr(), ptr::null()); } }
    if ok != 0 {
        unsafe { kernel32_close(pi.thread); kernel32_close(pi.process); }
        true
    } else { false }
}

#[link(name = "kernel32")]
extern "system" {
    #[link_name = "CloseHandle"]
    fn kernel32_close(h: HANDLE) -> i32;
}

fn main() {
    let exe = env::current_exe().unwrap_or_default();
    let dir = exe.parent().unwrap_or(exe.as_path());
    let (folder, name) = if is_x64() { ("x64", "BijoyBayanno-x64.exe") } else { ("x86", "BijoyBayanno-x86.exe") };
    let target = dir.join(folder).join(name);
    if target.exists() {
        if !launch(&target) { eprintln!("failed to start {}", target.display()); }
    } else {
        eprintln!("missing {}", target.display());
    }
}
