#!/usr/bin/env node
// Generates _analysis/ui-spec.md from recovered evidence. Read-only on all inputs.
const fs = require("fs");
const path = require("path");
const crypto = require("crypto");
const ROOT = "C:\\Users\\User\\Documents\\Open Bayanno";
const UI = path.join(ROOT, "_assets\\raw\\ui");
const IL = path.join(ROOT, "_assets\\raw\\il");
const ART = JSON.parse(fs.readFileSync(path.join(ROOT, "_rea\\managed-artifact.json"), "utf8"));
const MEMFILE = JSON.parse(fs.readFileSync(path.join(ROOT, "_rea\\managed-members.json"), "utf8"));
const MEM = MEMFILE.normalized_result;
const PEFILE = JSON.parse(fs.readFileSync(path.join(ROOT, "_rea\\pe-resources.json"), "utf8"));
const PE = PEFILE.normalized_result;
const ID_ART = ART.evidence_id, ID_MEM = MEMFILE.evidence_id, ID_PE = PEFILE.evidence_id;
const RES = ART.normalized_result.resources;
const forms = ["frmMain","frmSplash","frmOptions","frmLayoutCreator","frmRegistration","frmDlg","frmDictionary","myButton"];
const methodByForm = {};
for (const m of MEM.methods) if (m.name === "InitializeComponent") methodByForm[m.declaring_type.split(".").pop()] = m;
const dump = fs.readFileSync(path.join(ROOT, "_assets\\raw\\decoded-dump.txt"), "utf8").split(/\r?\n/);
const eventsTxt = fs.readFileSync(path.join(UI, "events.txt"), "utf8").split(/\r?\n/).slice(1);
const extra = fs.readFileSync(path.join(UI, "ui-extra.txt"), "utf8").split(/\r?\n/);
const zorder = {};
for (const l of extra) { const m = l.match(/^(frm\w+|myButton) \((\d+)\): (.*)$/); if (m) zorder[m[1]] = m[3].split(", ").map(s => s.replace(/^\d+:/, "")); }
function q(s) { return String(s === undefined ? "" : s).replace(/\|/g, "\\|").replace(/\r?\n/g, " "); }
function table(headers, rows) {
  if (!rows.length) return "_none recovered_\n";
  let s = "| " + headers.join(" | ") + " |\n|" + headers.map(() => " --- ").join("|") + "|\n";
  for (const r of rows) s += "| " + r.map(q).join(" | ") + " |\n";
  return s;
}
function readUI(form) { return JSON.parse(fs.readFileSync(path.join(UI, "BijoyBayanno." + form + "__InitializeComponent.json"), "utf8")); }
function hashFile(p) { return crypto.createHash("sha256").update(fs.readFileSync(p)).digest("hex"); }
let md = "";
md += "# UI forensic specification - BijoyBayanno.exe\n\n";
md += "## 0. Scope, provenance and limits\n\n";
md += "- Target: C:\\Program Files (x86)\\Ananda Computers\\Bijoy_Bayanno\\BijoyBayanno.exe, SHA-256 " + ART.subject.digest.sha256 + " (PE32 x86, .NET Framework 4.5, IL-only). The executable was NOT launched.\n";
md += "- Evidence bundles: managed artifact " + ID_ART + "; managed members " + ID_MEM + "; PE resources " + ID_PE + ".\n";
md += "- Method bodies were decoded statically from raw IL bytes using REA body offsets/sizes and token/string maps; see _tools/il-disasm.js and _assets/raw/il/*.il.txt. Every property assignment is backed by an IL offset (IL@nnn) relative to that method body.\n";
md += "- .resources blobs were extracted at CLR resource RVA 0x" + ART.normalized_result.pe.cli.resources_rva.toString(16) + " (file offset 1104) and decoded with System.Resources.ResourceReader; see _tools/dump-dotnet-resources.js, _tools/ResDump.cs, _assets/raw/managed-resources/, _assets/raw/decoded/.\n\n";
md += "> LIMIT - observed != rendered. All values below are static observations of designer/initializer code and resource blobs. They do NOT prove runtime appearance: DPI scaling (AutoScaleMode=Font), Windows theme/visual styles, font substitution, GDI+ decoding, user registry state (HKCU\\SOFTWARE\\BijoyBayanno\\Options), window movement by drag handlers, or code executed in Load/Tick handlers can change what is actually painted. Values labelled INFERRED are symbolic interpretations of numeric enum constants (e.g. Dock=5 -> Fill), not separately observed text.\n\n";
md += "## 1. Resource inventory (observed)\n\n";
md += table(["embedded resource","bytes","SHA-256 of blob","file offset (length prefix / data)"], RES.map(r => [r.name, r.data_length, r.data_sha256, (1104 + r.declared_offset) + " / " + (1108 + r.declared_offset)]));
md += "\nEmpty designer resources (myButton, frmDlg, frmDictionary) contain only an empty ResourceReader header: no designer-set images. Form icons/images are in the per-form blobs; reusable bitmaps/icons are in BijoyBayanno.Resources.resources.\n\n";
let imgRows = [];
let cur = "";
for (const l of dump) {
  let m = l.match(/=== FILE (.+?) ===/); if (m) { cur = m[1]; continue; }
  m = l.match(/--- ENTRY key="(.+?)" type=(.+)/);
  if (m) { imgRows.push({ file: cur, key: m[1], type: m[2], dim: "", bytes: "", sha: "" }); continue; }
  if (!imgRows.length) continue;
  const last = imgRows[imgRows.length - 1];
  m = l.match(/prop Size=\{Width=(\d+), Height=(\d+)\}/); if (m) last.dim = m[1] + "x" + m[2];
  m = l.match(/IMAGE-> (.+?) len=(\d+) sha256=([0-9a-f]+)/); if (m) { last.bytes = m[2]; last.sha = m[3]; last.out = path.basename(m[1]); }
}
md += "### 1.1 Decoded images and icons\n\n";
md += table(["resource","entry key","runtime type","observed size","decoded file","bytes","SHA-256 of decoded bytes"], imgRows.filter(x => x.sha).map(x => [x.file, x.key, x.type, x.dim, x.out, x.bytes, x.sha]));
md += "\nSizes above are Image.Size/Icon.Size reported by GDI+ during read-only decoding, not on-screen control sizes.\n\n";
md += "### 1.2 PE icon resources (observed, " + ID_PE + ")\n\n";
md += table(["type/name/id","payload file offset","bytes","SHA-256"], PE.resources.map(r => ["type=" + r.type.id + " name=" + r.name.id + " lang=" + r.language.id, r.payload.location.offset, r.payload.location.bytes, r.payload.sha256]));
const ig = PE.icon_groups[0];
md += "\nIcon group (RT_GROUP_ICON id 32512) entries: " + ig.images.map(i => i.width + "x" + i.height + "/" + i.bit_count + "bpp (id " + i.resource_id + ", " + i.declared_bytes + " B)").join(", ") + ".\n\n";
md += "### 1.3 Installed sibling assets (hashes computed read-only)\n\n";
const idir = "C:\\Program Files (x86)\\Ananda Computers\\Bijoy_Bayanno";
let assetRows = [];
for (const f of fs.readdirSync(idir)) { const p = path.join(idir, f); if (fs.statSync(p).isFile()) assetRows.push([f, fs.statSync(p).size, hashFile(p)]); }
for (const f of fs.readdirSync(path.join(idir, "Icons"))) { const p = path.join(idir, "Icons", f); if (fs.statSync(p).isFile() && /\.ico$/i.test(f)) assetRows.push(["Icons\\" + f, fs.statSync(p).size, hashFile(p)]); }
md += table(["file","bytes","SHA-256"], assetRows);
md += "\nLayouts\\*.xml are runtime data (layout definitions), not compiled UI; not decoded here.\n\n";
md += "## 2. Numeric enum legend (INFERRED from standard WinForms values)\n\n";
md += table(["property","value","meaning"], [
 ["FormBorderStyle","0","None"],["FormBorderStyle","1","FixedSingle"],["FormBorderStyle","3","FixedDialog"],["FormBorderStyle","5","SizableToolWindow"],
 ["StartPosition","1","CenterScreen"],["StartPosition","4","WindowsDefaultLocation"],
 ["DockStyle","0","None"],["DockStyle","5","Fill"],["AnchorStyles","0","None"],["AnchorStyles","10","Top | Bottom"],
 ["DialogResult","2","Cancel"],["PictureBoxSizeMode","4","Zoom"],["AutoScaleMode","1","Font"],
 ["BackgroundImageLayout","0","Tile"],["BackgroundImageLayout","3","Stretch"],
 ["TextAlign / ImageAlign","2","Center"],["TextAlign / ImageAlign","16","MiddleLeft"],
 ["TextImageRelation","4","ImageBeforeText"],["ToolTipIcon / BalloonTipIcon","1","Info"],
 ["FlatStyle","0","Flat"],["ImeMode","0","NoControl"],["CharacterCasing","1","Upper"],["SizeGripStyle","2","Hide"],
 ["Font ctor args","name, size, style(0=Regular), unit(3=Point), charset(0)","VB designer Font constructor"]
]);
md += "\nFont shorthand: Font(X, n, 0, 3, 0) = family X, size n pt, style Regular, GraphicsUnit.Point(3), GdiCharSet 0. OBSERVED numbers; style/unit names INFERRED.\n\n";
for (const form of forms) {
  const j = readUI(form), mi = methodByForm[form];
  const resName = "BijoyBayanno." + form + ".resources";
  const res = RES.find(r => r.name === resName);
  md += "## Form/type: BijoyBayanno." + form + "\n\n";
  md += "- Initializer method: " + mi.token + " (InitializeComponent), RVA 0x" + mi.rva.toString(16) + ", IL bytes " + mi.body.il_size + ", IL SHA-256 " + mi.body.il_sha256 + " (" + ID_MEM + ").\n";
  if (res) md += "- Designer resources: " + resName + ", " + res.data_length + " B, SHA-256 " + res.data_sha256 + ".\n";
  const fields = MEM.fields.filter(f => f.declaring_type === "BijoyBayanno." + form && f.name !== "__ENCList" && f.name !== "components");
  md += "- Backing fields (observed in metadata " + ID_MEM + "): " + fields.map(f => f.name + " [" + f.signature.field_type + "]").join(", ") + ".\n\n";
  const ilLines = fs.readFileSync(path.join(IL, "BijoyBayanno." + form + "__InitializeComponent.il.txt"), "utf8").split(/\r?\n/);
  const ctype = {};
  for (let k = 0; k < ilLines.length; k++) {
    const m = ilLines[k].match(/newobj\s+\d+\s*;\s*([\w.]+)::\.ctor/); if (!m) continue;
    for (let d = 1; d <= 5 && d + k < ilLines.length; d++) {
      const s = ilLines[k + d].match(new RegExp("callvirt\\s+\\d+\\s*;\\s*BijoyBayanno\\." + form + "::set_(\\w+)"));
      if (s) { ctype[s[1]] = m[1]; break; }
    }
  }
  const grouped = {};
  for (const a of j.assignments) {
    const t = a.target;
    if (!grouped[t]) grouped[t] = { il: {}, props: {} };
    grouped[t].il[a.property] = a.il; grouped[t].props[a.property] = a.value;
  }
  const formRows = [];
  const propsOfForm = grouped["this"] ? grouped["this"].props : {};
  const pkeys = ["AutoScaleDimensions","AutoScaleMode","BackColor","BackgroundImage","BackgroundImageLayout","ClientSize","ControlBox","DoubleBuffered","FormBorderStyle","Icon","MaximizeBox","MinimizeBox","Name","ShowInTaskbar","SizeGripStyle","StartPosition","Text","TopMost","Cursor","AcceptButton","CancelButton"];
  for (const p of pkeys) if (propsOfForm[p] !== undefined) formRows.push([p, propsOfForm[p], "IL@" + grouped["this"].il[p]]);
  md += "### " + form + " - form-level properties\n\n" + table(["property","value","evidence"], formRows) + "\n";
  const keys = ["Name","Text","Location","Size","TabIndex","Dock","Anchor","Font","BackColor","ForeColor","AutoSize","Enabled","Image","InitialImage","TabStop","DialogResult","SizeMode","ImeMode","UseVisualStyleBackColor","FlatStyle","Cursor","NormalKey","ShiftKey","ShiftState","Tag","ContextMenuStrip","BalloonTipIcon","BalloonTipText","BalloonTipTitle","Interval","AutoPopDelay","InitialDelay","ReshowDelay","ToolTipIcon","ToolTipTitle","SelectedIndex","RowCount","ColumnCount","Padding","FormattingEnabled","ItemHeight"];
  const ctlRows = [];
  for (const t of Object.keys(grouped).sort()) {
    if (t === "this" || /^[\d?]+$/.test(t) || /\(\)/.test(t) || /^boxed$/.test(t) || /::/.test(t)) continue;
    const g = grouped[t], p = g.props, cells = [];
    for (const k of keys) if (p[k] !== undefined) cells.push(k + "=" + p[k] + "@" + g.il[k]);
    if (!cells.length) continue;
    ctlRows.push([ctype[t] || "inferred from setter", t, cells.join("; ")]);
  }
  md += "### " + form + " - child controls\n\n" + table(["observed/inferred type","control (setter target)","properties (value@IL offset)"], ctlRows) + "\n";
  const evRows = eventsTxt.filter(l => l.indexOf("BijoyBayanno." + form + "::") >= 0).map(l => { const p = l.split(" | "); return [p[0], p[1], p[2], p[3]]; });
  md += "### " + form + " - event wiring (VB Handles, observed in set_*/constructor IL)\n\n" + table(["sender","event","handler","wired in"], evRows) + "\n";
  if (zorder[form]) md += "### " + form + " - z-order from Controls.Add call order\n\nListed in Add() call order. Verified on .NET Framework WinForms: index 0 is topmost and BringToFront sets index 0; therefore FIRST added is TOPMOST and last added is bottommost (inferred from this checked behavior):\n\n" + zorder[form].join(" (top) -> ") + " (bottom)\n\n";
}
md += "## Runtime-only UI mutations (observed in handlers, not in designer)\n\n";
md += table(["form/method","IL constant(s)","effect (inferred from called setter)"], [
 ["frmMain::frmMain_Load","ToolTip strings: Keyboard Layout Editor..., Options..., Goto SysTray, Exit BijoyBayanno","SetToolTip on btnLEditor/btnOptions/btnMinimize/btnClose"],
 ["frmMain::frmMain_Load","English, index 0","adds English to comLayouts.Items and selects index 0; inserts ToolStripSeparator + English ToolStripMenuItem at NotifyMenu.Items index 0 with Main16 icon"],
 ["frmMain::frmMain_Load","Top=0, Height=26","set_Top/set_Height on main window (topbar mode)"],
 ["frmMain::FadeTimer_Tick","Opacity steps of 0.01; 1.0 and 0.0 endpoints; -2 sentinel","fade animation; timer interval 10 ms from designer"],
 ["frmSplash::FadeTimer_Tick","Opacity step 0.01; 10000 ms persistence; 100 ms constant","splash fade-in/out; timer interval 10 ms"],
 ["frmDlg::frmDlg_Load","Width=350 if TextBox2 has text else 190; btnExpand.Text > or <; tooltips Click here for (hide) Advance Option","expands/collapses dialog at runtime"],
 ["frmOptions::frmSettings_Load","registry values; comKey.Text=F; length 12","check boxes/radio buttons and shortcut combo populated from HKCU"]
]);
md += "\n## Reproduce / verify\n\n";
md += "node _tools/dump-dotnet-resources.js ; compile+run _tools/ResDump.cs ; node _tools/il-disasm.js ; node _tools/il-parse-ui.js ; node _tools/il-events.js ; node _tools/ui-extra.js ; node _tools/write-ui-spec.js\n\n";
md += "All extracted bytes are under _assets/raw/; no original file was modified.\n";
fs.mkdirSync(path.join(ROOT, "_analysis"), { recursive: true });
fs.writeFileSync(path.join(ROOT, "_analysis\\ui-spec.md"), md);
console.log("wrote ui-spec.md", md.length, "bytes");
