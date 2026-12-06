mod phonetic;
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
fn unescape_xml(s: &str) -> String {
    if !s.contains('&') {
        return s.to_string();
    }
    s.replace("&lt;", "<")
        .replace("&gt;", ">")
        .replace("&quot;", "\"")
        .replace("&apos;", "'")
        .replace("&amp;", "&")
}
fn tag(text: &str, name: &str) -> Option<String> {
    let open = format!("<{}>", name);
    let close = format!("</{}>", name);
    let a = text.find(&open)? + open.len();
    let b = text[a..].find(&close)? + a;
    Some(unescape_xml(text[a..b].trim()))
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
struct KeyBdInput {
    w_vk: u16, w_scan: u16, dw_flags: u32, time: u32, extra: usize,
}
// Win32 INPUT: the union is 24 bytes on x86 and 32 bytes on x64 because
// dwExtraInfo is ULONG_PTR. The old fixed 24-byte union gave the wrong
// cbSize on x64, so size it per target here.
#[cfg(target_pointer_width = "32")]
#[repr(C)]
union InputUnion { ki: KeyBdInput, raw: [u8; 24] }
#[cfg(target_pointer_width = "32")]
#[repr(C)]
struct Input { typ: u32, u: InputUnion }
#[cfg(target_pointer_width = "64")]
#[repr(C)]
union InputUnion { ki: KeyBdInput, raw: [u8; 32] }
#[cfg(target_pointer_width = "64")]
#[repr(C)]
struct Input { typ: u32, u: InputUnion }
#[link(name = "user32")]
extern "system" { fn SendInput(count: u32, inputs: *const Input, size: u32) -> u32; }

/// The single SendInput primitive. Unicode text, VK arrows/backspaces and the
/// original DoKeyBoardA(UNICODE, 8) erasures all go through this wire format.
unsafe fn send_input_raw(w_vk: u16, w_scan: u16, flags: u32) -> c_int {
    let i = Input { typ: 1, u: InputUnion { ki: KeyBdInput {
        w_vk, w_scan, dw_flags: flags, time: 0, extra: 0 } } };
    if SendInput(1, &i, std::mem::size_of::<Input>() as u32) == 0 { 0 } else { 1 }
}

#[no_mangle]
pub unsafe extern "C" fn rs_send_unicode(scan: i16, keyup: c_int) -> c_int {
    let flags = 0x0004u32 | if keyup != 0 { 0x0002 } else { 0 };
    send_input_raw(0, scan as u16, flags)
}

unsafe fn send_vk(vk: i16, keyup: bool) {
    send_input_raw(vk as u16, 0, if keyup { 0x0002 } else { 0 });
}

unsafe fn send_unicode_backspaces(n: usize) {
    // Use standard VK_BACK so Chrome, Edge, Electron, and modern apps process erasures reliably.
    for _ in 0..n {
        send_vk(8, false);
        send_vk(8, true);
    }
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

unsafe fn send_text_units(units: &[u16]) -> c_int {
    for &u in units {
        rs_send_unicode(u as i16, 0);
        rs_send_unicode(u as i16, 1);
    }
    1
}

#[no_mangle]
pub unsafe extern "C" fn rs_send_text(text: *const u16, len: c_int) -> c_int {
    if text.is_null() || len <= 0 { return 0; }
    send_text_units(std::slice::from_raw_parts(text, len as usize))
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

// ---- conversion engine: moved out of C# modKeyboard -----------------------
// The C# hook callback only marshals the key stroke into rs_convert_call and
// replays the returned op stream (SendKey / SendInput). All queue, juk,
// shortcut, delay and slot decisions live here.
use std::sync::atomic::{AtomicIsize, Ordering};
use std::sync::Mutex;

const OP_TEXT: u16 = 0xE000;      // OP_TEXT, len, [utf16 units] -> C# SendKey
const OP_VK: u16 = 0xE001;        // OP_VK, vk -> down+up via DoKeyBoardA(0, vk)
const OP_UNI_BS: u16 = 0xE002;    // OP_UNI_BS, count -> unicode backspaces
const OP_SHORTCUT: u16 = 0xE003;  // OP_SHORTCUT, layout id, toggle flag
const OP_HANDLED: u16 = 0xE004;   // consumed key with no output (Delay branch)
const QUE_SEED: u16 = 0x2660;     // '♠' -- 20-char queue seed
const ZWNJ: u16 = 0x200C;

#[derive(Default)]
struct ConvState {
    que: Vec<u16>,
    delay_key: bool,
    delay_timer: i32,
    delay_out: Vec<u16>,
    last_delay_out: Vec<u16>,
    flag_left: bool,
}
static CONV_STATE: Mutex<ConvState> = Mutex::new(ConvState {
    que: Vec::new(),
    delay_key: false,
    delay_timer: 0,
    delay_out: Vec::new(),
    last_delay_out: Vec::new(),
    flag_left: false,
});

#[derive(Clone)]
struct KeyRow { vk: i32, slots: [Vec<u16>; 4] }
#[derive(Clone)]
struct JukRow { seq: Vec<u16>, val: Vec<u16> }
#[derive(Clone)]
struct ShortcutRow { id: i32, alt: bool, ctrl: bool, shift: bool, vk: i32 }

fn units_to_string(u: &[u16]) -> String {
    u.iter().map(|&x| char::from_u32(x as u32).unwrap_or('\u{FFFD}')).collect()
}

// Blob format (same wire format used by rs_parse_layout, plus C lines):
//   C\tid\talt\tctrl\tshift\tvk\n
//   K\tvk\thex(normal)\thex(shift)\thex(normal_opt)\thex(shift_opt)\n
//   J\thex(seq)\thex(out)\n
fn parse_conv_blob(text: &str) -> (Vec<ShortcutRow>, Vec<KeyRow>, Vec<JukRow>) {
    let mut sc = Vec::new();
    let mut keys = Vec::new();
    let mut juks = Vec::new();
    for line in text.split('\n') {
        let f: Vec<&str> = line.trim_end_matches('\r').split('\t').collect();
        if f[0] == "C" && f.len() >= 6 {
            sc.push(ShortcutRow {
                id: f[1].parse().unwrap_or(-1),
                alt: f[2] == "1", ctrl: f[3] == "1", shift: f[4] == "1",
                vk: f[5].parse().unwrap_or(-1),
            });
        } else if f[0] == "K" && f.len() >= 6 {
            let mut slots = [Vec::new(), Vec::new(), Vec::new(), Vec::new()];
            for i in 0..4 { slots[i] = unhex(f[i + 2]).encode_utf16().collect(); }
            keys.push(KeyRow { vk: f[1].parse().unwrap_or(-1), slots });
        } else if f[0] == "J" && f.len() >= 3 {
            juks.push(JukRow {
                seq: unhex(f[1]).encode_utf16().collect(),
                val: unhex(f[2]).encode_utf16().collect(),
            });
        }
    }
    (sc, keys, juks)
}

fn reque(que: &mut Vec<u16>, add: &[u16]) {
    que.extend_from_slice(add);
    if que.len() > 20 { let n = que.len() - 20; que.drain(0..n); }
}

// VB Strings.Right(que, n): n>=len returns the whole string, n<=0 returns "".
fn right(que: &[u16], n: i32) -> Vec<u16> {
    if n <= 0 { return Vec::new(); }
    let n = n as usize;
    if n >= que.len() { que.to_vec() } else { que[que.len() - n..].to_vec() }
}

struct Ops { buf: Vec<u16> }
impl Ops {
    fn text(&mut self, s: &[u16]) {
        if s.is_empty() || s.len() > u16::MAX as usize { return; }
        self.buf.push(OP_TEXT);
        self.buf.push(s.len() as u16);
        self.buf.extend_from_slice(s);
    }
    fn vk(&mut self, vk: i32) { self.buf.push(OP_VK); self.buf.push(vk as u16); }
    fn uni_bs(&mut self, n: i32) {
        if n <= 0 { return; }
        self.buf.push(OP_UNI_BS);
        self.buf.push(n as u16);
    }
    fn shortcut(&mut self, id: i32, toggle: bool) {
        self.buf.push(OP_SHORTCUT);
        self.buf.push(id as u16);
        self.buf.push(if toggle { 1 } else { 0 });
    }
    fn handled(&mut self) { self.buf.push(OP_HANDLED); }
}

unsafe fn write_units(v: &[u16], out: *mut u16, cap: c_int) -> c_int {
    if out.is_null() { return v.len() as c_int; }
    let n = v.len().min(cap.max(0) as usize);
    ptr::copy_nonoverlapping(v.as_ptr(), out, n);
    v.len() as c_int
}

unsafe fn finish(st: &ConvState, ops: &Ops, out: *mut u16, out_cap: c_int,
                 out_que: *mut u16, que_cap: c_int) -> c_int {
    let n = write_units(&ops.buf, out, out_cap);
    if n < 0 || (n as usize) > out_cap.max(0) as usize { return -2; }
    write_units(&st.que, out_que, que_cap);
    if (st.que.len() as c_int) < que_cap { *out_que.add(st.que.len()) = 0; }
    n
}

unsafe fn seed_queue(st: &mut ConvState, que_in: *const u16, que_len: c_int) {
    if st.que.is_empty() && !que_in.is_null() && que_len > 0 {
        st.que = std::slice::from_raw_parts(que_in, que_len as usize).to_vec();
    }
    if st.que.is_empty() { st.que = vec![QUE_SEED; 20]; }
    if st.que.len() > 20 { let n = st.que.len() - 20; st.que.drain(0..n); }
}

/// The conversion decision itself. Shared verbatim by both exports; it only
/// mutates Rust-owned state and appends ops, never injects input.
fn convert_key(
    vk: c_int, shift: c_int, ctrl: c_int, alt: c_int,
    shortcuts: &[ShortcutRow], keys: &[KeyRow], juks: &[JukRow],
    st: &mut ConvState, selected_index: c_int,
) -> Ops {
    let mut ops = Ops { buf: Vec::new() };
    // Shortcut evaluation (modifier state is checked here, not in C#).
    if let Some(sc) = shortcuts.iter().find(|s| {
        s.vk == vk && (s.ctrl as c_int) == ctrl && (s.alt as c_int) == alt && (s.shift as c_int) == shift
    }) {
        let toggle = selected_index == sc.id + 1;
        // Original semantics: activation reseeds the queue, toggle-off does not;
        // delay bookkeeping is left untouched in both cases.
        if !toggle { st.que = vec![QUE_SEED; 20]; }
        ops.shortcut(sc.id, toggle);
        return ops;
    }

    let mut flag = false;
    if ctrl == 0 && alt == 0 && !keys.is_empty() {
        if vk == 8 { reque(&mut st.que, &[QUE_SEED]); }
        if vk == 13 { reque(&mut st.que, &['\r' as u16, '\n' as u16]); }
        if vk == 32 && shift == 0 && ctrl == 0 && alt == 0 {
            reque(&mut st.que, &[b' ' as u16]);
            return ops;
        }

        if let Some(k) = keys.iter().find(|k| k.vk == vk) {
            flag = true;
            let (token, raw_out): (&Vec<u16>, &Vec<u16>) = if shift != 0 {
                (&k.slots[3], &k.slots[1])  // Shift_Option token, Shift output
            } else {
                (&k.slots[2], &k.slots[0])  // Normal_Option token, Normal output
            };
            let dag_override = vec![0x2020u16];
            let at_word_start = st.que.is_empty()
                || matches!(st.que.last().copied(), Some(0x0020) | Some(0x000A) | Some(0x000D) | Some(QUE_SEED));
            let out_slot: &Vec<u16> = if raw_out.as_slice() == [0x2021] && at_word_start {
                &dag_override
            } else {
                raw_out
            };
            let token_s = units_to_string(token);
            let is_deinc = token_s.starts_with("DeInc");
            let is_movel = token_s == "MoveL" || token_s == "MoveR";
            let is_delay = token_s == "Delay";
            let is_xtra = token_s == "Xtra";
            let is_bksp = token_s == "Bksp";

            if is_deinc {
                if !st.delay_key && st.delay_timer == 4 {
                    st.delay_key = true;
                    let digit = token_s.chars().last().and_then(|c| c.to_digit(10)).unwrap_or(0) as i32;
                    st.delay_timer = 4 + digit;
                    ops.vk(8); // DeInc: inject a virtual-key backspace
                }
            } else if is_bksp {
                ops.vk(8); // Bksp: single virtual-key backspace
            } else if is_movel {
                ops.vk(if token_s == "MoveR" { 39 } else { 37 });
                st.flag_left = true;
            }

            if is_delay {
                if st.delay_timer == 5 { st.last_delay_out = st.delay_out.clone(); }
                st.delay_key = true;
                st.delay_timer = 5;
                st.delay_out = out_slot.clone();
                reque(&mut st.que, out_slot);
            } else {
                let text2 = out_slot.clone();
                if st.flag_left {
                    // Que = Right(Left(Que, Len-2) + text2 + Right(Que,2), 20)
                    let n = st.que.len();
                    let left = if n >= 2 { st.que[..n - 2].to_vec() } else { Vec::new() };
                    let tail = if n >= 2 { st.que[n - 2..].to_vec() } else { st.que.clone() };
                    let mut v = left;
                    v.extend_from_slice(&text2);
                    v.extend_from_slice(&tail);
                    if v.len() > 20 { let d = v.len() - 20; v.drain(0..d); }
                    st.que = v;
                } else {
                    reque(&mut st.que, &text2);
                }
                ops.text(&text2);
                if st.delay_timer > 0 { st.delay_timer -= 1; }
            }

            if is_movel {
                // Restore the caret: MoveL uses left then right, MoveR the reverse.
                ops.vk(if token_s == "MoveR" { 37 } else { 39 });
                st.flag_left = false;
            }
            if is_xtra {
                reque(&mut st.que, &[ZWNJ]);
            }
        }

        // Juk replacement: 5 -> 2 suffix order, same as the original loop.
        if !juks.is_empty() {
            let mut num5: i32 = 5;
            loop {
                let text2 = right(&st.que, num5);
                if let Some(j) = juks.iter().find(|j| j.seq == text2) {
                    if st.delay_timer == 5 { num5 -= 1; }
                    if st.delay_timer == 3 { st.last_delay_out.clear(); st.delay_out.clear(); }
                    if text2.contains(&ZWNJ) { num5 -= 1; }
                    // The old Thread.Sleep(10) only throttled injected keys;
                    // SendInput ordering is unchanged, so no sleep is needed.
                    ops.uni_bs(num5);
                    let out_text = j.val.clone();
                    if !out_text.ends_with(&st.last_delay_out) {
                        if st.delay_key && !st.last_delay_out.is_empty() && st.delay_timer == 5 {
                            st.delay_key = false;
                            ops.text(&st.last_delay_out);
                            st.last_delay_out.clear();
                        } else if st.delay_key && st.delay_timer == 4 {
                            st.delay_key = false;
                            ops.text(&st.delay_out);
                            st.delay_out.clear();
                        }
                    } else {
                        st.last_delay_out.clear();
                        if st.delay_timer == 4 {
                            ops.text(&st.delay_out);
                            st.delay_out.clear();
                        }
                    }
                    if st.delay_timer == 5 && st.delay_key { st.delay_key = false; }
                    ops.text(&out_text);
                    reque(&mut st.que, &out_text);
                    st.delay_key = false;
                    st.delay_timer = 0;
                }
                num5 -= 1;
                if num5 < 2 { break; }
            }
        }

        if st.delay_key && st.delay_timer == 4 {
            let tail = st.delay_out.clone();
            reque(&mut st.que, &tail);
            ops.text(&tail);
            st.delay_key = false;
        }
    }

    if flag { ops.handled(); }
    ops
}

/// Legacy op-stream export, kept for existing callers and parity tests.
/// Returns the number of UTF-16 units written to `out` (negative on failure).
#[no_mangle]
pub unsafe extern "C" fn rs_convert_call(
    vk: c_int, shift: c_int, ctrl: c_int, alt: c_int,
    blob: *const c_char,
    que_in: *const u16, que_len: c_int,
    selected_index: c_int,
    out: *mut u16, out_cap: c_int,
    out_que: *mut u16, que_cap: c_int,
) -> c_int {
    if blob.is_null() || out.is_null() || out_que.is_null() { return -1; }
    let text = match CStr::from_ptr(blob).to_str() { Ok(s) => s, Err(_) => return -1 };
    let (shortcuts, keys, juks) = parse_conv_blob(text);
    if text.starts_with("P\t1\n") {
        // Check layout shortcuts first so Ctrl+Alt+F/B/V/P still switch layouts.
        if let Some(sc) = shortcuts.iter().find(|sc| sc.vk == vk && sc.ctrl == (ctrl != 0) && sc.alt == (alt != 0) && sc.shift == (shift != 0)) { let id = sc.id; let toggle = selected_index == id + 1; if true {
            phonetic::reset();
            let ui = format!("S{}{}", id, if toggle { '1' } else { '0' });
            let ui_units: Vec<u16> = ui.encode_utf16().collect();
            if 2 + ui_units.len() > out_cap.max(0) as usize { return -2; }
            *out_que.add(0) = 0;
            ptr::copy_nonoverlapping(ui_units.as_ptr(), out_que.add(1), ui_units.len());
            *out_que.add(1 + ui_units.len()) = 0;
            return 1;
        } }
        if ctrl != 0 || alt != 0 {
            phonetic::reset();
            *out_que.add(0) = 0;
            *out_que.add(1) = 0;
            return 0;
        }
        let mut ops = Ops { buf: Vec::new() };
        let mut handled = false;
        if let Ok(mut pst) = phonetic::PHONETIC_STATE.lock() {
            if vk == 8 {
                if !pst.raw.is_empty() {
                    pst.raw.pop();
                    let new_bn: Vec<u16> = phonetic::transliterate(&pst.raw).encode_utf16().collect();
                    let common = pst.out.iter().zip(new_bn.iter()).take_while(|(a, b)| a == b).count();
                    let bs = pst.out.len() - common;
                    for _ in 0..bs { ops.vk(8); }
                    if common < new_bn.len() { ops.text(&new_bn[common..]); }
                    pst.out = new_bn;
                    handled = true;
                }
            } else if let Some(ch) = phonetic::vk_to_ascii(vk, shift != 0) {
                pst.raw.push(ch);
                let new_bn: Vec<u16> = phonetic::transliterate(&pst.raw).encode_utf16().collect();
                let common = pst.out.iter().zip(new_bn.iter()).take_while(|(a, b)| a == b).count();
                let bs = pst.out.len() - common;
                for _ in 0..bs { ops.vk(8); }
                if common < new_bn.len() { ops.text(&new_bn[common..]); }
                pst.out = new_bn;
                handled = true;
            } else {
                pst.raw.clear();
                pst.out.clear();
            }
        }
        if handled { execute_ops(&ops); }
        *out_que.add(0) = 0;
        *out_que.add(1) = 0;
        return if handled { 1 } else { 0 };
    }
    let mut st = match CONV_STATE.lock() { Ok(g) => g, Err(p) => p.into_inner() };
    seed_queue(&mut st, que_in, que_len);
    let ops = convert_key(vk, shift, ctrl, alt, &shortcuts, &keys, &juks, &mut st, selected_index);
    finish(&st, &ops, out, out_cap, out_que, que_cap)
}

/// Runs all non-UI ops through the same SendInput primitives used by the old
/// C# replay loop. OP_SHORTCUT is deliberately left for the caller (WinForms).
unsafe fn execute_ops(ops: &Ops) {
    let b = &ops.buf;
    let mut i = 0usize;
    while i < b.len() {
        match b[i] {
            OP_TEXT => {
                let len = b[i + 1] as usize;
                if i + 2 + len <= b.len() { send_text_units(&b[i + 2..i + 2 + len]); }
                i += 2 + len;
            }
            OP_VK => {
                let vk = b[i + 1] as i16;
                send_vk(vk, false);
                send_vk(vk, true);
                i += 2;
            }
            OP_UNI_BS => {
                send_unicode_backspaces(b[i + 1] as usize);
                i += 2;
            }
            OP_SHORTCUT => { i += 3; } // UI: C# sets comLayouts.SelectedIndex
            OP_HANDLED => { i += 1; }
            _ => break,
        }
    }
}

/// Single entry point for the low-level keyboard hook. Conversion, queue,
/// delay state and every injected keystroke happen here; only UI work crosses
/// back to C#.
///
/// `out_que` receives two NUL-terminated UTF-16 strings back to back: the
/// (max 20 units) queue, then the UI op string (empty or `S<id><toggle>`,
/// where toggle is '0'/'1'). The c_int return is 1 when the key is consumed,
/// 0 when it should pass to the next hook, negative on failure.
#[no_mangle]
pub unsafe extern "C" fn rs_process_key(
    vk: c_int, shift: c_int, ctrl: c_int, alt: c_int,
    blob: *const c_char,
    que_ptr: *const u16, que_len: c_int,
    selected_index: c_int,
    out_que: *mut u16, out_cap: c_int,
) -> c_int {
    if blob.is_null() || out_que.is_null() || out_cap < 2 { return -1; }
    let text = match CStr::from_ptr(blob).to_str() { Ok(s) => s, Err(_) => return -1 };
    let (shortcuts, keys, juks) = parse_conv_blob(text);
    let mut st = match CONV_STATE.lock() { Ok(g) => g, Err(p) => p.into_inner() };
    seed_queue(&mut st, que_ptr, que_len);
    let ops = convert_key(vk, shift, ctrl, alt, &shortcuts, &keys, &juks, &mut st, selected_index);

    // Build the UI-only op string and the handled flag from the same ops that
    // are about to be injected. No text/VK/backspace op ever reaches C#.
    let mut ui = String::new();
    let mut handled = false;
    let mut j = 0usize;
    while j < ops.buf.len() {
        match ops.buf[j] {
            OP_TEXT => { handled = true; j += 2 + ops.buf[j + 1] as usize; }
            OP_VK => { j += 2; }
            OP_UNI_BS => { j += 2; }
            OP_SHORTCUT => {
                handled = true;
                let id = ops.buf[j + 1] as i32;
                let toggle = ops.buf[j + 2] != 0;
                if id >= 0 { ui = format!("S{}{}", id, if toggle { '1' } else { '0' }); }
                j += 3;
            }
            OP_HANDLED => { handled = true; j += 1; }
            _ => break,
        }
    }
    let ui_units: Vec<u16> = ui.encode_utf16().collect();
    let que_snapshot = st.que.clone();
    drop(st); // never hold the state mutex while calling SendInput

    if que_snapshot.len() + 1 + ui_units.len() + 1 > out_cap.max(0) as usize { return -2; }

    execute_ops(&ops);

    let mut at = 0usize;
    ptr::copy_nonoverlapping(que_snapshot.as_ptr(), out_que.add(at), que_snapshot.len());
    at += que_snapshot.len();
    *out_que.add(at) = 0;
    at += 1;
    if !ui_units.is_empty() {
        ptr::copy_nonoverlapping(ui_units.as_ptr(), out_que.add(at), ui_units.len());
        at += ui_units.len();
    }
    *out_que.add(at) = 0;
    if handled { 1 } else { 0 }
}
// Extended shortcut matcher: also reports whether the shortcut would toggle
// the current layout off (selected_index == id + 1).
#[no_mangle]
pub unsafe extern "C" fn rs_shortcut_match_ex(
    blob: *const c_char, vk: c_int, ctrl: c_int, alt: c_int, shift: c_int,
    selected_index: c_int, out_id: *mut c_int, out_toggle: *mut c_int,
) -> c_int {
    if blob.is_null() { return 0; }
    let text = match CStr::from_ptr(blob).to_str() { Ok(s) => s, Err(_) => return 0 };
    let (shortcuts, _, _) = parse_conv_blob(text);
    if let Some(s) = shortcuts.iter().find(|s| {
        s.vk == vk && (s.ctrl as c_int) == ctrl && (s.alt as c_int) == alt && (s.shift as c_int) == shift
    }) {
        if !out_id.is_null() { *out_id = s.id; }
        if !out_toggle.is_null() { *out_toggle = (selected_index == s.id + 1) as c_int; }
        return 1;
    }
    0
}

// Delay-state accessors. C# no longer stores any of this state.
#[no_mangle] pub extern "C" fn rs_delay_key_get() -> c_int {
    CONV_STATE.lock().map(|s| s.delay_key as c_int).unwrap_or(0)
}
#[no_mangle] pub extern "C" fn rs_delay_key_set(v: c_int) {
    if let Ok(mut s) = CONV_STATE.lock() { s.delay_key = v != 0; }
}
#[no_mangle] pub extern "C" fn rs_delay_timer_get() -> c_int {
    CONV_STATE.lock().map(|s| s.delay_timer).unwrap_or(0)
}
#[no_mangle] pub extern "C" fn rs_delay_timer_set(v: c_int) {
    if let Ok(mut s) = CONV_STATE.lock() { s.delay_timer = v; }
}
#[no_mangle] pub unsafe extern "C" fn rs_delay_out_get(out: *mut u16, cap: c_int) -> c_int {
    match CONV_STATE.lock() { Ok(s) => write_units(&s.delay_out, out, cap), Err(_) => 0 }
}
#[no_mangle] pub unsafe extern "C" fn rs_delay_out_set(text: *const u16, len: c_int) {
    if let Ok(mut s) = CONV_STATE.lock() {
        if text.is_null() || len <= 0 { s.delay_out.clear(); return; }
        s.delay_out = std::slice::from_raw_parts(text, len as usize).to_vec();
    }
}
#[no_mangle] pub unsafe extern "C" fn rs_last_delay_out_get(out: *mut u16, cap: c_int) -> c_int {
    match CONV_STATE.lock() { Ok(s) => write_units(&s.last_delay_out, out, cap), Err(_) => 0 }
}
#[no_mangle] pub unsafe extern "C" fn rs_last_delay_out_set(text: *const u16, len: c_int) {
    if let Ok(mut s) = CONV_STATE.lock() {
        if text.is_null() || len <= 0 { s.last_delay_out.clear(); return; }
        s.last_delay_out = std::slice::from_raw_parts(text, len as usize).to_vec();
    }
}

// ---- event-driven foreground watcher --------------------------------------
static FG_HOOK: AtomicIsize = AtomicIsize::new(0);
static FG_HWND: AtomicIsize = AtomicIsize::new(0);

#[link(name = "user32")]
extern "system" {
    fn SetWinEventHook(event_min: u32, event_max: u32, hmod: *mut std::os::raw::c_void,
        callback: Option<unsafe extern "system" fn(isize, u32, usize, i32, i32, u32, u32)>,
        id_process: u32, id_thread: u32, flags: u32) -> isize;
    fn UnhookWinEvent(hook: isize) -> i32;
}

unsafe extern "system" fn on_foreground(_hook: isize, _event: u32, hwnd: usize,
                                        _id_object: i32, _id_child: i32,
                                        _thread: u32, _time: u32) {
    FG_HWND.store(hwnd as isize, Ordering::SeqCst);
}

/// Idempotent: installs SetWinEventHook(EVENT_SYSTEM_FOREGROUND, OUTOFCONTEXT).
#[no_mangle] pub extern "C" fn rs_install_foreground_watcher() -> c_int {
    if FG_HOOK.load(Ordering::SeqCst) != 0 { return 1; }
    unsafe {
        let h = SetWinEventHook(0x0003, 0x0003, std::ptr::null_mut(),
                                Some(on_foreground), 0, 0, 0);
        if h == 0 { return 0; }
        FG_HOOK.store(h, Ordering::SeqCst);
    }
    1
}

#[no_mangle] pub extern "C" fn rs_remove_foreground_watcher() -> c_int {
    let h = FG_HOOK.swap(0, Ordering::SeqCst);
    if h != 0 { unsafe { UnhookWinEvent(h); } }
    FG_HWND.store(0, Ordering::SeqCst);
    1
}

/// Atomic take: returns the newest foreground HWND and clears the slot.
#[no_mangle] pub extern "C" fn rs_take_foreground_hwnd() -> isize {
    FG_HWND.swap(0, Ordering::SeqCst)
}




// ---- UI theme decisions moved into Rust ----
#[no_mangle]
pub extern "C" fn rs_theme_resolve(mode: c_int, system_light: c_int) -> c_int {
    // 0 = Light, 1 = Dark, 2 = System
    if mode == 2 { if system_light != 0 { 0 } else { 1 } } else if mode == 1 { 1 } else { 0 }
}

#[no_mangle]
pub extern "C" fn rs_theme_color(slot: c_int, dark: c_int) -> u32 {
    // 0 = window back, 1 = control back, 2 = text, 3 = top bar back
    let d = dark != 0;
    match (slot, d) {
        (0, true) => 0x00202328,       // R32 G35 B40 as 0x00RRGGBB handled by caller
        (0, false) => 0x002F4F4F,
        (1, true) => 0x00303438,
        (1, false) => 0x00C0C0C0,
        (2, true) => 0x00EBEEEF,
        (2, false) => 0x00000000,
        (3, true) => 0x00282320,
        (3, false) => 0x004F4F2F,
        _ => 0,
    }
}
