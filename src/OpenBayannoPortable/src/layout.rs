use std::collections::HashMap;
use std::fs;
use std::path::Path;

#[derive(Debug, Clone)]
pub struct Layout {
    pub name: String,
    pub shortcut: (bool, bool, bool, u32), // alt, ctrl, shift, keycode
    pub keys: HashMap<u32, [String; 4]>,
    pub juks: HashMap<String, String>,
}

fn unescape(s: &str) -> String {
    s.replace("&amp;", "&").replace("&lt;", "<").replace("&gt;", ">")
        .replace("&quot;", "\"").replace("&apos;", "'")
}
fn tag(text: &str, name: &str) -> Option<String> {
    let open = format!("<{}>", name);
    let close = format!("</{}>", name);
    let a = text.find(&open)? + open.len();
    let b = text[a..].find(&close)? + a;
    Some(unescape(text[a..b].trim()))
}
fn attr(block: &str, name: &str) -> Option<String> {
    let needle = format!("{}=\"", name);
    let a = block.find(&needle)? + needle.len();
    let b = block[a..].find('\"')? + a;
    Some(unescape(&block[a..b]))
}
pub fn load_layout(path: &Path) -> Option<Layout> {
    let xml = fs::read_to_string(path).ok()?;
    let name = tag(&xml, "Name").unwrap_or_default();
    let s = { let a = xml.find("<Shortcut>")?; let b = xml[a..].find("</Shortcut>")? + a; &xml[a..b] };
    let shortcut = (
        tag(s, "Alt").as_deref() == Some("True"),
        tag(s, "Ctrl").as_deref() == Some("True"),
        tag(s, "Shift").as_deref() == Some("True"),
        tag(s, "KeyCode").and_then(|v| v.parse().ok()).unwrap_or(0),
    );
    let mut keys = HashMap::new();
    let mut juks = HashMap::new();
    let mut rest = xml.as_str();
    while let Some(pos) = rest.find("<Key ") {
        let block = &rest[pos..];
        let end = block.find("</Key>")?;
        let block = &block[..end + 6];
        if let Some(vk) = attr(block, "KeyCode").and_then(|v| v.parse().ok()) {
            keys.insert(vk, [
                tag(block, "Normal").unwrap_or_default(),
                tag(block, "Shift").unwrap_or_default(),
                attr(block, "Normal_Option").unwrap_or_default(),
                attr(block, "Shift_Option").unwrap_or_default(),
            ]);
        }
        rest = &rest[pos + end + 6..];
    }
    let mut rest = xml.as_str();
    while let Some(pos) = rest.find("<Juk>") {
        let block = &rest[pos..];
        let end = block.find("</Juk>")?;
        let block = &block[..end + 6];
        let seq = tag(block, "Seq").unwrap_or_default();
        let out = tag(block, "Out").unwrap_or_default();
        if !seq.is_empty() { juks.insert(seq, out); }
        rest = &rest[pos + end + 6..];
    }
    Some(Layout { name, shortcut, keys, juks })
}
pub fn load_all(dir: &Path) -> Vec<Layout> {
    let mut files: Vec<_> = match fs::read_dir(dir) {
        Ok(rd) => rd.filter_map(|e| e.ok().map(|e| e.path()))
            .filter(|p| p.extension().map(|x| x == "xml").unwrap_or(false)).collect(),
        Err(_) => Vec::new(),
    };
    files.sort();
    files.iter().filter_map(|p| load_layout(p)).collect()
}
