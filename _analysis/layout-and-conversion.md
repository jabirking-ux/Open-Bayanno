# Bijoy Bayanno — keyboard layout data & conversion rules

This document is the functional specification of the two shipped keyboard-layout XML files and of the conversion behaviour that can be established from static evidence. **Observed** means directly readable from the XML or from the shipped .NET metadata/IL anchors; **inferred** means a rule deduced from those observations. The EXE was **not** executed. All facts are tied to the artifact SHA-256 below.

## 1. Evidence, scope, artifact identity

| Item | Value |
|---|---|
| Primary data | `C:\Program Files (x86)\Ananda Computers\Bijoy_Bayanno\Layouts\01 Bijoy  Classic.xml` (note the **double space** before `Classic`) |
| Primary data | `C:\Program Files (x86)\Ananda Computers\Bijoy_Bayanno\Layouts\03 Unicode.xml` |
| Classic XML | 33770 bytes, SHA-256 `ef304c6cc7593d93f545c6333d5049af0bb6bbc7719e3178f7f7d4c94440ad10` |
| Unicode XML | 6847 bytes, SHA-256 `71667742faa63e00c4a263a3bcc0e884330aed936aa2574574054d8417396696` |
| Supporting REA | `_rea/managed-members.json` (operation `inspect_managed_members`, artifact `BijoyBayanno.exe`, SHA-256 `30fa4653077c24537ba499bd8cdbce07a6482d4441f1b74af54186bd26f58060`, MVID `7184203e-31e2-49dd-9c2e-814b3d46cb49`, x86, v4.0.30319, 37 TypeDefs / 356 Fields / 662 MethodDefs) |
| Supporting REA | `_rea/managed-artifact.json` (9 manifest resources: `BijoyBayanno.frm*.resources`, `BijoyBayanno.Resources.resources`, `BijoyBayanno.myButton.resources`; **no** dictionary/layout data is embedded — layouts live as loose `.xml` files under `Layouts\`) |
| Limitation | `managed-members.json` provides signatures, field/method inventories, call edges, field accesses, opcode counts, IL *anchors* and user strings, but not full IL. `rea decompile` was attempted and failed: ghidra not configured + managed targets unsupported, hopper unsupported on win32, ida/kuna not configured. Therefore exact branch conditions are labelled inferred where the anchor stream is incomplete. |

Only these two layouts are documented. The `Layouts\` directory contains these two `.xml` files at the time of analysis. The app discovers layouts with `*.xml` (`modFindLayouts.Find`); error strings `'Layouts' folder not found` and `No file found under 'Layouts' folder` are present in the binary.

## 2. XML schema — every element and attribute

Both files are UTF-8 (`<?xml version="1.0" encoding="utf-8" standalone="yes"?>`) and wrapped in comments `<!--Start of Layout-->` … `<!--End of Layout-->`; each also contains the comment `<!--Creator Designed by Rifat-->` immediately before `</Keys>`. Verbatim user strings found in the binary confirm the element/attribute vocabulary: `KeyLayout`, `Name`, `Shortcut`, `Alt`, `Ctrl`, `Shift`, `KeyCode`, `IconName`, `Keys`, `Normal_Option`, `Shift_Option`, `Normal`, `Juks`, `Seq`, `Out`, `Key`, `Juk`, `Start of Layout`, `End of Layout`, `Layouts\`, `.xml`.

| Element / attribute | Kind | Cardinality | Observed content | Meaning (observed unless marked) |
|---|---|---|---|---|
| `KeyLayout` | root element | exactly 1 per file | — | One layout definition. `clsLayouts.Init(String)` / `Update()` read it with `XmlReader` (`XmlReaderSettings.CheckCharacters = true`, `CloseInput = true`). |
| `Name` | child of root | 1 | `Bijoy Classic` / `Unicode` | Human-readable layout name; stored in `clsLayouts.Name` via `WriteElementString`/`ReadElementString`. |
| `Shortcut` | child of root | 1 | — | Activation hotkey aggregate; stored in `LayoutShortcut` value type (`Alt`, `Ctrl`, `Shift`, `KeyCode`). |
| `Shortcut/Alt` | child of `Shortcut` | 1 | `True`, `True` | VB boolean string; converted with `Conversions.ToBoolean`. |
| `Shortcut/Ctrl` | child of `Shortcut` | 1 | `True`, `True` | Same. |
| `Shortcut/Shift` | child of `Shortcut` | 1 | `False`, `False` | Same. Note this is the *hotkey* modifier, not the per-key `<Shift>` mapping. |
| `Shortcut/KeyCode` | child of `Shortcut` | 1 | `66` (`B`), `86` (`V`) | Integer virtual key of the activation hotkey; converted with `Conversions.ToInteger`. |
| `IconName` | child of root | 1 | `Classic` / `Unicode` | Name of the tray/icon image in the Icons folder (`clsLayouts.IconName`). Editor tooltip: `Name of Icon in Icons Folder, e.g.- Classic, Unicode...`. |
| `Keys` | child of root | 1 | — | Container for single-key mappings. |
| `Keys/Key` | child of `Keys` | 0..n (34 / 41 observed) | — | One virtual-key mapping. Loaded into `clsLayouts.Key` as `Dictionary(Of Integer, ArrayList)`. |
| `Key/@KeyCode` | **attribute** of `Key` | exactly 1 on every observed `Key` | e.g. `32`, `222`, `189` | Integer Windows **virtual-key code** (VK). Read with `XmlReader.GetAttribute` + `Conversions.ToInteger`; used as the dictionary key. There is **no scan-code attribute**. |
| `Key/@Normal_Option` | **optional attribute** | 0 or 1 | `Xtra`, `Delay`, `DeInc1`, `DeInc2`, `MoveL` (Unicode only; classic has none) | Behaviour flag attached to the unshifted mapping (see §7). |
| `Key/@Shift_Option` | **optional attribute** | 0 or 1 | `Delay`, `DeInc1` (Unicode only) | Same, attached to the shifted mapping. |
| `Key/Normal` | child of `Key` | 1 | 1+ character of XML text, e.g. ` `, `Õ`, `গ` | Literal output text for the unshifted key. `Init` reads it with `ReadElementString` and `ArrayList.Insert`; it is stored in the per-key `ArrayList`. |
| `Key/Shift` | child of `Key` | 1 | same form | Literal output text when Shift is held. |
| `Juks` | child of root | 1 | — | Container for multi-key/combination mappings. |
| `Juks/Juk` | child of `Juks` | 0..n (433 / 35 observed) | — | One sequence→output rule. Loaded into `clsLayouts.Juk` as `Dictionary(Of String, String)` via `Dictionary.Add` (so duplicate `<Seq>` would be invalid — none observed). |
| `Juk/Seq` | child of `Juk` | 1 | string of 1..8 (classic) / 1..5 (Unicode) characters, after entity decoding | The *observed output-character suffix* that triggers this rule. `Seq` values are unique in both files. |
| `Juk/Out` | child of `Juk` | 1 | string of 1..7 (classic) / 1..6 (Unicode) characters | The replacement text emitted when `Seq` matches. |

**Entity handling (observed):** XML text is decoded by `XmlReader`. The only entity actually present in the two files is `&amp;`, e.g. `<Seq>&amp;v</Seq>` means the literal sequence `&v`, and `<Seq>K&amp;U</Seq>` means `K&U`. The JSON keeps both the decoded value (`seq`) and the verbatim XML text (`seq_xml_raw`).

**Writer evidence (observed):** `frmLayoutCreator.SaveLayout(String)` constructs `XmlWriter` with `CheckCharacters = true`, `CloseOutput` set, `Indent = true`, then calls `WriteStartDocument`, `WriteComment("Start of Layout")`, `WriteStartElement("KeyLayout")`, `WriteElementString` for `Name`, the four `Shortcut` children and `IconName`, iterates `myButton` controls (`NormalKey`, `ShiftKey`, `NormalKeyOption`, `ShiftKeyOption`) and writes `WriteAttributeString` for `KeyCode` / optional option attributes and `WriteElementString` for `Normal`/`Shift`, then writes `Juks`/`Juk`/`Seq`/`Out`, and finally comments. The file ends with `<!--End of Layout-->`. This is why attribute order is `KeyCode`, `Normal_Option`, `Shift_Option` and why absent options are omitted rather than written empty.

**Internal object model (observed from metadata):** `clsLayouts` fields are `Name : string`, `IconName : string`, `ID : i4`, `Key : Dictionary<int, ArrayList>`, `Juk : Dictionary<string,string>`, `Shortcut : LayoutShortcut`, `Path : string`. `modKeyboard` holds `Layout : clsLayouts[]`, `LayoutNumber`, `curLayout`, `defLayout`, `Que : string`, `delayKey : bool`, `delayTimer : i4`, `delayOut`, `lastDelayOut`, `flagLeft : bool`, `Pass : bool`, `AM : i4` (activation mode — see caveat in §6) and the Win32 hook constants. `KBDLLHOOKSTRUCT` has `vkCode`, `scanCode`, `flags`, `time`, `dwExtraInfo`.

## 3. Exact counts and layout identities

| Layout | `<Name>` | `<IconName>` | Shortcut (Alt/Ctrl/Shift/KeyCode) | `<Key>` count | `<Juk>` count | Duplicate KeyCodes | Duplicate Seqs |
|---|---|---|---|---|---|---|---|
| classic | `Bijoy Classic` | `Classic` | true/true/false/66 | 34 | 433 | none | none |
| unicode | `Unicode` | `Unicode` | true/true/false/86 | 41 | 35 | none | none |

## 4. Exact single-key mappings

`KeyCode` is the Windows **virtual key** value. No scan code is stored in the XML; the low-level hook receives both `vkCode` and `scanCode`, and the IL anchors show `vkCode` (not `scanCode`) being used for the `Key` dictionary lookup. Columns `Normal`/`Shift` are the exact decoded XML text (`␠` is printed for a literal U+0020 space for readability; the JSON holds the real space). Hex columns list code points of each character.

### 4.1 Bijoy Classic — 34 keys (file order)

| # | KeyCode | VK name | Normal | Shift | Normal_Option | Shift_Option | Normal hex | Shift hex |
|---|---|---|---|---|---|---|---|---|
| 1 | 32 | VK_SPACE | `␠` | `␠` | — | — | `20` | `20` |
| 2 | 222 | VK_OEM_6 | `Õ` | `Ó` | — | — | `D5` | `D3` |
| 3 | 220 | VK_OEM_5 | `r` | `t` | — | — | `72` | `74` |
| 4 | 189 | VK_OEM_MINUS | `-` | `Ñ` | — | — | `2D` | `D1` |
| 5 | 192 | VK_OEM_3 | `Ô` | `Ò` | — | — | `D4` | `D2` |
| 6 | 55 | VK_7 | `7` | `u` | — | — | `37` | `75` |
| 7 | 80 | VK_P | `o` | `p` | — | — | `6F` | `70` |
| 8 | 79 | VK_O | `M` | `N` | — | — | `4D` | `4E` |
| 9 | 73 | VK_I | `n` | `T` | — | — | `6E` | `54` |
| 10 | 85 | VK_U | `R` | `S` | — | — | `52` | `53` |
| 11 | 89 | VK_Y | `P` | `Q` | — | — | `50` | `51` |
| 12 | 84 | VK_T | `U` | `V` | — | — | `55` | `56` |
| 13 | 82 | VK_R | `c` | `d` | — | — | `63` | `64` |
| 14 | 69 | VK_E | `W` | `X` | — | — | `57` | `58` |
| 15 | 87 | VK_W | `h` | `q` | — | — | `68` | `71` |
| 16 | 81 | VK_Q | `O` | `s` | — | — | `4F` | `73` |
| 17 | 190 | VK_OEM_PERIOD | `.` | `.` | — | — | `2E` | `2E` |
| 18 | 188 | VK_OEM_COMMA | `,` | `,` | — | — | `2C` | `2C` |
| 19 | 77 | VK_M | `g` | `k` | — | — | `67` | `6B` |
| 20 | 78 | VK_N | `m` | `l` | — | — | `6D` | `6C` |
| 21 | 66 | VK_B | `b` | `Y` | — | — | `62` | `59` |
| 22 | 86 | VK_V | `i` | `j` | — | — | `69` | `6A` |
| 23 | 67 | VK_C | `‡` | `‰` | — | — | `2021` | `2030` |
| 24 | 88 | VK_X | `I` | `Š` | — | — | `49` | `160` |
| 25 | 90 | VK_Z | `ª` | `¨` | — | — | `AA` | `A8` |
| 26 | 76 | VK_L | ``` | `a` | — | — | `60` | `61` |
| 27 | 75 | VK_K | `Z` | `_` | — | — | `5A` | `5F` |
| 28 | 74 | VK_J | `K` | `L` | — | — | `4B` | `4C` |
| 29 | 72 | VK_H | `e` | `f` | — | — | `65` | `66` |
| 30 | 71 | VK_G | `&` | `|` | — | — | `26` | `7C` |
| 31 | 70 | VK_F | `v` | `A` | — | — | `76` | `41` |
| 32 | 68 | VK_D | `w` | `x` | — | — | `77` | `78` |
| 33 | 83 | VK_S | `y` | `~` | — | — | `79` | `7E` |
| 34 | 65 | VK_A | `„` | `©` | — | — | `201E` | `A9` |

### 4.2 Unicode — 41 keys (file order)

| # | KeyCode | VK name | Normal | Shift | Normal_Option | Shift_Option | Normal hex | Shift hex |
|---|---|---|---|---|---|---|---|---|
| 1 | 32 | VK_SPACE | `␠` | `␠` | — | — | `20` | `20` |
| 2 | 222 | VK_OEM_6 | `’` | `”` | — | — | `2019` | `201D` |
| 3 | 220 | VK_OEM_5 | `ৎ` | `ঃ` | — | — | `9CE` | `983` |
| 4 | 189 | VK_OEM_MINUS | `-` | `Ñ` | — | — | `2D` | `D1` |
| 5 | 192 | VK_OEM_3 | `‘` | `“` | — | — | `2018` | `201C` |
| 6 | 48 | VK_0 | `০` | `)` | — | — | `9E6` | `29` |
| 7 | 57 | VK_9 | `৯` | `(` | — | — | `9EF` | `28` |
| 8 | 56 | VK_8 | `৮` | `*` | — | — | `9EE` | `2A` |
| 9 | 55 | VK_7 | `৭` | `ঁ` | — | — | `9ED` | `981` |
| 10 | 54 | VK_6 | `৬` | `঳` | — | — | `9EC` | `9B3` |
| 11 | 53 | VK_5 | `৫` | `%` | — | — | `9EB` | `25` |
| 12 | 52 | VK_4 | `৪` | `৳` | — | — | `9EA` | `9F3` |
| 13 | 51 | VK_3 | `৩` | `#` | — | — | `9E9` | `23` |
| 14 | 50 | VK_2 | `২` | `৥` | — | — | `9E8` | `9E5` |
| 15 | 49 | VK_1 | `১` | `!` | — | — | `9E7` | `21` |
| 16 | 80 | VK_P | `ড়` | `ঢ়` | — | — | `9DC` | `9DD` |
| 17 | 79 | VK_O | `গ` | `ঘ` | — | — | `997` | `998` |
| 18 | 73 | VK_I | `হ` | `ঞ` | — | — | `9B9` | `99E` |
| 19 | 85 | VK_U | `জ` | `ঝ` | — | — | `99C` | `99D` |
| 20 | 89 | VK_Y | `চ` | `ছ` | — | — | `99A` | `99B` |
| 21 | 84 | VK_T | `ট` | `ঠ` | — | — | `99F` | `9A0` |
| 22 | 82 | VK_R | `প` | `ফ` | — | — | `9AA` | `9AB` |
| 23 | 69 | VK_E | `ড` | `ঢ` | — | — | `9A1` | `9A2` |
| 24 | 87 | VK_W | `য` | `য়` | — | — | `9AF` | `9DF` |
| 25 | 81 | VK_Q | `ঙ` | `ং` | — | — | `999` | `982` |
| 26 | 77 | VK_M | `ম` | `শ` | — | — | `9AE` | `9B6` |
| 27 | 78 | VK_N | `স` | `ষ` | — | — | `9B8` | `9B7` |
| 28 | 66 | VK_B | `ন` | `ণ` | — | — | `9A8` | `9A3` |
| 29 | 86 | VK_V | `র` | `ল` | `Xtra` | — | `9B0` | `9B2` |
| 30 | 67 | VK_C | `ে` | `ৈ` | `Delay` | `Delay` | `9C7` | `9C8` |
| 31 | 88 | VK_X | `ও` | `ৗ` | — | — | `993` | `9D7` |
| 32 | 90 | VK_Z | `্র` | `্য` | `DeInc1` | `DeInc1` | `9CD 9B0` | `9CD 9AF` |
| 33 | 76 | VK_L | `দ` | `ধ` | — | — | `9A6` | `9A7` |
| 34 | 75 | VK_K | `ত` | `থ` | — | — | `9A4` | `9A5` |
| 35 | 74 | VK_J | `ক` | `খ` | — | — | `995` | `996` |
| 36 | 72 | VK_H | `ব` | `ভ` | — | — | `9AC` | `9AD` |
| 37 | 71 | VK_G | `্` | `।` | `DeInc2` | — | `9CD` | `964` |
| 38 | 70 | VK_F | `া` | `অ` | — | — | `9BE` | `985` |
| 39 | 68 | VK_D | `ি` | `ী` | `Delay` | — | `9BF` | `9C0` |
| 40 | 83 | VK_S | `ু` | `ূ` | — | — | `9C1` | `9C2` |
| 41 | 65 | VK_A | `ৃ` | `র্` | — | `MoveL` | `9C3` | `9B0 9CD` |

## 5. Exact combination (`Juk`) mappings

These are the complete dictionaries. `Seq` is matched against the tail of the emitted-character queue; `Out` is the replacement. `␠` denotes a literal space (U+0020); all other characters are shown exactly as decoded from the XML (XML `&amp;` is shown as `&`). Hex columns list code points (upper-case, no `U+` prefix). Order is file order and is significant for the editor's list, though the runtime dictionary is unordered.

### 5.1 Bijoy Classic — 433 juks

| # | Seq | Out | Seq hex | Out hex |
|---|---|---|---|---|
| 1 | `&v` | `Av` | `26 76` | `41 76` |
| 2 | `&w` | `B` | `26 77` | `42` |
| 3 | `&x` | `C` | `26 78` | `43` |
| 4 | `&y` | `D` | `26 79` | `44` |
| 5 | `&~` | `E` | `26 7E` | `45` |
| 6 | `&„` | `F` | `26 201E` | `46` |
| 7 | `&‡` | `G` | `26 2021` | `47` |
| 8 | `␠‡` | `␠†` | `20 2021` | `20 2020` |
| 9 | `&‰` | `H` | `26 2030` | `48` |
| 10 | `␠‰` | `␠ˆ` | `20 2030` | `20 2C6` |
| 11 | `&Š` | `J` | `26 160` | `4A` |
| 12 | `Ky` | `Kz` | `4B 79` | `4B 7A` |
| 13 | `K~` | `K‚` | `4B 7E` | `4B 201A` |
| 14 | `K„` | `K…` | `4B 201E` | `4B 2026` |
| 15 | `K&K` | `°` | `4B 26 4B` | `B0` |
| 16 | `°y` | `°z` | `B0 79` | `B0 7A` |
| 17 | `°~` | `°‚` | `B0 7E` | `B0 201A` |
| 18 | `°„` | `°…` | `B0 201E` | `B0 2026` |
| 19 | `³ª` | `³«` | `B3 AA` | `B3 AB` |
| 20 | `K&U` | `±` | `4B 26 55` | `B1` |
| 21 | `±y` | `±z` | `B1 79` | `B1 7A` |
| 22 | `±~` | `±‚` | `B1 7E` | `B1 201A` |
| 23 | `±„` | `±…` | `B1 201E` | `B1 2026` |
| 24 | `K&b` | `Kè` | `4B 26 62` | `4B E8` |
| 25 | `Kèy` | `Kèz` | `4B E8 79` | `4B E8 7A` |
| 26 | `Kè~` | `Kè‚` | `4B E8 7E` | `4B E8 201A` |
| 27 | `Kè„` | `Kè…` | `4B E8 201E` | `4B E8 2026` |
| 28 | `K&e` | `K¡` | `4B 26 65` | `4B A1` |
| 29 | `K&g` | `´` | `4B 26 67` | `B4` |
| 30 | `Kª` | `µ` | `4B AA` | `B5` |
| 31 | `µy` | `µz` | `B5 79` | `B5 7A` |
| 32 | `µ~` | `µ‚` | `B5 7E` | `B5 201A` |
| 33 | `µ„` | `µ…` | `B5 201E` | `B5 2026` |
| 34 | `K&j` | `K¬` | `4B 26 6A` | `4B AC` |
| 35 | `K¬y` | `K¬z` | `4B AC 79` | `4B AC 7A` |
| 36 | `K¬~` | `K¬‚` | `4B AC 7E` | `4B AC 201A` |
| 37 | `K¬„` | `K¬…` | `4B AC 201E` | `4B AC 2026` |
| 38 | `K&l` | `ÿ` | `4B 26 6C` | `FF` |
| 39 | `ÿy` | `ÿz` | `FF 79` | `FF 7A` |
| 40 | `ÿ~` | `ÿ‚‚` | `FF 7E` | `FF 201A 201A` |
| 41 | `ÿ„` | `ÿ…` | `FF 201E` | `FF 2026` |
| 42 | `K&m` | `·` | `4B 26 6D` | `B7` |
| 43 | `K&Z` | `³` | `4B 26 5A` | `B3` |
| 44 | `³y` | `³z` | `B3 79` | `B3 7A` |
| 45 | `³~` | `³‚` | `B3 7E` | `B3 201A` |
| 46 | `³„` | `³…` | `B3 201E` | `B3 2026` |
| 47 | `ÿ&b` | `ÿè` | `FF 26 62` | `FF E8` |
| 48 | `ÿèy` | `ÿèz` | `FF E8 79` | `FF E8 7A` |
| 49 | `ÿè~` | `ÿè‚` | `FF E8 7E` | `FF E8 201A` |
| 50 | `ÿè„` | `ÿè…` | `FF E8 201E` | `FF E8 2026` |
| 51 | `ÿ&g` | `²` | `FF 26 67` | `B2` |
| 52 | `Lªy` | `Lªæ` | `4C AA 79` | `4C AA E6` |
| 53 | `Lª~` | `Lªƒ` | `4C AA 7E` | `4C AA 192` |
| 54 | `My` | `¸` | `4D 79` | `B8` |
| 55 | `M&`` | `º` | `4D 26 60` | `BA` |
| 56 | `M&a` | `»` | `4D 26 61` | `BB` |
| 57 | `»y` | `»z` | `BB 79` | `BB 7A` |
| 58 | `»~` | `»‚` | `BB 7E` | `BB 201A` |
| 59 | `»„` | `»…` | `BB 201E` | `BB 2026` |
| 60 | `M&b` | `Mœ` | `4D 26 62` | `4D 153` |
| 61 | `M&g` | `M¥` | `4D 26 67` | `4D A5` |
| 62 | `Mª` | `MÖ` | `4D AA` | `4D D6` |
| 63 | `M&j` | `Mø` | `4D 26 6A` | `4D F8` |
| 64 | `MÖy` | `MÖæ` | `4D D6 79` | `4D D6 E6` |
| 65 | `MÖ~` | `MÖƒ` | `4D D6 7E` | `4D D6 192` |
| 66 | `M&e` | `M¦` | `4D 26 65` | `4D A6` |
| 67 | `N&b` | `Nœ` | `4E 26 62` | `4E 153` |
| 68 | `Nªy` | `Nªæ` | `4E AA 79` | `4E AA E6` |
| 69 | `Nª~` | `Nªƒ` | `4E AA 7E` | `4E AA 192` |
| 70 | `Oy` | `Oz` | `4F 79` | `4F 7A` |
| 71 | `O~` | `O‚` | `4F 7E` | `4F 201A` |
| 72 | `O„` | `O…` | `4F 201E` | `4F 2026` |
| 73 | `O&K` | `¼` | `4F 26 4B` | `BC` |
| 74 | `¼y` | `¼z` | `BC 79` | `BC 7A` |
| 75 | `¼~` | `¼‚` | `BC 7E` | `BC 201A` |
| 76 | `¼„` | `¼…` | `BC 201E` | `BC 2026` |
| 77 | `O&L` | `•L` | `4F 26 4C` | `2022 4C` |
| 78 | `O&M` | `½` | `4F 26 4D` | `BD` |
| 79 | `O&N` | `•N` | `4F 26 4E` | `2022 4E` |
| 80 | `O&g` | `•g` | `4F 26 67` | `2022 67` |
| 81 | `¼ª` | `¼«` | `BC AA` | `BC AB` |
| 82 | `¼«y` | `¼«z` | `BC AB 79` | `BC AB 7A` |
| 83 | `¼«~` | `¼«‚` | `BC AB 7E` | `BC AB 201A` |
| 84 | `¼«„` | `¼«…` | `BC AB 201E` | `BC AB 2026` |
| 85 | `¼&l` | `•ÿ` | `BC 26 6C` | `2022 FF` |
| 86 | `•ÿy` | `•ÿz` | `2022 FF 79` | `2022 FF 7A` |
| 87 | `•ÿ~` | `•ÿ‚` | `2022 FF 7E` | `2022 FF 201A` |
| 88 | `•ÿ„` | `•ÿ…` | `2022 FF 201E` | `2022 FF 2026` |
| 89 | `Py` | `Pz` | `50 79` | `50 7A` |
| 90 | `P~` | `P‚` | `50 7E` | `50 201A` |
| 91 | `P„` | `P…` | `50 201E` | `50 2026` |
| 92 | `P&P` | `”P` | `50 26 50` | `201D 50` |
| 93 | `”Py` | `”Pz` | `201D 50 79` | `201D 50 7A` |
| 94 | `”P~` | `”P‚` | `201D 50 7E` | `201D 50 201A` |
| 95 | `”P„` | `”P…` | `201D 50 201E` | `201D 50 2026` |
| 96 | `P&Q` | `”Q` | `50 26 51` | `201D 51` |
| 97 | `”Qy` | `”Qz` | `201D 51 79` | `201D 51 7A` |
| 98 | `”Q~` | `”Q‚` | `201D 51 7E` | `201D 51 201A` |
| 99 | `”Q„` | `”Q…` | `201D 51 201E` | `201D 51 2026` |
| 100 | `”Qª` | `”Q«` | `201D 51 AA` | `201D 51 AB` |
| 101 | `P&T` | `”T` | `50 26 54` | `201D 54` |
| 102 | `”Ty` | `”Tz` | `201D 54 79` | `201D 54 7A` |
| 103 | `”T~` | `”T‚` | `201D 54 7E` | `201D 54 201A` |
| 104 | `”T„` | `”T…` | `201D 54 201E` | `201D 54 2026` |
| 105 | `”Q&e` | `”Q¡` | `201D 51 26 65` | `201D 51 A1` |
| 106 | `Qy` | `Qz` | `51 79` | `51 7A` |
| 107 | `Q~` | `Q‚` | `51 7E` | `51 201A` |
| 108 | `Q„` | `Q…` | `51 201E` | `51 2026` |
| 109 | `Qª` | `Q«` | `51 AA` | `51 AB` |
| 110 | `R&R` | `¾` | `52 26 52` | `BE` |
| 111 | `R&S` | `À` | `52 26 53` | `C0` |
| 112 | `Àz` | `Àz` | `C0 7A` | `C0 7A` |
| 113 | `À~` | `À‚` | `C0 7E` | `C0 201A` |
| 114 | `À„` | `À…` | `C0 201E` | `C0 2026` |
| 115 | `R&T` | `Á` | `52 26 54` | `C1` |
| 116 | `Áy` | `Áz` | `C1 79` | `C1 7A` |
| 117 | `Á~` | `Á‚` | `C1 7E` | `C1 201A` |
| 118 | `Á„` | `Á…` | `C1 201E` | `C1 2026` |
| 119 | `R&e` | `R¦` | `52 26 65` | `52 A6` |
| 120 | `¾&e` | `¾¡` | `BE 26 65` | `BE A1` |
| 121 | `Sy` | `Sz` | `53 79` | `53 7A` |
| 122 | `S~` | `S‚` | `53 7E` | `53 201A` |
| 123 | `S„` | `S…` | `53 201E` | `53 2026` |
| 124 | `Ty` | `Tz` | `54 79` | `54 7A` |
| 125 | `T~` | `T‚` | `54 7E` | `54 201A` |
| 126 | `T„` | `T…` | `54 201E` | `54 2026` |
| 127 | `T&P` | `Â` | `54 26 50` | `C2` |
| 128 | `Ây` | `Âz` | `C2 79` | `C2 7A` |
| 129 | `Â‚` | `Â‚` | `C2 201A` | `C2 201A` |
| 130 | `Â…` | `Â…` | `C2 2026` | `C2 2026` |
| 131 | `T&Q` | `Ã` | `54 26 51` | `C3` |
| 132 | `Ãy` | `Ãz` | `C3 79` | `C3 7A` |
| 133 | `Ã~` | `Ã‚` | `C3 7E` | `C3 201A` |
| 134 | `Ã„` | `Ã…` | `C3 201E` | `C3 2026` |
| 135 | `T&R` | `Ä` | `54 26 52` | `C4` |
| 136 | `T&S` | `Å` | `54 26 53` | `C5` |
| 137 | `Uy` | `Uz` | `55 79` | `55 7A` |
| 138 | `U~` | `U‚` | `55 7E` | `55 201A` |
| 139 | `U„` | `U…` | `55 201E` | `55 2026` |
| 140 | `U&U` | `Æ` | `55 26 55` | `C6` |
| 141 | `Æy` | `Æz` | `C6 79` | `C6 7A` |
| 142 | `Æ~` | `Æ‚` | `C6 7E` | `C6 201A` |
| 143 | `Æ„` | `Æ…` | `C6 201E` | `C6 2026` |
| 144 | `U&e` | `U¡` | `55 26 65` | `55 A1` |
| 145 | `U&g` | `U¥` | `55 26 67` | `55 A5` |
| 146 | `Vy` | `Vz` | `56 79` | `56 7A` |
| 147 | `V~` | `V‚` | `56 7E` | `56 201A` |
| 148 | `V„` | `V…` | `56 201E` | `56 2026` |
| 149 | `Wy` | `Wz` | `57 79` | `57 7A` |
| 150 | `W~` | `W‚` | `57 7E` | `57 201A` |
| 151 | `W„` | `W…` | `57 201E` | `57 2026` |
| 152 | `W&W` | `Ç` | `57 26 57` | `C7` |
| 153 | `Çy` | `Çz` | `C7 79` | `C7 7A` |
| 154 | `Ç~` | `Ç‚` | `C7 7E` | `C7 201A` |
| 155 | `Ç„` | `Ç…` | `C7 201E` | `C7 2026` |
| 156 | `Xy` | `Xz` | `58 79` | `58 7A` |
| 157 | `X~` | `X‚` | `58 7E` | `58 201A` |
| 158 | `X„` | `X…` | `58 201E` | `58 2026` |
| 159 | `Y&U` | `È` | `59 26 55` | `C8` |
| 160 | `Èy` | `Èz` | `C8 79` | `C8 7A` |
| 161 | `È~` | `È‚` | `C8 7E` | `C8 201A` |
| 162 | `È„` | `È…` | `C8 201E` | `C8 2026` |
| 163 | `Y&V` | `É` | `59 26 56` | `C9` |
| 164 | `Éy` | `Éz` | `C9 79` | `C9 7A` |
| 165 | `É~` | `É‚` | `C9 7E` | `C9 201A` |
| 166 | `É„` | `É…` | `C9 201E` | `C9 2026` |
| 167 | `Y&W` | `Ð` | `59 26 57` | `D0` |
| 168 | `Ðy` | `Ðz` | `D0 79` | `D0 7A` |
| 169 | `Ð~` | `Ð‚` | `D0 7E` | `D0 201A` |
| 170 | `Ð„` | `Ð…` | `D0 201E` | `D0 2026` |
| 171 | `Y&b` | `Yœ` | `59 26 62` | `59 153` |
| 172 | `Y&e` | `Y¦` | `59 26 65` | `59 A6` |
| 173 | `Zy` | `Zz` | `5A 79` | `5A 7A` |
| 174 | `Z~` | `Z‚` | `5A 7E` | `5A 201A` |
| 175 | `Z„` | `Z…` | `5A 201E` | `5A 2026` |
| 176 | `Z&Z` | `Ë` | `5A 26 5A` | `CB` |
| 177 | `Ëy` | `Ëz` | `CB 79` | `CB 7A` |
| 178 | `Ë~` | `Ë‚` | `CB 7E` | `CB 201A` |
| 179 | `Ë„` | `Ë…` | `CB 201E` | `CB 2026` |
| 180 | `Z&_` | `Ì` | `5A 26 5F` | `CC` |
| 181 | `Z&b` | `Zœ` | `5A 26 62` | `5A 153` |
| 182 | `Z&e` | `Z¡` | `5A 26 65` | `5A A1` |
| 183 | `Z&g` | `Z¥` | `5A 26 67` | `5A A5` |
| 184 | `Ë&e` | `Ë¡` | `CB 26 65` | `CB A1` |
| 185 | `Zª` | `Î` | `5A AA` | `CE` |
| 186 | `Îy` | `Îæ` | `CE 79` | `CE E6` |
| 187 | `Î~` | `Îƒ` | `CE 7E` | `CE 192` |
| 188 | `_&e` | `_¡` | `5F 26 65` | `5F A1` |
| 189 | ``&M` | `˜M` | `60 26 4D` | `2DC 4D` |
| 190 | ``&N` | `˜N` | `60 26 4E` | `2DC 4E` |
| 191 | ``&`` | `Ï` | `60 26 60` | `CF` |
| 192 | ``&a` | `×` | `60 26 61` | `D7` |
| 193 | `×y` | `×z` | `D7 79` | `D7 7A` |
| 194 | `×~` | `×‚` | `D7 7E` | `D7 201A` |
| 195 | `×„` | `×…` | `D7 201E` | `D7 2026` |
| 196 | ``&f` | `™¢` | `60 26 66` | `2122 A2` |
| 197 | `™¢y` | `™¢z` | `2122 A2 79` | `2122 A2 7A` |
| 198 | `™¢~` | `™¢‚` | `2122 A2 7E` | `2122 A2 201A` |
| 199 | `™¢„` | `™¢…` | `2122 A2 201E` | `2122 A2 2026` |
| 200 | ``&e` | `Ø` | `60 26 65` | `D8` |
| 201 | ``&g` | `Ù` | `60 26 67` | `D9` |
| 202 | `˜M&y` | ``&¸` | `2DC 4D 26 79` | `60 26 B8` |
| 203 | `™¢ª` | `™£` | `2122 A2 AA` | `2122 A3` |
| 204 | `™£y` | `™£æ` | `2122 A3 79` | `2122 A3 E6` |
| 205 | `™£~` | `™£ƒ` | `2122 A3 7E` | `2122 A3 192` |
| 206 | `a&e` | `aŸ` | `61 26 65` | `61 178` |
| 207 | ``ªy` | ``ªæ` | `60 AA 79` | `60 AA E6` |
| 208 | ``ª~` | ``ªƒ` | `60 AA 7E` | `60 AA 192` |
| 209 | `a&g` | `a¥` | `61 26 67` | `61 A5` |
| 210 | `aªy` | `aªæ` | `61 AA 79` | `61 AA E6` |
| 211 | `aª~` | `aªƒ` | `61 AA 7E` | `61 AA 192` |
| 212 | `b&U` | `›U` | `62 26 55` | `203A 55` |
| 213 | `›Uy` | `›Uz` | `203A 55 79` | `203A 55 7A` |
| 214 | `›U~` | `›U‚` | `203A 55 7E` | `203A 55 201A` |
| 215 | `›U„` | `›U…` | `203A 55 201E` | `203A 55 2026` |
| 216 | `b&W` | `Û` | `62 26 57` | `DB` |
| 217 | `Ûy` | `Ûz` | `DB 79` | `DB 7A` |
| 218 | `Û~` | `Û‚` | `DB 7E` | `DB 201A` |
| 219 | `Û„` | `Û…` | `DB 201E` | `DB 2026` |
| 220 | `b&V` | `Ú` | `62 26 56` | `DA` |
| 221 | `Úy` | `Úz` | `DA 79` | `DA 7A` |
| 222 | `Ú~` | `Ú‚` | `DA 7E` | `DA 201A` |
| 223 | `Ú„` | `Ú…` | `DA 201E` | `DA 2026` |
| 224 | `b&Z` | `šÍ` | `62 26 5A` | `161 CD` |
| 225 | `šÍy` | `š‘` | `161 CD 79` | `161 2018` |
| 226 | `šÍ~` | `šÍ‚` | `161 CD 7E` | `161 CD 201A` |
| 227 | `šÍ„` | `šÍ…` | `161 CD 201E` | `161 CD 2026` |
| 228 | `b&_` | `š’` | `62 26 5F` | `161 2019` |
| 229 | `š’y` | `š’z` | `161 2019 79` | `161 2019 7A` |
| 230 | `š’~` | `š’‚` | `161 2019 7E` | `161 2019 201A` |
| 231 | `š’„` | `š’…` | `161 2019 201E` | `161 2019 2026` |
| 232 | `b&`` | `›`` | `62 26 60` | `203A 60` |
| 233 | `b&a` | `Ü` | `62 26 61` | `DC` |
| 234 | `Üy` | `Üz` | `DC 79` | `DC 7A` |
| 235 | `Ü~` | `Ü‚` | `DC 7E` | `DC 201A` |
| 236 | `Ü„` | `Ü…` | `DC 201E` | `DC 2026` |
| 237 | `b&b` | `bœ` | `62 26 62` | `62 153` |
| 238 | `b&e` | `š^` | `62 26 65` | `161 5E` |
| 239 | `b&g` | `b¥` | `62 26 67` | `62 A5` |
| 240 | `šÍª` | `š¿` | `161 CD AA` | `161 BF` |
| 241 | `›`&e` | `›Ø` | `203A 60 26 65` | `203A D8` |
| 242 | `›`ªy` | `›`ªæ` | `203A 60 AA 79` | `203A 60 AA E6` |
| 243 | `›`ª~` | `›`ªƒ` | `203A 60 AA 7E` | `203A 60 AA 192` |
| 244 | `Üª` | `Ü«` | `DC AA` | `DC AB` |
| 245 | `Ü«y` | `Ü«z` | `DC AB 79` | `DC AB 7A` |
| 246 | `Ü«~` | `Ü«‚` | `DC AB 7E` | `DC AB 201A` |
| 247 | `Ü«„` | `Ü«…` | `DC AB 201E` | `DC AB 2026` |
| 248 | `b&m` | `Ý` | `62 26 6D` | `DD` |
| 249 | `c&Z` | `ß` | `63 26 5A` | `DF` |
| 250 | `ßy` | `ßz` | `DF 79` | `DF 7A` |
| 251 | `ß~` | `ß‚` | `DF 7E` | `DF 201A` |
| 252 | `ß„` | `ß…` | `DF 201E` | `DF 2026` |
| 253 | `c&U` | `Þ` | `63 26 55` | `DE` |
| 254 | `Þy` | `Þz` | `DE 79` | `DE 7A` |
| 255 | `Þ~` | `Þ‚` | `DE 7E` | `DE 201A` |
| 256 | `Þ„` | `Þ…` | `DE 201E` | `DE 2026` |
| 257 | `c&c` | `à` | `63 26 63` | `E0` |
| 258 | `c&j` | `cø` | `63 26 6A` | `63 F8` |
| 259 | `c&b` | `cœ` | `63 26 62` | `63 153` |
| 260 | `cª` | `cÖ` | `63 AA` | `63 D6` |
| 261 | `cÖy` | `cÖæ` | `63 D6 79` | `63 D6 E6` |
| 262 | `cÖ~` | `cÖƒ` | `63 D6 7E` | `63 D6 192` |
| 263 | `dy` | `dz` | `64 79` | `64 7A` |
| 264 | `d~` | `d‚` | `64 7E` | `64 201A` |
| 265 | `d„` | `d…` | `64 201E` | `64 2026` |
| 266 | `dª` | `d«` | `64 AA` | `64 AB` |
| 267 | `d«y` | `d«z` | `64 AB 79` | `64 AB 7A` |
| 268 | `d«~` | `d«‚` | `64 AB 7E` | `64 AB 201A` |
| 269 | `d«„` | `d«…` | `64 AB 201E` | `64 AB 2026` |
| 270 | `d&j` | `d¬` | `64 26 6A` | `64 AC` |
| 271 | `d¬y` | `d¬z` | `64 AC 79` | `64 AC 7A` |
| 272 | `d¬~` | `d¬‚` | `64 AC 7E` | `64 AC 201A` |
| 273 | `d¬„` | `d¬„` | `64 AC 201E` | `64 AC 201E` |
| 274 | `&.` | `ž` | `26 2E` | `17E` |
| 275 | `e&R` | `â` | `65 26 52` | `E2` |
| 276 | `e&j` | `eø` | `65 26 6A` | `65 F8` |
| 277 | `e&`` | `ã` | `65 26 60` | `E3` |
| 278 | `e&a` | `ä` | `65 26 61` | `E4` |
| 279 | `äy` | `äz` | `E4 79` | `E4 7A` |
| 280 | `ä~` | `ä‚` | `E4 7E` | `E4 201A` |
| 281 | `ä„` | `ä…` | `E4 201E` | `E4 2026` |
| 282 | `e&e` | `eŸ` | `65 26 65` | `65 178` |
| 283 | `eªy` | `eªæ` | `65 AA 79` | `65 AA E6` |
| 284 | `eª~` | `eªƒ` | `65 AA 7E` | `65 AA 192` |
| 285 | `fy` | `fz` | `66 79` | `66 7A` |
| 286 | `f~` | `f‚` | `66 7E` | `66 201A` |
| 287 | `f„` | `f…` | `66 201E` | `66 2026` |
| 288 | `fª` | `å` | `66 AA` | `E5` |
| 289 | `åy` | `åæ` | `E5 79` | `E5 E6` |
| 290 | `å~` | `åƒ` | `E5 7E` | `E5 192` |
| 291 | `f&j` | `fø` | `66 26 6A` | `66 F8` |
| 292 | `g&b` | `¤œ` | `67 26 62` | `A4 153` |
| 293 | `g&j` | `¤ø` | `67 26 6A` | `A4 F8` |
| 294 | `g&c` | `¤ú` | `67 26 63` | `A4 FA` |
| 295 | `g&d` | `ç` | `67 26 64` | `E7` |
| 296 | `çy` | `çz` | `E7 79` | `E7 7A` |
| 297 | `ç~` | `ç‚` | `E7 7E` | `E7 201A` |
| 298 | `ç„` | `ç…` | `E7 201E` | `E7 2026` |
| 299 | `g&e` | `¤^` | `67 26 65` | `A4 5E` |
| 300 | `g&f` | `¤¢` | `67 26 66` | `A4 A2` |
| 301 | `¤¢ª` | `¤£` | `A4 A2 AA` | `A4 A3` |
| 302 | `g&g` | `¤§` | `67 26 67` | `A4 A7` |
| 303 | `gª` | `¤ª` | `67 AA` | `A4 AA` |
| 304 | `¤ú&j` | `¤úø` | `A4 FA 26 6A` | `A4 FA F8` |
| 305 | `(A)i` | `(A)i` | `28 41 29 69` | `28 41 29 69` |
| 306 | `iy` | `iæ` | `69 79` | `69 E6` |
| 307 | `i~` | `iƒ` | `69 7E` | `69 192` |
| 308 | `j&K` | `é` | `6A 26 4B` | `E9` |
| 309 | `éy` | `éz` | `E9 79` | `E9 7A` |
| 310 | `é~` | `é‚` | `E9 7E` | `E9 201A` |
| 311 | `é„` | `é…` | `E9 201E` | `E9 2026` |
| 312 | `j&W` | `ì` | `6A 26 57` | `EC` |
| 313 | `j&c` | `í` | `6A 26 63` | `ED` |
| 314 | `j&d` | `î` | `6A 26 64` | `EE` |
| 315 | `îy` | `îz` | `EE 79` | `EE 7A` |
| 316 | `î~` | `î~` | `EE 7E` | `EE 7E` |
| 317 | `î„` | `î…` | `EE 201E` | `EE 2026` |
| 318 | `j&e` | `j¦` | `6A 26 65` | `6A A6` |
| 319 | `j&g` | `j¥` | `6A 26 67` | `6A A5` |
| 320 | `j&j` | `jø` | `6A 26 6A` | `6A F8` |
| 321 | `îª` | `î«` | `EE AA` | `EE AB` |
| 322 | `ky` | `ï` | `6B 79` | `EF` |
| 323 | `kª` | `kÖ` | `6B AA` | `6B D6` |
| 324 | `kÖy` | `kÖæ` | `6B D6 79` | `6B D6 E6` |
| 325 | `kÖ~` | `kÖƒ` | `6B D6 7E` | `6B D6 192` |
| 326 | `k&P` | `ð` | `6B 26 50` | `F0` |
| 327 | `ðy` | `ðz` | `F0 79` | `F0 7A` |
| 328 | `ð~` | `ð‚` | `F0 7E` | `F0 201A` |
| 329 | `ð„` | `ð…` | `F0 201E` | `F0 2026` |
| 330 | `k&Q` | `ñ` | `6B 26 51` | `F1` |
| 331 | `ñy` | `ñz` | `F1 79` | `F1 7A` |
| 332 | `ñ~` | `ñ‚` | `F1 7E` | `F1 201A` |
| 333 | `ñ„` | `ñ…` | `F1 201E` | `F1 2026` |
| 334 | `k&b` | `kœ` | `6B 26 62` | `6B 153` |
| 335 | `k&e` | `k^` | `6B 26 65` | `6B 5E` |
| 336 | `k&g` | `k¥` | `6B 26 67` | `6B A5` |
| 337 | `l&K` | `®‹` | `6C 26 4B` | `AE 2039` |
| 338 | `®‹y` | `®‹z` | `AE 2039 79` | `AE 2039 7A` |
| 339 | `®‹~` | `®‹‚` | `AE 2039 7E` | `AE 2039 201A` |
| 340 | `®‹„` | `®‹…` | `AE 2039 201E` | `AE 2039 2026` |
| 341 | `l&U` | `ó` | `6C 26 55` | `F3` |
| 342 | `óy` | `óz` | `F3 79` | `F3 7A` |
| 343 | `ó~` | `ó‚` | `F3 7E` | `F3 201A` |
| 344 | `ó„` | `ó…` | `F3 201E` | `F3 2026` |
| 345 | `l&V` | `ô` | `6C 26 56` | `F4` |
| 346 | `ôy` | `ôz` | `F4 79` | `F4 7A` |
| 347 | `ô~` | `ô‚` | `F4 7E` | `F4 201A` |
| 348 | `ô„` | `ô…` | `F4 201E` | `F4 2026` |
| 349 | `l&c` | `®ú` | `6C 26 63` | `AE FA` |
| 350 | `®úª` | `®úÖ` | `AE FA AA` | `AE FA D6` |
| 351 | `®úªy` | `®úÖæ` | `AE FA AA 79` | `AE FA D6 E6` |
| 352 | `®úª~` | `®úÖƒ` | `AE FA AA 7E` | `AE FA D6 192` |
| 353 | `l&d` | `õ` | `6C 26 64` | `F5` |
| 354 | `õy` | `õz` | `F5 79` | `F5 7A` |
| 355 | `õ~` | `õ‚` | `F5 7E` | `F5 201A` |
| 356 | `õ„` | `õ…` | `F5 201E` | `F5 2026` |
| 357 | `®‹ª` | `®Œ` | `AE 2039 AA` | `AE 152` |
| 358 | `®Œy` | `®Œz` | `AE 152 79` | `AE 152 7A` |
| 359 | `®Œ~` | `®Œ‚` | `AE 152 7E` | `AE 152 201A` |
| 360 | `®Œ„` | `®Œ„` | `AE 152 201E` | `AE 152 201E` |
| 361 | `l&Y` | `ò` | `6C 26 59` | `F2` |
| 362 | `òy` | `òz` | `F2 79` | `F2 7A` |
| 363 | `ò~` | `ò‚` | `F2 7E` | `F2 201A` |
| 364 | `ò„` | `ò…` | `F2 201E` | `F2 2026` |
| 365 | `l&g` | `®§` | `6C 26 67` | `AE A7` |
| 366 | `mª` | `¯ª` | `6D AA` | `AF AA` |
| 367 | `m&K` | `¯‹` | `6D 26 4B` | `AF 2039` |
| 368 | `¯‹y` | `¯‹z` | `AF 2039 79` | `AF 2039 7A` |
| 369 | `¯‹~` | `¯‹‚` | `AF 2039 7E` | `AF 2039 201A` |
| 370 | `¯‹„` | `¯‹…` | `AF 2039 201E` | `AF 2039 2026` |
| 371 | `m&L` | `ö` | `6D 26 4C` | `F6` |
| 372 | `m&Z` | `¯Í` | `6D 26 5A` | `AF CD` |
| 373 | `¯Í&e` | `¯Í¡` | `AF CD 26 65` | `AF CD A1` |
| 374 | `¯Íy` | `¯‘` | `AF CD 79` | `AF 2018` |
| 375 | `¯Í~` | `¯Í‚` | `AF CD 7E` | `AF CD 201A` |
| 376 | `¯Í„` | `¯Í…` | `AF CD 201E` | `AF CD 2026` |
| 377 | `m&_` | `¯’` | `6D 26 5F` | `AF 2019` |
| 378 | `¯’y` | `¯’z` | `AF 2019 79` | `AF 2019 7A` |
| 379 | `¯’~` | `¯’‚` | `AF 2019 7E` | `AF 2019 201A` |
| 380 | `¯’„` | `¯’…` | `AF 2019 201E` | `AF 2019 2026` |
| 381 | `m&j` | `¯ø` | `6D 26 6A` | `AF F8` |
| 382 | `m&c` | `¯ú` | `6D 26 63` | `AF FA` |
| 383 | `m&e` | `¯^` | `6D 26 65` | `AF 5E` |
| 384 | `m&d` | `ù` | `6D 26 64` | `F9` |
| 385 | `ùy` | `ùz` | `F9 79` | `F9 7A` |
| 386 | `ù~` | `ù‚` | `F9 7E` | `F9 201A` |
| 387 | `ù„` | `ù…` | `F9 201E` | `F9 2026` |
| 388 | `ùª` | `ù«` | `F9 AA` | `F9 AB` |
| 389 | `ù«y` | `ù«z` | `F9 AB 79` | `F9 AB 7A` |
| 390 | `ù«~` | `ù«‚` | `F9 AB 7E` | `F9 AB 201A` |
| 391 | `¯Íª` | `¯¿` | `AF CD AA` | `AF BF` |
| 392 | `m&b` | `¯œ` | `6D 26 62` | `AF 153` |
| 393 | `m&g` | `¯§` | `6D 26 67` | `AF A7` |
| 394 | `¯‹&j` | `¯‹¬` | `AF 2039 26 6A` | `AF 2039 AC` |
| 395 | `¯‹¬y` | `¯‹¬z` | `AF 2039 AC 79` | `AF 2039 AC 7A` |
| 396 | `¯‹ª` | `¯Œ` | `AF 2039 AA` | `AF 152` |
| 397 | `¯Œy` | `¯Œz` | `AF 152 79` | `AF 152 7A` |
| 398 | `¯Œ~` | `¯Œ‚` | `AF 152 7E` | `AF 152 201A` |
| 399 | `¯Œ„` | `¯Œ…` | `AF 152 201E` | `AF 152 2026` |
| 400 | `¯ú&j` | `¯úø` | `AF FA 26 6A` | `AF FA F8` |
| 401 | `ny` | `û` | `6E 79` | `FB` |
| 402 | `n„` | `ü` | `6E 201E` | `FC` |
| 403 | `n&Y` | `nè` | `6E 26 59` | `6E E8` |
| 404 | `n&b` | `ý` | `6E 26 62` | `FD` |
| 405 | `n&e` | `nŸ` | `6E 26 65` | `6E 178` |
| 406 | `n&e2` | `n¡` | `6E 26 65 32` | `6E A1` |
| 407 | `n&g` | `þ` | `6E 26 67` | `FE` |
| 408 | `þy` | `þz` | `FE 79` | `FE 7A` |
| 409 | `þ~` | `þ~` | `FE 7E` | `FE 7E` |
| 410 | `þ„` | `þ„` | `FE 201E` | `FE 201E` |
| 411 | `nª` | `n«` | `6E AA` | `6E AB` |
| 412 | `n&j` | `n¬` | `6E 26 6A` | `6E AC` |
| 413 | `oy` | `o–` | `6F 79` | `6F 2013` |
| 414 | `&|` | `\` | `26 7C` | `5C` |
| 415 | `&e` | `¦` | `26 65` | `A6` |
| 416 | `&j` | `ø` | `26 6A` | `F8` |
| 417 | `&g` | `¥` | `26 67` | `A5` |
| 418 | `&b` | `œ` | `26 62` | `153` |
| 419 | `&Z` | `Í` | `26 5A` | `CD` |
| 420 | `&;` | `Ê` | `26 3B` | `CA` |
| 421 | `&Ô` | `“` | `26 D4` | `201C` |
| 422 | `m&U` | `÷` | `6D 26 55` | `F7` |
| 423 | `÷y` | `÷z` | `F7 79` | `F7 7A` |
| 424 | `÷~` | `÷‚‚` | `F7 7E` | `F7 201A 201A` |
| 425 | `÷„` | `÷…` | `F7 201E` | `F7 2026` |
| 426 | `j&U` | `ë` | `6A 26 55` | `EB` |
| 427 | `ëy` | `ëz` | `EB 79` | `EB 7A` |
| 428 | `ë~` | `ë‚‚` | `EB 7E` | `EB 201A 201A` |
| 429 | `ë„` | `ë…` | `EB 201E` | `EB 2026` |
| 430 | `j&M` | `ê` | `6A 26 4D` | `EA` |
| 431 | `c&m` | `á` | `63 26 6D` | `E1` |
| 432 | `šÍ&e` | `šÍ¡` | `161 CD 26 65` | `161 CD A1` |
| 433 | `M&M` | `¹` | `4D 26 4D` | `B9` |

### 5.2 Unicode — 35 juks

| # | Seq | Out | Seq hex | Out hex |
|---|---|---|---|---|
| 1 | `্ি` | `ই` | `9CD 9BF` | `987` |
| 2 | `্ী` | `ঈ` | `9CD 9C0` | `988` |
| 3 | `্ু` | `উ` | `9CD 9C1` | `989` |
| 4 | `্ূ` | `ঊ` | `9CD 9C2` | `98A` |
| 5 | `্ৃ` | `ঋ` | `9CD 9C3` | `98B` |
| 6 | `্ে` | `এ` | `9CD 9C7` | `98F` |
| 7 | `্ৈ` | `ঐ` | `9CD 9C8` | `990` |
| 8 | `্ৗ` | `ঔ` | `9CD 9D7` | `994` |
| 9 | `ৌ` | `ৌ` | `9C7 9D7` | `9CC` |
| 10 | `ো` | `ো` | `9C7 9BE` | `9CB` |
| 11 | `্া` | `আ` | `9CD 9BE` | `986` |
| 12 | `অা` | `আ` | `985 9BE` | `986` |
| 13 | `েঁৗ` | `ৌঁ` | `9C7 981 9D7` | `9CC 981` |
| 14 | `েঁা` | `োঁ` | `9C7 981 9BE` | `9CB 981` |
| 15 | `ঁা` | `াঁ` | `981 9BE` | `9BE 981` |
| 16 | `ঁু` | `ুঁ` | `981 9C1` | `9C1 981` |
| 17 | `ঁূ` | `ূঁ` | `981 9C2` | `9C2 981` |
| 18 | `ঁৃ` | `ৃঁ` | `981 9C3` | `9C3 981` |
| 19 | `র‌্য` | `র‌্য` | `9B0 200C 9CD 9AF` | `9B0 200C 9CD 9AF` |
| 20 | `্্` | `্‌` | `9CD 9CD` | `9CD 200C` |
| 21 | `ু্র` | `্রু` | `9C1 9CD 9B0` | `9CD 9B0 9C1` |
| 22 | `ু্য` | `্যু` | `9C1 9CD 9AF` | `9CD 9AF 9C1` |
| 23 | `ূ্র` | `্রূ` | `9C2 9CD 9B0` | `9CD 9B0 9C2` |
| 24 | `ূ্য` | `্যূ` | `9C2 9CD 9AF` | `9CD 9AF 9C2` |
| 25 | `ৃ্র` | `্রৃ` | `9C3 9CD 9B0` | `9CD 9B0 9C3` |
| 26 | `ৃ্য` | `্যৃ` | `9C3 9CD 9AF` | `9CD 9AF 9C3` |
| 27 | `েো` | `␠ো` | `9C7 9CB` | `20 9CB` |
| 28 | `েৌ` | `ৌ` | `9C7 9CC` | `9CC` |
| 29 | `␠ু` | `␠‍ু` | `20 9C1` | `20 200D 9C1` |
| 30 | `␠ূ` | `␠‍ূ` | `20 9C2` | `20 200D 9C2` |
| 31 | `␠ৃ` | `␠‍ৃ` | `20 9C3` | `20 200D 9C3` |
| 32 | `␠”` | `␠“` | `20 201D` | `20 201C` |
| 33 | `␠’` | `␠‘` | `20 2019` | `20 2018` |
| 34 | `র‌ে্য` | `␠র‌্যে` | `9B0 200C 9C7 9CD 9AF` | `20 9B0 200C 9CD 9AF 9C7` |
| 35 | `র‌ৈ্য` | `␠র‌্যৈ` | `9B0 200C 9C8 9CD 9AF` | `20 9B0 200C 9CD 9AF 9C8` |
## 6. Conversion engine — observed control flow

All statements in this section come from `modKeyboard` metadata, `call_edges`, `field_accesses` and IL anchors. Offsets in parentheses are IL byte offsets inside the named method.

### 6.1 Low-level hook and re-entrancy guard

* **Observed:** `KeyboardCallback(nCode, wParam, ByRef KBDLLHOOKSTRUCT)` calls `Debug.WriteLine("Calling IsHooked")` and `IsHooked(...)` only when the static `Pass` field is false; otherwise it calls `CallNextHookEx`. The hook is installed with `SetWindowsHookEx(WH_KEYBOARD_LL, ...)`; strings `Keyboard hooked`, `Keyboard hook failed: ` exist. `WH_KEYBOARD_LL = 13`, `HC_ACTION = 0` are declared constants.
* **Observed:** `SendKey`/`SendKeyByte` write `Pass` before and after synthesising input, so injected keystrokes are not converted again. **Inferred:** `Pass` is the re-entrancy guard.

### 6.2 Layout activation shortcut

* **Observed:** `IsHooked` begins with a loop over `LayoutNumber` (all loaded layouts). For each `Layout(i)` it compares `My.Computer.Keyboard.CtrlKeyDown` with `Shortcut.Ctrl`, `AltKeyDown` with `Shortcut.Alt`, `ShiftKeyDown` with `Shortcut.Shift`, and `KBDLLHOOKSTRUCT.vkCode` with `Shortcut.KeyCode` (IL 18–150). A match switches `frmMain.comLayouts.SelectedIndex` to that layout's `ID` (or back to `defLayout`), calls `mHandleInfo.RemoveInfo/AddInfo(GetForegroundWindow(), layout)`, and resets the queue.
* **Observed:** queue reset is `Que = new String(ChrW(9824), 20)` (`ldc.i4 9824`, `ldc.i4.s 20`, `newobj String::.ctor` at IL 315–327), i.e. **twenty U+2660 BLACK SUIT SPADE characters**. This is the sentinel padding of the 20-character sliding window.
* **Observed:** `clsHandleInfo`/`mHandleInfo` key layouts by `GetForegroundWindow()`; options UI strings `Window Based (Remember active layout for each window)` / `Global (Active a layout for all windows at a time)` and `Layout Activation Mode (LAM)` show the window-vs-global policy. `AM` / `rAM1..rAM3` correspond to *activation mode* (`Automatic (Remember last state)`, `System Tray (Always start as System Tray Icon)`, `Top Bar (Always start as Topbar)`) — **not** to ANSI mode.

### 6.3 The 20-character queue

* **Observed:** `ReQue(String)` is exactly `Que = Right(Que & s, 20)` (`call String::Concat`, `ldc.i4.s 20`, `call Strings::Right`, `stsfld Que`).
* **Observed:** special key branches feed the queue: a branch on `vkCode` 8 appends the ♠ sentinel (IL 417–441; `ldc.i4.8` is present 7× in the opcode counts — **inferred** that this is `VK_BACK`, i.e. backspace invalidates pending combinations); `vkCode = 13` appends the literal `"\r\n"` (IL 443–463); `vkCode = 32` appends a literal space (IL 469–521).
* **Observed:** the Juk matcher reads only the tail of this queue (`Strings.Right(Que, i)`), so a combination can span multiple keystrokes but at most 20 emitted characters, and the ♠ padding prevents matches reaching back before the last layout switch / backspace.

### 6.4 Single-key lookup and option dispatch

* **Observed:** with `ShiftKeyDown` true the engine checks `Layout(curLayout).Key.ContainsKey(vkCode)` and reads the corresponding `ArrayList` element; with Shift false it repeats the same lookup (IL 547–624 and 1202–1277). The two branches then run identical option dispatch code, differing only in the inspected string (`local4` vs `local6`).
* **Observed:** each branch calls `Strings.Left(value, n)` and `Operators.CompareString` against the literals `"DeInc"`, `"MoveL"`, `"Delay"`, `"Xtra"` (user strings `0x700026e1`, `0x700026ed`, `0x700026f9`, `0x70002705`). `Strings.Right`, `Conversion.Int`, `Operators.AddObject` and `Conversions.ToInteger` parse a trailing numeric suffix (this is how `DeInc1`/`DeInc2` yield their count).
* **Inferred:** the value inspected is the option attribute associated with the current Shift state, not the displayed glyph; the exact `ArrayList` index used for the option (2 or 3) is not recoverable from anchors, but the XML attributes are the only place those strings can come from.

### 6.5 Combination matching (`Juk` dictionary)

* **Observed:** if `Layout(curLayout).Juk.Count <> 0`, the engine loops with an index `i` starting at 1 and bounded by `Juk.Count`, computing `Right(Que, i)` and calling `Juk.ContainsKey` (IL 1925–2000, 2410–2417). On `brfalse` it increments `i`; **the first (shortest) matching suffix wins**. This is an observed consequence of the ascending loop with an early exit.
* **Observed:** when a rule matches, the engine: adjusts `i` when `delayTimer <> 0`; clears `lastDelayOut`/`delayOut` to `""`; calls `Threading.Thread.Sleep(10)`; loops `DoKeyBoardA` calls to erase characters (IL 2097–2144); tests `Juk(seq).EndsWith(lastDelayOut)` (IL 2151–2185) and chooses between resending `lastDelayOut` and `delayOut`; then calls `SendKey(...)` and `ReQue(...)` (IL 2224–2391).
* **Inferred:** `DoKeyBoardA` in that loop emits backspaces so the already-visible constituent characters are deleted before the composed glyph (`Juk/Out`) is typed. This is the dead-key / combining-character mechanism: the user types e.g. `ক` then `ি` (two Unicode glyphs) and the app replaces the pair with `ই`.

### 6.6 Output synthesis

* **Observed:** `SendKey(String)` iterates `Mid(s, i, 1)`, calls `Strings.AscW` on each character and passes the code to `SendKeyByte`. `SendKeyByte` sets `Pass` and calls `DoKeyBoard` twice.
* **Observed:** `DoKeyBoard(INPUT, Integer)` initialises `INPUT`/`KEYBDINPUT`, sets `dwType = 1` (`INPUT_KEYBOARD`), `wVk = 0`, `wScan = conv.ovf.i2(arg)`, sets `dwFlags`, `dwExtraInfo = IntPtr.Zero`, calls `NativeMethods.SendInput`, and logs `Marshal.GetLastWin32Error()` on failure. The opcode counts contain `ldc.i4.1`, `ldc.i4.0`, and the caller's `ldc.i4.4` / `ldc.i4.2` — i.e. `KEYEVENTF_UNICODE = 4` and `KEYEVENTF_KEYUP = 2` are used for the two synthesized events. **Observed constants; inferred exact OR-combination.**
* **Observed:** `DoKeyBoardA(INPUT, Short)` uses `Convert.ToInt16` for `wVk` and is called with `37`/`39` (i.e. `VK_LEFT`/`VK_RIGHT`) for `MoveL`, and repeatedly in the backspace-erasure loop. Both methods call `SendInput` exactly once per invocation; the two calls from `SendKeyByte` are the key-down and key-up pair.

## 7. Option semantics and exact XML examples

Only the Unicode layout has option attributes; the classic layout has none. Values observed: `Xtra`, `Delay`, `DeInc1`, `DeInc2`, `MoveL`.

| Option | Where observed | Engine evidence (observed) | Meaning (inferred) |
|---|---|---|---|
| `Xtra` | `Key KeyCode="86" Normal_Option="Xtra"` (Unicode) | `ldstr` of a user string that raw #US bytes show is the single character **U+200C ZERO WIDTH NON-JOINER**, passed to `ReQue` (IL 1912–1917) | Append a ZWNJ sentinel so the next `Juk` can match a sequence containing ZWNJ (the Unicode layout contains `র্` = `র` + U+200C; `Out` also uses it). |
| `Delay` | `Key KeyCode="67" Normal_Option="Delay" Shift_Option="Delay"` (Unicode) | `delayOut` / `lastDelayOut` / `delayTimer` / `delayKey` fields, IL 826–919 and 1478–1667 | Defer emission of the glyph until a following key resolves whether a combination follows; then emit `lastDelayOut` or `delayOut`. |
| `DeInc1`, `DeInc2` | `Key KeyCode="90" Normal_Option="DeInc1" Shift_Option="DeInc1"`, `Key KeyCode="71" Normal_Option="DeInc2"` | `Strings.Left/Right`, `Conversion.Int`, `AddObject`, `ToInteger` → `delayTimer`; `delayKey` toggled (IL 623–743, 1281–1398) | "Delete/Increment": when a later combination matches, remove *n* previously emitted characters (`n` = trailing digit 1 or 2) before emitting the composed glyph. |
| `MoveL` | `Key KeyCode="65" Shift_Option="MoveL"` (Unicode) | `DoKeyBoardA(37)` twice sets `flagLeft = true` (IL 768–798); `DoKeyBoardA(39)` twice clears it (IL 1126–1156, 1860–1884) | Move the caret left before composing and right afterwards, so a vowel sign is inserted before the consonant it follows. |

### 7.1 Representative exact XML (verbatim from the files)

Classic — space key, and the key that produces the classic `&` / `|` characters used throughout its `Juk` sequences:

```xml
<Key KeyCode="32">
      <Normal> </Normal>
      <Shift> </Shift>
    </Key>
<Key KeyCode="71">
      <Normal>&amp;</Normal>
      <Shift>|</Shift>
    </Key>
```

Classic — sample combination rules (entity `&amp;` decodes to `&`):

```xml
<Juk>
      <Seq>&amp;v</Seq>
      <Out>Av</Out>
    </Juk>
<Juk>
      <Seq>K&amp;K</Seq>
      <Out>°</Out>
    </Juk>
<Juk>
      <Seq>n&amp;e2</Seq>
      <Out>n¡</Out>
    </Juk>
```

Unicode — `Xtra` on `V` (`র`/`ল`), `Delay` on both states of `C` (`ে`/`ৈ`), `DeInc1` on `Z` (`্র`/`্য`), `DeInc2` on `G` (`্`/`।`), `MoveL` on the shifted `A` (`র্`):

```xml
<Key KeyCode="86" Normal_Option="Xtra">
      <Normal>র</Normal>
      <Shift>ল</Shift>
    </Key>
<Key KeyCode="67" Normal_Option="Delay" Shift_Option="Delay">
      <Normal>ে</Normal>
      <Shift>ৈ</Shift>
    </Key>
<Key KeyCode="90" Normal_Option="DeInc1" Shift_Option="DeInc1">
      <Normal>্র</Normal>
      <Shift>্য</Shift>
    </Key>
<Key KeyCode="71" Normal_Option="DeInc2">
      <Normal>্</Normal>
      <Shift>।</Shift>
    </Key>
<Key KeyCode="65" Shift_Option="MoveL">
      <Normal>ৃ</Normal>
      <Shift>র্</Shift>
    </Key>
```

Unicode — representative combination rules (pure Unicode composed vowels, and a leading-space rule that inserts U+200D ZERO WIDTH JOINER):

```xml
<Juk>
      <Seq>্ি</Seq>
      <Out>ই</Out>
    </Juk>
<Juk>
      <Seq>ো</Seq>
      <Out>ো</Out>
    </Juk>
<Juk>
      <Seq> ু</Seq>
      <Out> ‍ু</Out>
    </Juk>
```

### 7.2 Special characters and prefix/suffix rules

| Character | Code point | Role (observed) |
|---|---|---|
| `♠` | U+2660 | 20 copies initialise the queue on layout switch; also appended by the backspace branch. Sentinel/padding only — never a user-visible output from either XML. |
| `‍` (ZWNJ) | U+200C | Appended by the `Xtra` option; appears literally in Unicode `Juk` sequences such as `র্` (`র` + U+200C + `্` + `্য`) and in their `Out`. |
| `‍` (ZWJ) | U+200D | Inserted by Unicode `Juk` outputs such as ` ু` → ` ‍ু`: the leading space is preserved in both `Seq` and `Out`, and a ZWJ is inserted after it. |
| `&` | U+0026 | Classic layout: produced by `Key KeyCode="71"` (`Normal`), and used as a prefix in 100+ classic `Juk` sequences (`&v`, `&w`, `&‡`, …). It is ordinary typed text, not an escape syntax. |
| leading space | U+0020 | Present verbatim in classic rules like ` ‡` → ` †`, ` ‰` → ` ˆ`, and in Unicode rules ` ু`/` ূ`/` ৃ` and ` ”` → ` “`, ` ’` → ` ‘`. Matching is on the exact suffix, spaces included. |

## 8. How the app chooses Bijoy ANSI vs Unicode output

* **Observed:** the decision is entirely *which layout XML is active*. `modKeyboard.curLayout` indexes `Layout()`, and every lookup is `Layout(curLayout).Key` / `.Juk`. There is no registry setting, menu item, string or method in the 662 MethodDefs named ANSI/Unicode conversion, no code-page switch, and no transliteration table beyond the two layouts. `frmDictionary` is a standalone help form; it has no call edges into the conversion path.
* **Observed:** `Bijoy Classic` outputs are Latin/Latin-Extended code points — e.g. `Key KeyCode="222"` yields `Õ` (U+00D5) unshifted and `Ó` (U+00D3) shifted; `Key KeyCode="71"` yields `&` (U+0026) / `|` (U+007C). Its `Juk` outputs are similarly Latin-1 symbols (`Av`, `B`, `°`, `ž`). These are the legacy **Bijoy ANSI** byte values (the `ANSI` convention of the installed font/application).
* **Observed:** `Unicode` outputs are Bengali code points — e.g. `Key KeyCode="79"` yields `গ` (U+0997) / `ঘ` (U+0998); digits `০`–`৯` (U+09E6–U+09EF) on VK 48–57; `Juk` `্ি` → `ই` (U+09CD U+09BF → U+0987).
* **Observed:** both kinds are emitted by the same `SendKey` → `AscW` → `SendKeyByte` → `SendInput` path, using `KEYEVENTF_UNICODE`. **Inferred:** there is no runtime ANSI↔Unicode conversion; "Bijoy ANSI" text is produced by sending the legacy Latin-1 code points, which legacy Bijoy-font software interprets as its own encoded glyphs, while the Unicode layout sends Bengali code points directly. A clone therefore needs no encoding converter — it needs the correct layout dictionary and the Juk/option state machine.

## 9. Casing / Shift behaviour and dictionary interaction

* **Observed:** for every keystroke the engine reads `My.Computer.Keyboard.ShiftKeyDown` and runs one of two near-identical branches that index the same `Key` dictionary. The `<Shift>` element is the output when Shift is down, `<Normal>` otherwise. The mapping is arbitrary data: e.g. classic `Key KeyCode="87"` has `Normal=h`, `Shift=q`; Unicode `Key KeyCode="79"` has `Normal=গ`, `Shift=ঘ`. There is no `ToUpper`/`ToLower` in the conversion path.
* **Observed:** `Shortcut/Shift` is independent of the per-key Shift mapping and only qualifies the layout hotkey. `myFunctions.DefineKey` maps function-key names `F1`…`F12` to VK `112`…`123`; other hotkey names are reduced with `AscW` of their first character (user strings `Shift + `, `Ctrl + `, `Alt + `).
* **Unknown:** Caps Lock, AltGr, and right-vs-left Shift handling were not observed in `IsHooked` (the editor has `chkLShift`/`chkRShift` controls, but no runtime branch using them was identified).
* **Observed (dictionary):** `clsLayouts.Juk` is a `Dictionary<string,string>` populated from `<Juks>/<Juk>` by `Dictionary.Add`; the engine uses `ContainsKey`, `get_Item`, `Count`, `EndsWith`. `Seq` values are unique in both layouts (checked), which is required by `Dictionary.Add`. `clsLayouts.Key` is a `Dictionary<int,ArrayList>` populated from `<Keys>/<Key>`; KeyCodes are unique in both layouts. `clsLayouts.Update()` clears both dictionaries and re-reads the same `Path`.
* **Observed:** no resource named like a word dictionary is embedded (`managed-artifact.json` lists only form/resources assemblies). `frmDictionary`'s only user strings are `English`, `lblEnglish`, `Label1`; its methods contain no conversion calls. **Inferred:** the "dictionary" relevant to conversion is the Juk dictionary, not that form.

## 10. Unknowns, anomalies, and facts that must not be guessed

1. Exact full IL is unavailable, so the arithmetic that turns `DeInc1`/`DeInc2` into a deletion count, the precise `delayTimer` decrement, and the exact number of backspaces in the erasure loop are inferred from anchors/constants (`ldc.i4.5`, `ldc.i4.2`, `sub.ovf`, `Right`/`Int`/`AddObject`) rather than decompiled source.
2. The low-level hook supplies `scanCode`, but no `field_accesses` entry for `scanCode` appears in `IsHooked`; layout lookup is by `vkCode`. Physical-keyboard/scan-code remapping is therefore not part of the observed conversion.
3. Some classic `Juk` entries have `Seq` identical to `Out` (e.g. `Â‚` → `Â‚`, `î~` → `î~`, `þ„` → `þ„`, `®Œ„` → `®Œ„`); others contain apparent data quirks (`ÿ~` → `ÿ‚‚`, `÷~` → `÷‚‚`, `ë~` → `ë‚‚`, `d¬„` → `d¬„`). They are preserved exactly; their intent is unknown.
4. Classic `Key KeyCode="55"` is `Normal=7`, `Shift=u` — unusual but verbatim. Classic has no digit-row mappings for `0`–`6`, `8`, `9`; the Unicode layout maps all ten digits.
5. The `ΓÖá` / `ΓÇî` strings reported by the REA provider are mojibake. Reading the raw #US bytes at the reported offsets shows the actual literals are the single characters U+2660 (`♠`, token `0x700026dd`) and U+200C (`ZWNJ`, token `0x7000270f`). The queue constants `9824` and `20` corroborate U+2660.
6. `AM` in `modKeyboard` is an *activation mode* field (see `rAM1`–`rAM3` strings), not an ANSI-mode flag. Do not interpret it as an encoding selector.
7. Whether injected `KEYEVENTF_UNICODE` events are delivered identically on every Windows version/target application is outside the static evidence; only the synthesis calls are observed.

## 11. `layout-data.json` structure (for clone implementations)

The companion file `_analysis/layout-data.json` is a lossless normalization; every string is retained both decoded and in its verbatim XML spelling.

```
{
  "schema_version": "1.0.0",
  "description": "...",
  "source_files": { "classic"|"unicode": { file_name, path, byte_length, sha256 } },
  "conventions": { ... meaning of each field ... },
  "layouts": {
    "classic"|"unicode": {
      "name": "<Name> text", "icon_name": "<IconName> text",
      "shortcut": { alt: bool, ctrl: bool, shift: bool, key_code: int },
      "shortcut_xml": { Alt, Ctrl, Shift, KeyCode } /* verbatim strings */,
      "counts": { keys: int, juks: int },
      "keys": [ {
        key_code: int, vk_name: string|null,
        normal: string, shift: string,                     // entity-decoded
        normal_xml_raw: string, shift_xml_raw: string,      // verbatim
        normal_option: string|null, shift_option: string|null,
        normal_codepoints: ["U+XXXX", ...], shift_codepoints: [...],
        xml_raw: string                                     // exact <Key> markup
      } ],
      "juks": [ {
        seq: string, out: string,                            // entity-decoded
        seq_xml_raw: string, out_xml_raw: string,            // verbatim
        seq_codepoints: [...], out_codepoints: [...],
        xml_raw: string                                     // exact <Juk> markup
      } ]
    }
  }
}
```

Consumption notes: iterate `layouts.<id>.keys` in array order (file order) to build `Key[key_code] = [normal, shift, normal_option, shift_option]`; iterate `juks` to build `Juk[seq] = out`; use the `*_codepoints` arrays when exact Unicode identity matters (ZWNJ/ZWJ/space); use `*_xml_raw` when reproducing the original file. The engine state machine is §6; there is no need for any external data beyond this JSON and the two option constants `KEYEVENTF_UNICODE = 4`, `KEYEVENTF_KEYUP = 2`, `INPUT_KEYBOARD = 1`, queue length `20`, sentinel `U+2660`, `MoveL` VKs `37`/`39`.

## 12. Minimal clone checklist (facts only)

1. Load the chosen layout's 34/41 keys and 433/35 juks from `layout-data.json`; reject duplicate `Seq` (the original uses `Dictionary.Add`).
2. On a low-level key-down, honour the layout shortcut (Alt+Ctrl+KeyCode 66 or 86 with Shift=false) before mapping; on activation reset the 20-character queue to `♠`×20.
3. Append `" "` for VK 32, `"\r\n"` for VK 13, and the ♠ sentinel for VK 8; keep `Que = Right(Que & text, 20)`.
4. Choose `<Shift>` or `<Normal>` via the Shift key state; apply `DeInc*`/`Delay`/`MoveL`/`Xtra` per §7.
5. Search `Juk` by shortest matching suffix of `Que`; on match erase the consumed characters, emit `Out` as Unicode code points, and update `Que`.
6. Synthesise each emitted code point as a Unicode key-down/key-up pair and suppress re-entry (`Pass`).
