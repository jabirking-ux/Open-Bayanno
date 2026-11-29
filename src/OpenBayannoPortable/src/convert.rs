// Pure, GUI-free conversion engine: same key tables, queue and Juk matching.
use crate::layout::Layout;
use std::collections::HashMap;

pub struct Converter<'a> {
    pub layout: &'a Layout,
    by_char: HashMap<char, (u32, bool)>,
    queue: Vec<char>,
}

impl<'a> Converter<'a> {
    pub fn new(layout: &'a Layout) -> Self {
        // Map typed Latin characters to US virtual-key codes, exactly as
        // a physical keystroke would be mapped in the original app.
        let mut by_char = HashMap::new();
        for c in b'a'..=b'z' { by_char.insert(c as char, ((c - b'a' + 65) as u32, false)); }
        for c in b'A'..=b'Z' { by_char.insert(c as char, ((c - b'A' + 65) as u32, true)); }
        for c in b'0'..=b'9' { by_char.insert(c as char, ((c - b'0' + 48) as u32, false)); }
        by_char.insert(' ', (32, false));
        for (c, vk) in [(44u8,188u8),(46,190),(47,191),(59,186),(91,219),(93,221),(45,189),(61,187),(96,192)] {
            by_char.insert(c as char, (vk as u32, false));
        }
        Converter { layout, by_char, queue: vec!['\u{2660}'; 20] }
    }

    pub fn convert(&mut self, input: &str) -> String {
        let mut out = String::new();
        for ch in input.chars() {
            if ch == '\n' || ch == '\r' || ch == '\t' { out.push(ch); continue; }
            let (vk, shift) = match self.by_char.get(&ch) { Some(v) => *v, None => { out.push(ch); continue; } };
            let slots = match self.layout.keys.get(&vk) { Some(s) => s, None => continue };
            let text = if shift {
                if !slots[3].is_empty() { &slots[3] } else { &slots[1] }
            } else if !slots[2].is_empty() { &slots[2] } else { &slots[0] };
            if text.is_empty() { continue; }
            if let Some(n) = text.strip_prefix("DeInc") {
                let n = n.parse::<usize>().unwrap_or(1).min(20);
                for _ in 0..n { out.pop(); }
                continue;
            }
            match text.as_str() {
                "Xtra" => { out.push('\u{200C}'); continue; }
                "Delay" | "MoveL" | "MoveR" => continue,
                _ => {}
            }
            for c in text.chars() {
                self.queue.push(c);
                if self.queue.len() > 20 { self.queue.remove(0); }
                let mut hit = None;
                for len in (2..=5).rev() {
                    if self.queue.len() < len { continue; }
                    let suffix: String = self.queue[self.queue.len() - len..].iter().collect();
                    if let Some(o) = self.layout.juks.get(&suffix) { hit = Some((len, o.clone())); break; }
                }
                if let Some((len, replacement)) = hit {
                    self.queue.truncate(self.queue.len() - len);
                    for r in replacement.chars() {
                        self.queue.push(r);
                        if self.queue.len() > 20 { self.queue.remove(0); }
                        out.push(r);
                    }
                } else { out.push(c); }
            }
        }
        out
    }
}