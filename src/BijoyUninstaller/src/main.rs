// Small NSIS-style uninstaller for Open Bayanno.
use std::env;
use std::ffi::c_void;
use std::fs;
use std::path::{Path, PathBuf};
use std::ptr;

type HWND = *mut c_void;
type WPARAM = usize;
type LPARAM = isize;
type LRESULT = isize;

#[repr(C)] struct RECT { left: i32, top: i32, right: i32, bottom: i32 }
#[repr(C)] struct PAINTSTRUCT { hdc: *mut c_void, erase: i32, rc: RECT, restore: i32, inc: i32, reserved: [u8; 32] }
#[repr(C)] struct WNDCLASSEXW {
    cb: u32, style: u32,
    proc: Option<unsafe extern "system" fn(HWND,u32,WPARAM,LPARAM)->LRESULT>,
    ce: i32, we: i32, inst: *mut c_void, icon: *mut c_void, cursor: *mut c_void,
    bg: *mut c_void, menu: *const u16, cls: *const u16, icon_sm: *mut c_void,
}
#[repr(C)] struct MSG { hwnd: HWND, msg: u32, wp: WPARAM, lp: LPARAM, time: u32, x: i32, y: i32 }
#[repr(C)] struct STARTUPINFOW {
    cb: u32, reserved: *const u16, desktop: *const u16, title: *const u16,
    x: u32, y: u32, x_size: u32, y_size: u32,
    flags: u32, show: u16, res2: u16, res2p: *const u8,
    input: *mut c_void, output: *mut c_void, error: *mut c_void,
}
#[repr(C)] struct PROCESS_INFORMATION { process: *mut c_void, thread: *mut c_void, pid: u32, tid: u32 }

#[link(name="user32")] extern "system" {
    fn RegisterClassExW(w:*const WNDCLASSEXW)->u16;
    fn CreateWindowExW(ex:u32,cls:*const u16,name:*const u16,style:u32,x:i32,y:i32,w:i32,h:i32,
        parent:HWND,menu:*mut c_void,inst:*mut c_void,param:*mut c_void)->HWND;
    fn ShowWindow(h:HWND,c:i32)->i32; fn UpdateWindow(h:HWND)->i32;
    fn GetMessageW(m:*mut MSG,h:HWND,min:u32,max:u32)->i32;
    fn TranslateMessage(m:*const MSG)->i32; fn DispatchMessageW(m:*const MSG)->LRESULT;
    fn DefWindowProcW(h:HWND,m:u32,w:WPARAM,l:LPARAM)->LRESULT;
    fn PostQuitMessage(c:i32); fn InvalidateRect(h:HWND,r:*const RECT,e:i32)->i32;
    fn GetWindowRect(h:HWND,r:*mut RECT)->i32;
    fn BeginPaint(h:HWND,p:*mut PAINTSTRUCT)->*mut c_void; fn EndPaint(h:HWND,p:*const PAINTSTRUCT)->i32;
fn FillRect(dc:*mut c_void,r:*const RECT,b:*mut c_void)->i32;
fn DrawTextW(dc:*mut c_void,t:*const u16,l:i32,r:*mut RECT,f:u32)->i32;
fn MessageBoxW(h:HWND,t:*const u16,c:*const u16,ty:u32)->i32;
fn SetWindowRgn(h:HWND,r:*mut c_void,redraw:i32)->i32;
}
#[link(name="gdi32")] extern "system" {
    fn CreateSolidBrush(c:u32)->*mut c_void;
    fn DeleteObject(o:*mut c_void)->i32;
    fn CreateFontW(h:i32,w:i32,e:i32,o:i32,wt:i32,it:u32,u:u32,s:u32,cs:u32,op:u32,cl:u32,q:u32,p:u32,n:*const u16)->*mut c_void;
    fn SelectObject(dc:*mut c_void,o:*mut c_void)->*mut c_void;
    fn SetBkMode(dc:*mut c_void,m:i32)->i32;
    fn SetTextColor(dc:*mut c_void,c:u32)->u32;
    fn CreateRoundRectRgn(x1:i32,y1:i32,x2:i32,y2:i32,w:i32,h:i32)->*mut c_void;
}
#[link(name="kernel32")] extern "system" {
    fn GetModuleHandleW(n:*const u16)->*mut c_void;
    fn CreateProcessW(app:*const u16,cmd:*mut u16,pa:*const c_void,ta:*const c_void,inherit:i32,
        flags:u32,env:*const c_void,cwd:*const u16,si:*const STARTUPINFOW,pi:*mut PROCESS_INFORMATION)->i32;
    fn CloseHandle(h:*mut c_void)->i32;
}

const WM_CREATE:u32=1; const WM_COMMAND:u32=0x0111; const WM_DESTROY:u32=2; const WM_PAINT:u32=0x000F;
const WS_CHILD:u32=0x4000_0000; const WS_VISIBLE:u32=0x1000_0000; const WS_TABSTOP:u32=0x0001_0000;
const ID_YES:usize=1001; const ID_NO:usize=1002;
static mut DONE:bool=false;

fn wide(s:&str)->Vec<u16>{s.encode_utf16().chain(std::iter::once(0)).collect()}

fn remove_all(target:&Path)->Result<(),String>{
    if target.exists(){ fs::remove_dir_all(target).map_err(|e|e.to_string())?; }
    if let Ok(p)=env::var("USERPROFILE"){
        let d=Path::new(&p).join("Desktop");
        for n in ["Bijoy Bayanno.lnk","Uninstall Open Bayanno.lnk"] { let _=fs::remove_file(d.join(n)); }
    }
    if let Ok(p)=env::var("APPDATA"){
        let d=Path::new(&p).join("Microsoft").join("Windows").join("Start Menu").join("Programs");
        for n in ["Bijoy Bayanno.lnk","Uninstall Open Bayanno.lnk"] { let _=fs::remove_file(d.join(n)); }
    }
    let ps="$k='HKCU:\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\Open Bayanno'; if(Test-Path $k){Remove-Item -Recurse -Force $k}";
    let _=std::process::Command::new("powershell").args(["-NoProfile","-ExecutionPolicy","Bypass","-Command",ps]).output();
    Ok(())
}

fn run_cleanup(target:&Path)->i32{
    match remove_all(target){
        Ok(_)=>0,
        Err(e)=>{ eprintln!("could not remove all files: {}",e); 2 }
    }
}

unsafe fn spawn_cleanup(target:&Path){
    let exe=env::current_exe().unwrap_or_default();
    let tmp=env::temp_dir().join("bbclean.exe");
    if fs::copy(&exe,&tmp).is_err(){ return; }
    let mut cmd=wide(&format!("\"{}\" --cleanup \"{}\" --silent",tmp.to_string_lossy(),target.to_string_lossy()));
    let si:STARTUPINFOW=std::mem::zeroed(); let mut pi:PROCESS_INFORMATION=std::mem::zeroed();
    let cwd=wide(&tmp.parent().unwrap_or(&tmp).to_string_lossy());
    if CreateProcessW(ptr::null(),cmd.as_mut_ptr(),ptr::null(),ptr::null(),0,0,ptr::null(),cwd.as_ptr(),&si,&mut pi)!=0{
        CloseHandle(pi.thread); CloseHandle(pi.process);
    }
}

unsafe extern "system" fn proc(h:HWND,msg:u32,wp:WPARAM,_lp:LPARAM)->LRESULT{
    match msg{
        WM_CREATE=>{
            let inst=GetModuleHandleW(ptr::null()); let cls=wide("Button");
            CreateWindowExW(0,cls.as_ptr(),wide("Yes").as_ptr(),WS_CHILD|WS_VISIBLE|WS_TABSTOP,60,142,90,28,h,ID_YES as *mut c_void,inst,ptr::null_mut());
            CreateWindowExW(0,cls.as_ptr(),wide("No").as_ptr(),WS_CHILD|WS_VISIBLE|WS_TABSTOP,166,142,90,28,h,ID_NO as *mut c_void,inst,ptr::null_mut());
            0
        }
        WM_PAINT=>{
            let mut ps:PAINTSTRUCT=std::mem::zeroed(); let dc=BeginPaint(h,&mut ps);
            let brush=CreateSolidBrush(0x00F7F7F7); FillRect(dc,&ps.rc,brush); DeleteObject(brush);
            let font=CreateFontW(-16,0,0,0,400,0,0,0,0,0,0,0,0,wide("Segoe UI").as_ptr());
            let old=SelectObject(dc,font); SetBkMode(dc,1); SetTextColor(dc,0);
            let mut r=RECT{left:24,top:24,right:376,bottom:100};
            let title=wide("Remove Open Bayanno?\n\nThis deletes the installed folder and both shortcuts.");
            DrawTextW(dc,title.as_ptr(),-1,&mut r,0);
            SelectObject(dc,old); DeleteObject(font); EndPaint(h,&ps); 0
        }
        WM_COMMAND=>{
            let id=wp&0xffff;
            if id==ID_NO{PostQuitMessage(0);return 0}
            if id==ID_YES{
                let exe=env::current_exe().unwrap_or_default();
                let target=exe.parent().unwrap_or(&exe).to_path_buf();
                spawn_cleanup(&target); PostQuitMessage(0); return 0;
            }
            0
        }
        WM_DESTROY=>{PostQuitMessage(0);0}
        _=>DefWindowProcW(h,msg,wp,_lp)
    }
}

fn main(){
    let args:Vec<String>=env::args().skip(1).collect();
    if args.iter().any(|a|a=="--help"){
        println!("Bijoy Bayanno Uninstaller"); println!("Usage: Uninstall.exe [--cleanup DIR --silent]"); return;
    }
    let mut silent=false; let mut cleanup:Option<PathBuf>=None; let mut i=0;
    while i<args.len(){
        if args[i]=="--silent"{silent=true;i+=1}
        else if args[i]=="--cleanup"{ if i+1<args.len(){cleanup=Some(PathBuf::from(&args[i+1]));i+=2}else{i+=1} }
        else{i+=1}
    }
    if let Some(p)=cleanup{
        let me=env::current_exe().unwrap_or_default();
        if me.starts_with(&p){ unsafe { spawn_cleanup(&p); } return; }
        std::process::exit(run_cleanup(&p));
    }
    if silent{
        let exe=env::current_exe().unwrap_or_default();
        std::process::exit(run_cleanup(exe.parent().unwrap_or(&exe)));
    }
    unsafe{
        let inst=GetModuleHandleW(ptr::null()); let cls=wide("BijoyUninstallerWindow");
        let mut wc=WNDCLASSEXW{cb:std::mem::size_of::<WNDCLASSEXW>() as u32,style:0,proc:Some(proc),ce:0,we:0,inst,
            icon:ptr::null_mut(),cursor:ptr::null_mut(),bg:(6usize) as *mut c_void,menu:ptr::null(),cls:cls.as_ptr(),icon_sm:ptr::null_mut()};
        RegisterClassExW(&wc);
        let title=wide("Uninstall Open Bayanno");
        let h=CreateWindowExW(0,cls.as_ptr(),title.as_ptr(),0x00C0_0000,200,150,400,210,ptr::null_mut(),ptr::null_mut(),inst,ptr::null_mut());
        let rgn=CreateRoundRectRgn(0,0,400,210,20,20); if !rgn.is_null(){SetWindowRgn(h,rgn,1);}
        ShowWindow(h,5); UpdateWindow(h);
        let mut m:MSG=std::mem::zeroed(); while GetMessageW(&mut m,ptr::null_mut(),0,0)>0{TranslateMessage(&m);DispatchMessageW(&m);}
        let _=&mut wc;
    }
}
