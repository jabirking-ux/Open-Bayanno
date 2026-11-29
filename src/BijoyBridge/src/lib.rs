// Native bridge used by the C# clone for layout parsing and Juk lookup.
use std::ffi::CStr;
use std::fs;
use std::os::raw::{c_char, c_int};
use std::ptr;

fn hex(s: &str) -> String {
    s.encode_utf16().map(|u| format!("{:04X}", u)).collect()
}
fn unhex(h: &str) -> String {
    let mut out = String::new();
    let mut i = 0;
    while i + 4 <= h.len() {
        if let Ok(v) = u32::from_str_radix(&h[i..i + 4], 16) {
            if let Some(c) = char::from_u32(v) { out.push(c); }
        }
        i += 4;
    }
    out
}
fn tag(text: &str, name: &str) -> Option<String> {
    let open = format!("<{}>", name);
    let close = format!("</{}>", name);
    let a = text.find(&open)? + open.len();
    let b = text[a..].find(&close)? + a;
    Some(text[a..b].trim().to_string())
}
fn attr(block: &str, name: &str) -> Option<String> {
    let needle = format!("{}=\"", name);
    let a = block.find(&needle)? + needle.len();
    let b = block[a..].find('\"')? + a;
    Some(block[a..b].to_string())
}

#[no_mangle]
pub extern "C" fn rs_version() -> *const c_char {
    b"BijoyBridge 1.0\0".as_ptr() as *const c_char
}

#[no_mangle]
pub unsafe extern "C" fn rs_parse_layout(path: *const c_char, out: *mut c_char, cap: c_int) -> c_int {
    if path.is_null() || out.is_null() || cap <= 0 { return -1; }
    let p = match CStr::from_ptr(path).to_str() { Ok(s) => s, Err(_) => return -1 };
    let xml = match fs::read_to_string(p) { Ok(s) => s, Err(_) => return -1 };
    let name = tag(&xml, "Name").unwrap_or_default();
    let icon = tag(&xml, "IconName").unwrap_or_default();
    let sid = match xml.find("<Shortcut>") {
        Some(a) => match xml[a..].find("</Shortcut>") { Some(b) => (a, a + b), None => return -1 },
        None => return -1,
    };
    let s = &xml[sid.0..sid.1];
    let alt = tag(s, "Alt").as_deref() == Some("True");
    let ctrl = tag(s, "Ctrl").as_deref() == Some("True");
    let shift = tag(s, "Shift").as_deref() == Some("True");
    let vk = tag(s, "KeyCode").and_then(|v| v.parse::<u32>().ok()).unwrap_or(0);
    let mut blob = String::new();
    blob.push_str("N\t"); blob.push_str(&hex(&name)); blob.push('\n');
    blob.push_str("I\t"); blob.push_str(&hex(&icon)); blob.push('\n');
    blob.push_str(&format!("S\t{}\t{}\t{}\t{}\n", alt as u8, ctrl as u8, shift as u8, vk));
    let mut rest = xml.as_str();
    while let Some(pos) = rest.find("<Key ") {
        let block = &rest[pos..];
        let end = match block.find("</Key>") { Some(e) => e, None => break };
        let block = &block[..end + 6];
        if let Some(k) = attr(block, "KeyCode").and_then(|v| v.parse::<u32>().ok()) {
            let n = tag(block, "Normal").unwrap_or_default();
            let sh = tag(block, "Shift").unwrap_or_default();
            let no = attr(block, "Normal_Option").unwrap_or_default();
            let so = attr(block, "Shift_Option").unwrap_or_default();
            blob.push_str(&format!("K\t{}\t{}\t{}\t{}\t{}\n", k, hex(&n), hex(&sh), hex(&no), hex(&so)));
        }
        rest = &rest[pos + end + 6..];
    }
    let mut rest = xml.as_str();
    while let Some(pos) = rest.find("<Juk>") {
        let block = &rest[pos..];
        let end = match block.find("</Juk>") { Some(e) => e, None => break };
        let block = &block[..end + 6];
        let seq = tag(block, "Seq").unwrap_or_default();
        let val = tag(block, "Out").unwrap_or_default();
        blob.push_str(&format!("J\t{}\t{}\n", hex(&seq), hex(&val)));
        rest = &rest[pos + end + 6..];
    }
    if blob.len() + 1 > cap as usize { return -1; }
    ptr::copy_nonoverlapping(blob.as_ptr() as *const c_char, out, blob.len());
    *out.add(blob.len()) = 0;
    blob.len() as c_int
}

#[no_mangle]
pub unsafe extern "C" fn rs_juk_get(blob: *const c_char, key: *const u16, key_len: c_int,
                                    out: *mut u16, out_cap: c_int) -> c_int {
    if blob.is_null() || key.is_null() || key_len <= 0 { return 0; }
    let text = match CStr::from_ptr(blob).to_str() { Ok(s) => s, Err(_) => return 0 };
    let slice = std::slice::from_raw_parts(key, key_len as usize);
    let needle: String = slice.iter().map(|&u| char::from_u32(u as u32).unwrap_or('\u{FFFD}')).collect();
    for line in text.split('\n') {
        if !line.starts_with("J\t") { continue; }
        let f: Vec<&str> = line.split('\t').collect();
        if f.len() < 3 { continue; }
        if unhex(f[1]) == needle {
            let value = unhex(f[2]);
            if out.is_null() { return 1; }
            let units: Vec<u16> = value.encode_utf16().collect();
            if units.len() > out_cap as usize { return -1; }
            ptr::copy_nonoverlapping(units.as_ptr(), out, units.len());
            return units.len() as c_int;
        }
    }
    0
}
// ---- additional parts moved out of the C# clone ----

#[repr(C)]
#[derive(Clone, Copy)]
struct KeyBdInput32 {
    w_vk: u16, w_scan: u16, dw_flags: u32, time: u32, extra: usize,
}
#[repr(C)]
union InputUnion32 { ki: KeyBdInput32, raw: [u8; 24] }
#[repr(C)]
struct Input32 { typ: u32, u: InputUnion32 }
#[link(name = "user32")]
extern "system" { fn SendInput(count: u32, inputs: *const Input32, size: u32) -> u32; }

#[no_mangle]
pub unsafe extern "C" fn rs_send_unicode(scan: i16, keyup: c_int) -> c_int {
    let flags = 0x0004u32 | if keyup != 0 { 0x0002 } else { 0 };
    let i = Input32 { typ: 1, u: InputUnion32 { ki: KeyBdInput32 {
        w_vk: 0, w_scan: scan as u16, dw_flags: flags, time: 0, extra: 0 } } };
    if SendInput(1, &i, std::mem::size_of::<Input32>() as u32) == 0 { 0 } else { 1 }
}

#[no_mangle]
pub unsafe extern "C" fn rs_reque(que: *const u16, que_len: c_int, add: *const u16, add_len: c_int,
                                  out: *mut u16, out_cap: c_int) -> c_int {
    if que.is_null() || add.is_null() || out.is_null() { return -1; }
    let mut v: Vec<u16> = std::slice::from_raw_parts(que, que_len.max(0) as usize).to_vec();
    v.extend_from_slice(std::slice::from_raw_parts(add, add_len.max(0) as usize));
    if v.len() > 20 { v.drain(0..v.len() - 20); }
    if v.len() > out_cap as usize { return -1; }
    std::ptr::copy_nonoverlapping(v.as_ptr(), out, v.len());
    v.len() as c_int
}

#[no_mangle]
pub unsafe extern "C" fn rs_encrypt(input: *const c_char, out: *mut c_char, cap: c_int) -> c_int {
    if input.is_null() || out.is_null() || cap <= 0 { return -1; }
    let text = match CStr::from_ptr(input).to_str() { Ok(s) => s, Err(_) => return -1 };
    let reversed: String = text.chars().rev().flat_map(|c| c.to_lowercase()).collect();
    let chars: Vec<char> = reversed.chars().collect();
    let mut acc = String::new();
    let mut j = 0i64;
    for i in 0..chars.len() {
        j += 2;
        let code = chars[i] as i64 + j;
        let mut folded = code.to_string();
        while folded.len() != 1 {
            let first = folded.chars().next().unwrap().to_digit(10).unwrap_or(0) as i64;
            let last = folded.chars().last().unwrap().to_digit(10).unwrap_or(0) as i64;
            folded = (first + last).to_string();
        }
        acc.push_str(&folded);
    }
    let half = (acc.len() as f64 / 2.0).round() as usize;
    let left: String = acc.chars().take(half).collect();
    let right: String = acc.chars().skip(half).collect();
    let result: String = right.chars().rev().chain(left.chars().rev()).collect();
    if result.len() + 1 > cap as usize { return -1; }
    std::ptr::copy_nonoverlapping(result.as_ptr() as *const c_char, out, result.len());
    *out.add(result.len()) = 0;
    result.len() as c_int
}

#[no_mangle]
pub unsafe extern "C" fn rs_define_key(input: *const c_char) -> c_int {
    if input.is_null() { return 0; }
    let s = match CStr::from_ptr(input).to_str() { Ok(v) => v, Err(_) => return 0 };
    if let Some(n) = s.strip_prefix('F') {
        if let Ok(v) = n.parse::<i32>() { if (1..=12).contains(&v) { return 111 + v; } }
    }
    0
}
// ---- more parts moved out of the C# clone ----

#[no_mangle]
pub unsafe extern "C" fn rs_send_text(text: *const u16, len: c_int) -> c_int {
    if text.is_null() || len <= 0 { return 0; }
    let units = std::slice::from_raw_parts(text, len as usize);
    for &u in units {
        rs_send_unicode(u as i16, 0);
        rs_send_unicode(u as i16, 1);
    }
    1
}

#[no_mangle]
pub unsafe extern "C" fn rs_shortcut_match(blob: *const c_char, vk: c_int, ctrl: c_int,
                                           alt: c_int, shift: c_int, out_id: *mut c_int) -> c_int {
    if blob.is_null() { return 0; }
    let text = match CStr::from_ptr(blob).to_str() { Ok(s) => s, Err(_) => return 0 };
    for line in text.split('\n') {
        if !line.starts_with("C\t") { continue; }
        let f: Vec<&str> = line.split('\t').collect();
        if f.len() < 6 { continue; }
        let id = f[1].parse::<c_int>().unwrap_or(-1);
        let a = f[2] == "1"; let c = f[3] == "1"; let sh = f[4] == "1";
        let key = f[5].parse::<c_int>().unwrap_or(-1);
        if key == vk && (c as c_int) == ctrl && (a as c_int) == alt && (sh as c_int) == shift {
            if !out_id.is_null() { *out_id = id; }
            return 1;
        }
    }
    0
}

type WPARAM = usize;
type LPARAM = isize;
type LRESULT = isize;
#[link(name = "user32")]
extern "system" {
    fn ReleaseCapture() -> i32;
    fn SendMessageW(hwnd: *mut std::os::raw::c_void, msg: u32, wp: WPARAM, lp: LPARAM) -> LRESULT;
}
#[no_mangle]
pub extern "C" fn rs_drag(hwnd: isize) {
    unsafe { ReleaseCapture(); SendMessageW(hwnd as *mut std::os::raw::c_void, 0x00A1, 2, 0); }
}