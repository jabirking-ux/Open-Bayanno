use std::sync::Mutex;

#[derive(Default)]
pub struct PhoneticState {
    pub raw: String,
    pub out: Vec<u16>,
}

pub static PHONETIC_STATE: Mutex<PhoneticState> = Mutex::new(PhoneticState {
    raw: String::new(),
    out: Vec::new(),
});

pub fn reset() {
    if let Ok(mut st) = PHONETIC_STATE.lock() {
        st.raw.clear();
        st.out.clear();
    }
}

/// Maps a Win32 VK + Shift state to an ASCII character for phonetic typing.
pub fn vk_to_ascii(vk: i32, shift: bool) -> Option<char> {
    if (65..=90).contains(&vk) {
        let base = (vk as u8) as char;
        return Some(if shift { base } else { base.to_ascii_lowercase() });
    }
    if (48..=57).contains(&vk) {
        if !shift {
            return Some((vk as u8) as char);
        }
        return match vk {
            54 => Some('^'), // Shift+6 = ^ (chandrabindu)
            _ => None,
        };
    }
    match vk {
        190 if !shift => Some('.'), // . -> dari
        186 if shift => Some(':'),  // : -> bisarga
        192 if !shift => Some('`'), // ` -> hasanta/khanda-ta helper
        _ => None,
    }
}

#[derive(Clone, Copy, PartialEq, Eq)]
enum PrevKind {
    None,
    Vowel,
    Consonant,
}

/// Transliterates a Latin phonetic word into Bengali Unicode (Avro-style).
pub fn transliterate(input: &str) -> String {
    let b = input.as_bytes();
    let mut out = String::new();
    let mut i = 0usize;
    let mut prev = PrevKind::None;

    while i < b.len() {
        let rem = &input[i..];

        // Digits & punctuation
        if b[i].is_ascii_digit() {
            let d = (b[i] - b'0') as u32;
            if let Some(ch) = char::from_u32(0x09E6 + d) {
                out.push(ch);
            }
            prev = PrevKind::None;
            i += 1;
            continue;
        }
        if b[i] == b'.' {
            out.push('।');
            prev = PrevKind::None;
            i += 1;
            continue;
        }
        if b[i] == b':' {
            out.push('ঃ');
            prev = PrevKind::None;
            i += 1;
            continue;
        }
        if b[i] == b'^' {
            out.push('ঁ');
            prev = PrevKind::None;
            i += 1;
            continue;
        }
        if b[i] == b'`' {
            out.push('্');
            prev = PrevKind::None;
            i += 1;
            continue;
        }

        // Vowels (longest match first)
        let vowel: Option<(usize, &str, &str)> = if rem.starts_with("rri") {
            Some((3, "ঋ", "ৃ"))
        } else if rem.starts_with("aa") {
            Some((2, "আ", "া"))
        } else if rem.starts_with("ee") || rem.starts_with("ii") {
            Some((2, "ঈ", "ী"))
        } else if rem.starts_with("oo") || rem.starts_with("uu") {
            Some((2, "ঊ", "ূ"))
        } else if rem.starts_with("oi") {
            Some((2, "ঐ", "ৈ"))
        } else if rem.starts_with("ou") {
            Some((2, "ঔ", "ৌ"))
        } else if rem.starts_with("ri") {
            Some((2, "ঋ", "ৃ"))
        } else if b[i] == b'o' {
            Some((1, "অ", ""))
        } else if b[i] == b'a' {
            Some((1, "আ", "া"))
        } else if b[i] == b'i' {
            Some((1, "ই", "ি"))
        } else if b[i] == b'I' {
            Some((1, "ঈ", "ী"))
        } else if b[i] == b'u' {
            Some((1, "উ", "ু"))
        } else if b[i] == b'U' {
            Some((1, "ঊ", "ূ"))
        } else if b[i] == b'e' {
            Some((1, "এ", "ে"))
        } else if b[i] == b'O' {
            Some((1, "ও", "ো"))
        } else {
            None
        };

        if let Some((len, indep, kar)) = vowel {
            if prev == PrevKind::Consonant {
                out.push_str(kar);
            } else {
                out.push_str(indep);
            }
            prev = PrevKind::Vowel;
            i += len;
            continue;
        }

        // Special standalone/post-consonant sequences
        if rem.starts_with("ng") {
            // Anusvara (e.g. bangla -> বাংলা)
            out.push('ং');
            prev = PrevKind::None;
            i += 2;
            continue;
        }
        if rem.starts_with("t`") {
            out.push('ৎ');
            prev = PrevKind::None;
            i += 2;
            continue;
        }

        // Consonants (longest match first)
        let cons: Option<(usize, &str)> = if rem.starts_with("chh") {
            Some((3, "ছ"))
        } else if rem.starts_with("ksh") || rem.starts_with("kkh") {
            Some((3, "ক্ষ"))
        } else if rem.starts_with("kh") {
            Some((2, "খ"))
        } else if rem.starts_with("gh") {
            Some((2, "ঘ"))
        } else if rem.starts_with("Ng") {
            Some((2, "ঙ"))
        } else if rem.starts_with("ch") {
            Some((2, "চ"))
        } else if rem.starts_with("jh") {
            Some((2, "ঝ"))
        } else if rem.starts_with("NG") {
            Some((2, "ঞ"))
        } else if rem.starts_with("Th") {
            Some((2, "ঠ"))
        } else if rem.starts_with("Dh") {
            Some((2, "ঢ"))
        } else if rem.starts_with("th") {
            Some((2, "থ"))
        } else if rem.starts_with("dh") {
            Some((2, "ধ"))
        } else if rem.starts_with("ph") {
            Some((2, "ফ"))
        } else if rem.starts_with("bh") {
            Some((2, "ভ"))
        } else if rem.starts_with("sh") {
            Some((2, "শ"))
        } else if rem.starts_with("Sh") {
            Some((2, "ষ"))
        } else if rem.starts_with("Rh") {
            Some((2, "ঢ়"))
        } else {
            match b[i] {
                b'k' => Some((1, "ক")),
                b'g' => Some((1, "গ")),
                b'c' => Some((1, "চ")),
                b'C' => Some((1, "ছ")),
                b'j' => Some((1, "জ")),
                b'T' => Some((1, "ট")),
                b'D' => Some((1, "ড")),
                b'N' => Some((1, "ণ")),
                b't' => Some((1, "ত")),
                b'd' => Some((1, "দ")),
                b'n' => Some((1, "ন")),
                b'p' => Some((1, "প")),
                b'f' => Some((1, "ফ")),
                b'b' => Some((1, "ব")),
                b'v' => Some((1, "ভ")),
                b'm' => Some((1, "ম")),
                b'z' => Some((1, "য")),
                b'r' => Some((1, "র")),
                b'l' => Some((1, "ল")),
                b'S' => Some((1, "শ")),
                b's' => Some((1, "স")),
                b'h' => Some((1, "হ")),
                b'R' => Some((1, "ড়")),
                b'y' | b'Y' => Some((1, "য়")),
                _ => None,
            }
        };

        if let Some((len, txt)) = cons {
            if prev == PrevKind::Consonant {
                out.push('্');
            }
            out.push_str(txt);
            prev = PrevKind::Consonant;
            i += len;
            continue;
        }

        // Unknown char: pass through literally
        if let Some(ch) = rem.chars().next() {
            out.push(ch);
            prev = PrevKind::None;
            i += ch.len_utf8();
        } else {
            break;
        }
    }

    out
}

#[cfg(test)]
mod tests {
    use super::transliterate;

    #[test]
    fn sentence_ami_banglay_gaan_gai() {
        assert_eq!(transliterate("ami"), "আমি");
        assert_eq!(transliterate("banglay"), "বাংলায়");
        assert_eq!(transliterate("gaan"), "গান");
        assert_eq!(transliterate("gai"), "গাই");
    }

    #[test]
    fn common_words_and_conjuncts() {
        assert_eq!(transliterate("bangladesh"), "বাংলাদেশ");
        assert_eq!(transliterate("amar"), "আমার");
        assert_eq!(transliterate("tumi"), "তুমি");
        assert_eq!(transliterate("kotha"), "কথা");
        assert_eq!(transliterate("shOnar"), "শোনার");
        assert_eq!(transliterate("bhalObasa"), "ভালোবাসা");
        assert_eq!(transliterate("valObasa"), "ভালোবাসা");
        assert_eq!(transliterate("Dhaka"), "ঢাকা");
        assert_eq!(transliterate("chhobi"), "ছবি");
        assert_eq!(transliterate("shokti"), "শক্তি");
        assert_eq!(transliterate("anondo"), "আনন্দ");
        assert_eq!(transliterate("prothom"), "প্রথম");
        assert_eq!(transliterate("kshoma"), "ক্ষমা");
        assert_eq!(transliterate("kkhota"), "ক্ষতা");
        assert_eq!(transliterate("boishakh"), "বৈশাখ");
        assert_eq!(transliterate("nouka"), "নৌকা");
        assert_eq!(transliterate("kriShi"), "কৃষি");
        assert_eq!(transliterate("1952."), "১৯৫২।");
    }
}
