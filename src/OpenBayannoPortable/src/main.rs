mod convert;
mod layout;

use convert::Converter;
use std::env;
use std::fs;
use std::io::{self, Read, Write};
use std::path::PathBuf;

fn layout_dir() -> PathBuf {
    let exe = env::current_exe().unwrap_or_default();
    let dir = exe.parent().unwrap_or(exe.as_path()).join("Layouts");
    if dir.is_dir() { dir } else { PathBuf::from("Layouts") }
}

fn main() {
    let args: Vec<String> = env::args().skip(1).collect();
    let layouts = layout::load_all(&layout_dir());
    if layouts.is_empty() {
        eprintln!("No layout XML files found in Layouts/");
        std::process::exit(2);
    }
    if args.iter().any(|a| a == "--list" || a == "-l") {
        for (i, l) in layouts.iter().enumerate() {
            println!("{}: {}", i, l.name);
        }
        return;
    }
    if args.iter().any(|a| a == "--help" || a == "-h") {
        println!("Open Bayanno portable converter");
        println!("Usage: openbayanno-portable [options] [TEXT]");
        println!("  --list              list available layouts");
        println!("  --layout NAME       select layout (substring, default: first)");
        println!("  --file PATH         read input from file");
        println!("  --out PATH          write result to file instead of stdout");
        println!("  --text TEXT         use TEXT as input");
        return;
    }
    let mut selected = 0usize;
    let mut input_file: Option<String> = None;
    let mut output_file: Option<String> = None;
    let mut inline: Option<String> = None;
    let mut rest: Vec<String> = Vec::new();
    let mut i = 0;
    while i < args.len() {
        match args[i].as_str() {
            "--layout" => {
                if i + 1 >= args.len() { eprintln!("--layout needs a name"); std::process::exit(2); }
                let q = args[i + 1].to_lowercase();
                if let Some((n, _)) = layouts.iter().enumerate().find(|(_, l)| l.name.to_lowercase().contains(&q)) {
                    selected = n;
                } else { eprintln!("Unknown layout: {}", args[i + 1]); std::process::exit(2); }
                i += 2;
            }
            "--file" => { if i + 1 >= args.len() { std::process::exit(2); } input_file = Some(args[i + 1].clone()); i += 2; }
            "--out" => { if i + 1 >= args.len() { std::process::exit(2); } output_file = Some(args[i + 1].clone()); i += 2; }
            "--text" => { if i + 1 >= args.len() { std::process::exit(2); } inline = Some(args[i + 1].clone()); i += 2; }
            _ => { rest.push(args[i].clone()); i += 1; }
        }
    }
    let input = if let Some(p) = input_file {
        fs::read_to_string(p).unwrap_or_else(|e| { eprintln!("read error: {}", e); std::process::exit(2); })
    } else if let Some(t) = inline { t }
    else if !rest.is_empty() { rest.join(" ") }
    else {
        let mut s = String::new();
        io::stdin().read_to_string(&mut s).ok();
        s
    };
    let mut converter = Converter::new(&layouts[selected]);
    let result = converter.convert(&input);
    if let Some(p) = output_file {
        if let Err(e) = fs::write(p, result.as_bytes()) { eprintln!("write error: {}", e); std::process::exit(2); }
    } else {
        io::stdout().write_all(result.as_bytes()).ok();
    }
}
