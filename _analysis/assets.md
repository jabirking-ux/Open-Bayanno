# Visual Asset Catalogue — Bijoy Bayanno

All hashes are SHA-256 (lowercase hex). All source files were opened read-only; the EXE was never executed or modified. Every copied/extracted byte stream was hashed before and after writing and matched.

## 0. Evidence and source identity

| Item | Value |
|---|---|
| Source dir | `C:\Program Files (x86)\Ananda Computers\Bijoy_Bayanno\` |
| EXE | `BijoyBayanno.exe`, 1,134,592 B, `30fa4653077c24537ba499bd8cdbce07a6482d4441f1b74af54186bd26f58060` |
| Evidence 1 | `_rea/pe-resources.json` (7 PE resources, exact offsets/lengths/hashes) |
| Evidence 2 | `_rea/managed-artifact.json` (9 embedded `.resources` blobs, lengths/hashes) |
| Tooling | Windows PowerShell 5.1 (`powershell.exe`), .NET Framework / System.Drawing / BinaryFormatter; PowerShell 7 + `Get-FileHash`; small JS scripts under `_tools/` |
| Reproduction script | `_tools/extract-assets.ps1` — re-runs deliverables 1–2 and prints `ALL EXTRACTIONS VERIFIED` |
| Machine-readable data | `_tools/extract-report.json`, `_tools/image-inspection.json`, `_tools/ico-inspection.json`, `_tools/resources-decode.txt`, `_tools/embedded-streams.json`, `_tools/embedded-icon-streams.json`, `_tools/thumbsdb-images.json`, `_tools/inventory.json` |

## 1. Original visual files (byte-identical copies)

Destination root: `_assets/originals/`. Source prefix: `C:\Program Files (x86)\Ananda Computers\Bijoy_Bayanno\`.

| Source (relative) | Bytes | SHA-256 | Destination | Format |
|---|---:|---|---|---|
| `Bijoy(Bayanno).bmp` | 101240 | `ae3815ce9d8a73fa14b976cb9fc3e53af1b6a4b4ca272c95548a62fa569ad2b8` | `_assets/originals/Bijoy(Bayanno).bmp` | BMP 496x68, 24bpp |
| `Ekushe.bmp` | 101240 | `4d4c990549a49e1d30b2f7b149f72b5678d008d8338854f315a9f33d0e5879e4` | `_assets/originals/Ekushe.bmp` | BMP 496x68, 24bpp |
| `Bijoy52.ico` | 136606 | `e8a732f8533f0ff936b692e34caa452db4388739a74974b295bdea9969ca24e5` | `_assets/originals/Bijoy52.ico` | ICO, 5 images (128/96/64/48/32), 32bpp |
| `Icons\Classic.ico` | 3606 | `c5a230a47c536fed4546ed2e528cdf4eb0a08381830bfa1719ddefd8f6593aa8` | `_assets/originals/Icons/Classic.ico` | ICO, 2 images (16x16, 24x24), 32bpp |
| `Icons\Unicode.ico` | 3606 | `7e3b1f7c48633ec7bcbf79d110564688cfdd3cbfb4f7f7812381deb0c8107658` | `_assets/originals/Icons/Unicode.ico` | ICO, 2 images (16x16, 24x24), 32bpp |
| `Icons\Thumbs.db` | 9216 | `c47d413b47d9891de853aa3bfe6660ea2fbe40fb1db1ffc75663344aed7437b9` | `_assets/originals/Icons/Thumbs.db` | OLE Compound File thumbnail cache, 6 JPEGs (see §5) |

### 1.1 BMP structure (exact values)

Both BMPs are structurally identical apart from pixel bytes:

| Field | `Bijoy(Bayanno).bmp` | `Ekushe.bmp` |
|---|---|---|
| Signature | `BM` (0x4D42) | `BM` |
| `bfSize` | 101240 | 101240 |
| `bfReserved1`, `bfReserved2` | 0, 0 | 0, 0 |
| `bfOffBits` (pixel data offset) | 54 | 54 |
| DIB header | BITMAPINFOHEADER, `biSize`=40 | same |
| `biWidth` x `biHeight` | 496 x 68 (bottom-up) | 496 x 68 |
| `biPlanes` / `biBitCount` | 1 / 24 | 1 / 24 |
| `biCompression` | 0 = BI_RGB (uncompressed) | 0 = BI_RGB |
| `biSizeImage` | 101186 | 101186 |
| `biXPelsPerMeter` / `biYPelsPerMeter` | 2834 / 2834 | 2834 / 2834 |
| `biClrUsed` / `biClrImportant` | 0 / 0 | 0 / 0 |
| Palette | none (24bpp, no colour table) | none |
| Pixel bytes | file offset 54 .. 101239 (101186 B); row stride 1488 = 496*3, 68 rows = 101184 B + 2 trailing pad bytes | same |
| Pixel-data SHA-256 | `2dc02e9b4d987bf97b19fcbf0dfe4e6bf289450150fed9b4eb264a29f11655a7` | `93fbb6c2293d39a6eeb3ec3f78d011c7c11b06bcaa7e7376dff705308b026fb7` |

### 1.2 ICO structure (exact values)

All three ICOs use `ICONDIR { reserved=0, type=1, count=N }` followed by `count` 16-byte `ICONDIRENTRY` records. Each embedded image is a 40-byte BITMAPINFOHEADER DIB with the height field doubled (XOR bitmap + 1-bit AND mask), `BI_RGB` compression, no palette beyond the default, 32bpp (BI_RGB with alpha channel stored in the high byte), x/y pixels-per-metre = 0, `clrUsed`=`clrImportant`=0.

| ICO | Count | Directory bytes | Image | W x H (declared / visual) | DIB `height` | bpp | `biSizeImage` (XOR bytes) | AND mask bytes | `bytesInRes` | `imageOffset` | Image SHA-256 | Extracted to |
|---|---:|---:|---|---|---:|---:|---:|---:|---:|---:|---|---|
| Bijoy52.ico | 5 | 86 | 0 | 128x128 / 128x128 | 256 | 32 | 65536 | 2048 | 67624 | 86 | 1861829bc407733bbc48c13a220cb26beaebf18320bc998af267c6fd9be34c2f | ico-images/Bijoy52-img0-128x128-32bpp.dib |
| Bijoy52.ico |  |  | 1 | 96x96 / 96x96 | 192 | 32 | 36864 | 1152 | 38056 | 67710 | 51ceb05cf153c9b30ac297274e86ab536fdc05c3af7ad0552358d2dbcefbf98a | ico-images/Bijoy52-img1-96x96-32bpp.dib |
| Bijoy52.ico |  |  | 2 | 64x64 / 64x64 | 128 | 32 | 16384 | 512 | 16936 | 105766 | 627f9ea877615497598b51c258c809c45e0388ee6135e2d719114f45ddc7fad1 | ico-images/Bijoy52-img2-64x64-32bpp.dib |
| Bijoy52.ico |  |  | 3 | 48x48 / 48x48 | 96 | 32 | 9216 | 384 | 9640 | 122702 | 7286e24d9fc3520eb6e68c415116f3732f409e5b55973a72d59b300f53e7a0a5 | ico-images/Bijoy52-img3-48x48-32bpp.dib |
| Bijoy52.ico |  |  | 4 | 32x32 / 32x32 | 64 | 32 | 4096 | 128 | 4264 | 132342 | 8ac9cce85fec116a23d0e2ee0a1a20f5c9bd83c87809e0fa157aae90c92964af | ico-images/Bijoy52-img4-32x32-32bpp.dib |
| Classic.ico | 2 | 38 | 0 | 16x16 / 16x16 | 32 | 32 | 1024 (sizeImage field = 1088) | 64 | 1128 | 38 | e2cd4d0674f38326a4a4a9ff01c9d6354ea95a9192ea80436f4d9b8244417dfd | ico-images/Icons_Classic-img0-16x16-32bpp.dib |
| Classic.ico |  |  | 1 | 24x24 / 24x24 | 48 | 32 | 2304 (sizeImage field = 2400) | 96 | 2440 | 1166 | c3256380fb598a0396a490b42aa6c1c36513297d5355595dc465355916525e0c | ico-images/Icons_Classic-img1-24x24-32bpp.dib |
| Unicode.ico | 2 | 38 | 0 | 16x16 / 16x16 | 32 | 32 | 1024 (sizeImage field = 1088) | 64 | 1128 | 38 | 9e1ee6c6efce058e2903c27280972b3c228719919d92c4e2bb944d9d4973ce31 | ico-images/Icons_Unicode-img0-16x16-32bpp.dib |
| Unicode.ico |  |  | 1 | 24x24 / 24x24 | 48 | 32 | 2304 (sizeImage field = 2400) | 96 | 2440 | 1166 | 4d2c4819f9d252a755b7ea94a4cf1b931e6a32a12986c1d07e579c3f4057673f | ico-images/Icons_Unicode-img1-24x24-32bpp.dib |

The `biSizeImage` values reported in the DIB header for Classic/Unicode (1088 / 2400) count XOR+AND together; the XOR bitmap itself is `width*height*4`. `Bijoy52.ico`'s five images are byte-for-byte identical to the five PE RT_ICON payloads in §2.

## 2. PE icon resources extracted from `BijoyBayanno.exe`

Destination: `_assets/pe-icons/`. Offsets are absolute file offsets in the EXE, taken verbatim from `_rea/pe-resources.json`. Each payload hashes exactly to the evidence SHA-256.

| Resource | EXE offset | Bytes | SHA-256 | Dimensions / depth | Destination |
|---|---:|---:|---|---|---|
| RT_ICON id 2 | 997168 | 67624 | `1861829bc407733bbc48c13a220cb26beaebf18320bc998af267c6fd9be34c2f` | 128x128, 32bpp; DIB height 256 (XOR 65536 B @+40, AND 2048 B @+65576) | `pe-icon-2-128x128-32bpp.bin` |
| RT_ICON id 3 | 1064792 | 38056 | `51ceb05cf153c9b30ac297274e86ab536fdc05c3af7ad0552358d2dbcefbf98a` | 96x96, 32bpp; DIB height 192 (XOR 36864 B, AND 1152 B) | `pe-icon-3-96x96-32bpp.bin` |
| RT_ICON id 4 | 1102848 | 16936 | `627f9ea877615497598b51c258c809c45e0388ee6135e2d719114f45ddc7fad1` | 64x64, 32bpp; DIB height 128 (XOR 16384 B, AND 512 B) | `pe-icon-4-64x64-32bpp.bin` |
| RT_ICON id 5 | 1119784 | 9640 | `7286e24d9fc3520eb6e68c415116f3732f409e5b55973a72d59b300f53e7a0a5` | 48x48, 32bpp; DIB height 96 (XOR 9216 B, AND 384 B) | `pe-icon-5-48x48-32bpp.bin` |
| RT_ICON id 6 | 1129424 | 4264 | `8ac9cce85fec116a23d0e2ee0a1a20f5c9bd83c87809e0fa157aae90c92964af` | 32x32, 32bpp; DIB height 64 (XOR 4096 B, AND 128 B) | `pe-icon-6-32x32-32bpp.bin` |
| RT_GROUP_ICON id 32512 | 1133688 | 76 | `3a77c574ab004ba3f6403000af7e672bdd4ff5ab71ce9a477a1adc2fe339a02c` | metadata only: 5 GRPICONDIRENTRY records at +6,+20,+34,+48,+62 pointing at ids 2..6 | `pe-groupicon-32512-76b.bin` |

All RT_ICON payloads are 40-byte BITMAPINFOHEADER DIBs, planes=1, `biCompression=BI_RGB`, `x/yPixelsPerMeter=0`, `clrUsed=clrImportant=0`, implied masks R=0x00FF0000, G=0x0000FF00, B=0x000000FF, A=0xFF000000. Non-visual resources (RT_VERSION id 1 at file offset 996264, 900 B, `33d59a9ac5046c8cf4ae4229590ee3e140f2f74ff8761c48a6d0560c343917d4`) were not treated as visual assets.

## 3. Embedded .NET `.resources` blobs

The CLI header resource directory is at RVA 8272, which maps to file offset 1104 (`.text` section: RVA 8192 / raw 1024). Each manifest resource is stored as `[uint32 length][payload]`; the `declared_offset` values in `_rea/managed-artifact.json` address the length prefix. Destination: `_assets/embedded/`. Every length prefix and payload hash matched the evidence.

| Resource | `declared_offset` | Payload file offset | Bytes | SHA-256 | Destination |
|---|---:|---:|---:|---|---|
| `frmOptions.resources` | 0 | 1108 | 3116 | `8266bc266b4d9087e321a159ea4ac34ea4c92476191c4a6bdddf086d20c31191` | `_assets/embedded/frmOptions.resources` |
| `Resources.resources` | 3120 | 4228 | 320549 | `1c7b3a0fc7ef61011f34d03dcd1d69f6c654d2e33c5c9526461dfcb72c22a3a3` | `_assets/embedded/Resources.resources` |
| `frmLayoutCreator.resources` | 323673 | 324781 | 18508 | `ded02d32b02863b9ead15c43e026772927f047ada42a37c9546f4b4b754dbe93` | `_assets/embedded/frmLayoutCreator.resources` |
| `myButton.resources` | 342185 | 343293 | 180 | `e13ed2c59366d0eea74863fd71a81f0cb977cce1edfde304fc538690a4f6ac89` | `_assets/embedded/myButton.resources` |
| `frmRegistration.resources` | 342369 | 343477 | 130664 | `c089d200ba40bb1a4323a415e6b609f280c034aada22757f6cb20f0182c8bac4` | `_assets/embedded/frmRegistration.resources` |
| `frmDlg.resources` | 473037 | 474145 | 180 | `e13ed2c59366d0eea74863fd71a81f0cb977cce1edfde304fc538690a4f6ac89` | `_assets/embedded/frmDlg.resources` |
| `frmDictionary.resources` | 473221 | 474329 | 180 | `e13ed2c59366d0eea74863fd71a81f0cb977cce1edfde304fc538690a4f6ac89` | `_assets/embedded/frmDictionary.resources` |
| `frmMain.resources` | 473405 | 474513 | 300431 | `4fdd2c517a613d45487ffa6acb6869986115d240964362c73ca36247b839f330` | `_assets/embedded/frmMain.resources` |
| `frmSplash.resources` | 773840 | 774948 | 64127 | `08b90a2486df2943894961bf097da5582ae5e1d9a3929b37dc38edf9d56e1d15` | `_assets/embedded/frmSplash.resources` |

The three 180-byte blobs (`myButton`, `frmDlg`, `frmDictionary`) are empty resource sets (0 entries) with identical hashes. Sum of the 9 payload lengths plus 9 four-byte prefixes = 837,971 = the CLI `resources_size` in the evidence, confirming complete coverage.

## 4. Embedded visual objects (decoded)

All 26 objects were decoded successfully with Windows PowerShell 5.1 + `System.Resources.ResourceReader.GetResourceData` + `BinaryFormatter.Deserialize` (no blocker). For each object:

- `_assets/embedded/raw/<resource>/<n>-<key>.bin` — the exact BinaryFormatter-serialized payload (byte-exact).
- `_assets/embedded/exact/<resource>/<n>-<key>.<ext>` — the byte-exact original image stream extracted from inside the serialized object. For `System.Drawing.Bitmap` objects the stream begins at raw offset 161, with its length as `uint32` at raw offset 156. For `System.Drawing.Icon` objects the ICO begins at raw offset 255, with its length as `uint32` at raw offset 250.
- `_assets/embedded/recovered/<resource>/<n>-<key>.png|.ico` — deserialized image re-saved losslessly (PNG) or saved as ICO. Icons are byte-identical to their exact streams; bitmaps are re-encoded and therefore have different hashes but identical pixels/dimensions.

| Resource / key | Type | Serialized payload: bytes / SHA-256 | Exact stream: raw offset, length, SHA-256 | Exact stream format / size / depth | Recovered file SHA-256 |
|---|---|---:|---|---|---|
| frmMain / btnMinimize.Image | Bitmap | 1502 / `1acc18f127717fea85dd26c9f32833888477376497ca9bf074baeccf88645869` | 161, 1340, `1ae451f96d5df0d8dac0ff87f43cd9690f76a5a16cf6ff390d12cf1c7e587ab2` | PNG 20x20, 8-bit RGBA (color type 6) | `42d58496fa710aef54e3c74a9f91e3dd349b30b8b1378c1062014bddaf52729a` |
| frmMain / $this.Icon | Icon | 297342 / `ac6f326af17fe04fe316a78d366293ed26cac7df6b4b670026241897848e3302` | 255, 297086, `9b14cc4a455d2b3521d8037f3d8d1dfb46fa7e07e0f95e3bfe4d368b084e3471` | ICO, 9 images: 16/24/32/48 px @8bpp + 16/24/32/48 px @32bpp + 256x256 @32bpp (270376 B) | `9b14cc4a455d2b3521d8037f3d8d1dfb46fa7e07e0f95e3bfe4d368b084e3471` |
| frmMain / btnDrag.Image | Bitmap | 1077 / `81c6896b40a4b68b9ae052637a62cf46af10c9941b37a278d106acc6f2f2404d` | 161, 915, `8efaf26c73e0ab0047133291406efb45e8c9fab8bfcb4959a9c3084dbfda28c2` | PNG 77x21, 8-bit RGBA | `61b00cc0ea8ea88e64228cdb09a4d7b1d62b0c36805d99a1e093453d720bc041` |
| frmOptions / $this.Icon | Icon | 2806 / `19257a7a286298f57fc13d532913d1b40022e6ff5f3d121121155ff3c7e3ead9` | 255, 2550, `4577bedfa435704bb537dfc70bb5afbe8658dca04aa02026fd4a2aa8d868c1bf` | ICO, 2 images: 16x16 @8bpp (1384 B), 16x16 @32bpp (1128 B) | `4577bedfa435704bb537dfc70bb5afbe8658dca04aa02026fd4a2aa8d868c1bf` |
| frmLayoutCreator / $this.Icon | Icon | 18198 / `b2ed63f324c962fbef50ec37321550d5b2a43d53dbe0ab109ffb6acf2aa0f20b` | 255, 17942, `e63782aa854b53f104e77806ad280107025a274a0327f9cc9781c8dcb5968e81` | ICO, 6 images: 48x48 (1640 B), 16x16 (296 B), 48x48 (3752 B), 16x16 (1384 B), 48x48 (9640 B), 16x16 (1128 B) | `e63782aa854b53f104e77806ad280107025a274a0327f9cc9781c8dcb5968e81` |
| frmRegistration / LogoPictureBox.Image | Bitmap | 62136 / `77f3180d02dd04b68b04e43af4d84172a34c8840ca7b51b6648c1cecd4089b03` | 161, 61974, `6d2f6c07aeccad0b332744248626e010aeb37204f0154653c3702b881534253f` | BMP 286x72, 24bpp | `be260227728554cbcbbce52fb0dec1f44e9eea9713bd418fc87931c56197d80f` |
| frmRegistration / PictureBox1.Image | Bitmap | 6232 / `22ace1480f68902ccfb8a0adae02db6bfdf211a607c116a4ff39d306a8aa4600` | 161, 6070, `de49563616c050255af27981e57ab90a6a3a7da298bb126b879e6280985134a3` | PNG 396x87, 8-bit RGBA | `b313e9f7bee8d4f86ca87a85454e08f9c4171cfb77f3ac164a2a8d8f27e0fffd` |
| frmRegistration / PictureBox1.InitialImage | Bitmap | 61848 / `d6eb5dcad77453d72b05e36abad98487e26b2806d1812eac8922624b95095448` | 161, 61686, `ffc796e9e0671bad3839fbec417668c91ffd7e2c9edb9fd4ce54aa08ababf6e7` | BMP 285x72, 24bpp | `8b398697021c347ac8c183ba3d9e5ce011ae027d0266efba6b71d2e2305f85a2` |
| frmSplash / $this.BackgroundImage | Bitmap | 63787 / `2cdbd471cd85da8decc52eaaaf9aae863eb327369b4962883d2dc973018dd436` | 161, 63625, `e5316c5eae9fec6f0d47bd925453b0c0ba0553798e90e9269efaa0c136af3638` | JPEG 240x277, 24bpp (Adobe/EXIF metadata) | `c4db4f030ec602b56a1ca32324b9c960c7971d746efbf0387fd8165cc89f40b5` |
| Resources / SysTray | Bitmap | 5679 / `92a13b24c986bd6564c1a27c132a578f46df6930581b4fd7e7a9dceebc77362b` | 161, 5517, `3e9c1bcf7e19515b68cc1b420be7caae0b6b9d1b8d2c6940086053f793b101ed` | PNG 168x31, 8-bit RGBA | `50a367286f3acaad56e565a3251be6eea8205a5f3dcbb303669d8794978006f3` |
| Resources / Main16 | Bitmap | 967 / `984a9361980299fdd25bef6545758b4eb35c3bc37236d99b27e6dcd672a31e50` | 161, 805, `61ab76b434404c2c980b6b6d55e0d80300340712d691ef042569c5c66c743f66` | PNG 16x16, 8-bit RGBA | `fd2a0354b835c92b8824c086c4989cdee2de72193b4af2da2aaf037fd0ed995c` |
| Resources / Close3 | Bitmap | 1116 / `a918de8930996c3ad9ee45649240e133cbf86eb6cecd1f96c6801fd472c027ff` | 161, 954, `e04efeab7390ac1e859b7da4636b0202fd7967e88dc5260f201e84da90452cee` | PNG 16x16, 8-bit RGBA | `a20b1d1aa387d03983f1c175fe2747214ea6427f97d6123be500f6ad19f03087` |
| Resources / Close2 | Bitmap | 832 / `9ce41ba2d8d856cb34fe383d04f214be6681d83955582e851bfc5cdb27f55cf3` | 161, 670, `16b9277afb96c5ed44c3369eb51ef9424fd3137b18042b39c90595dbec76c4ad` | PNG 16x16, 8-bit RGBA | `7e6c537e534e7c0117752ecd0d9f9db216d0e1e78cdf8b6691401cc0f8e0c8c8` |
| Resources / TopBar | Bitmap | 8189 / `8d40def88c7f5dd4ccdef991f034c1d9b726449b28827b0390f53414a5652b8b` | 161, 8027, `7788999acb090b0794fa91c1084d084c76ca3c84fe96f769f0a7892b6d061cda` | PNG 254x28, 8-bit RGBA | `9579489851b281524fdf3860a24eedd6012d4b1fd93864ba25b349a4c268a806` |
| Resources / Minimize | Bitmap | 1601 / `4f558fb535c005c13df9e418d1f6aa3b6c62066a89a9b643b0108374977198f3` | 161, 1439, `217e2d50f4dd73a43d4409c1627caa2a78d1bcc33ea8f1311733aab9f5082fc4` | PNG 20x20, 8-bit RGBA | `9678ca402c01be92672ef836fd6fdb5f0549115e027e6a07ed26ea3bb1576cd4` |
| Resources / Capture | Bitmap | 826 / `b967f4ca9c8088a9ac4c93862740328e4a3e956ce850fe8269704f10d6f886b5` | 161, 664, `f362e26b11c8bd5aff1c8f64edcd7bfee99d89ed8ba6bcef1da5339c3678cb88` | JPEG 1x30, 24bpp | `342a00bce8afded2134617f5fb05f6ce12d887088ac652cfc47e55872ac10871` |
| Resources / kb | Bitmap | 498 / `63ada06c523f844a4edb494118b6b8d07115f31072bbb8809440429156b1fde8` | 161, 336, `28f1d14fe355bf0e101cbfb77014d48edd0147586b232c85b6cbd85bd296477a` | PNG 16x16, 8-bit RGBA | `348495b345a6b84c2522080a93a7c0468ec07e88518495c8bc15efd3ea85e116` |
| Resources / tools | Bitmap | 3718 / `e5c664b6200b0aac2d56122f88cdebc9d859ba3cae33b8cd110600f22866a324` | 161, 3556, `b1573692ab4ca668088f2ed76668b00d74ed8ce3beb3b7b3fe1a5cc539dc3dbb` | PNG 16x16, 8-bit RGBA | `c245417b639dfd2d7b88d0f8541595a1eded4b7119805a8edfad51107adb1091` |
| Resources / Bar | Bitmap | 472 / `017f507d9c9e17f402e13732842a061cc14c4d81f42fad6b584c19a71a4751d2` | 161, 310, `d3cf460ee53fc18e24b21081ac62bdcef63f84b53785f97d81371303cd60c7a2` | BMP 1x64, 24bpp | `75aa52014832e6a4e06a46dd37d9792387ba338c64d12781106dfa7601372310` |
| Resources / Win | Bitmap | 1034 / `4809ee3e140b9f6655e5311f636a4828f3283733d92372a8ffade2240a0688c2` | 161, 872, `baf5cdb1cb12f8f1b37387c122c4a454cc85db13211187bff201cb7e3cf2a5b6` | PNG 16x16, 8-bit RGBA | `a22c4e9949cd93dde4126f298bd1df187aedfb1b99c04f6343a0736fd81d5ef5` |
| Resources / Close | Bitmap | 894 / `fc559fdfec7dc0cf0f88a3ddb00ec60bf3743b484ecaee25ec33040cb6f605ba` | 161, 732, `7a767e5b699d34e7e85cfabef09d71d67974210c1b5a44e8b4889338860e96f1` | PNG 16x16, 8-bit RGBA | `eb262c7f6a44d8586489fdf4c79f8857cbdcd95cf4a560ebe79c74841966bcb8` |
| Resources / DragBar | Bitmap | 3036 / `37f2bcb4bea369bf953db60489e8aad45abea65bf60af8f1880aa6d37c6fcf0b` | 161, 2874, `a1d26c423433f33c50aa9e0564107187cd419e88ecd446a17760560e8e6ee8a7` | PNG 10x26, 8-bit RGB (color type 2) | `b462213608a96d7ead00466d7a5f1d2cdc7179d7c194e8b3420cd91723e63acd` |
| Resources / show | Bitmap | 805 / `f7a201f9c774294df6cfe4acab4bed8f21d457e9154c0a08a15798b5364299dc` | 161, 643, `1fa6211c27168cc6ecd7a89cd84b9b864c9bf151f27389f3e226fb79b57ef4df` | PNG 16x16, 8-bit RGBA | `35313a07fc3ad117427c6d67a9b56e32e5738aab8836341f8769f4f19e4c1aba` |
| Resources / Main | Bitmap | 1444 / `1b3a531ef3cd5152df41f2fe5ead15bc447f9dadc15431ab6a92cda8ff34f8d6` | 161, 1282, `4297238a399d6d69de0478355983af1ab39fcc198e8caa77ce76b308836b8268` | PNG 24x24, 8-bit RGBA | `35a08f40abf568b0f3219098ef19222a133f61a2041807632fbdac2e545173ef` |
| Resources / BanN | Icon | 288190 / `d4b243f80a5f5929c8392a31fd55f6fd66998fcd5023b76f11df58de614df010` | 255, 287934, `320d0f4dac55a388e64055370d1bec10b0783f69e5eca36b0c5694a655682f4b` | ICO, 5 images: 16x16 (1128 B), 24x24 (2440 B), 32x32 (4264 B), 48x48 (9640 B), 256x256 (270376 B), all 32bpp | `320d0f4dac55a388e64055370d1bec10b0783f69e5eca36b0c5694a655682f4b` |
| Resources / XKey | Bitmap | 448 / `01258f2533bea6af51258d442746541822fe430e322aad0caa80400ce77807a4` | 161, 286, `15d3c71bf19b03765048e327f8a013b32bf92b7db61ed4190367347f02901220` | PNG 16x16, 8-bit RGBA | `3c9e92ddd5758f06fe7c0500dc80ed822f15b97587316960cc113ae9fd125328` |

Note: the `biSizeImage` field in the Classic/Unicode DIBs (1088 and 2400) is larger than the XOR payload (1024 and 2304) because it includes the AND mask; the stored `bytesInRes` (1128 and 2440) is authoritative.

## 5. Thumbnail cache (`Thumbs.db`)

`Icons/Thumbs.db` is an OLE Compound File (header `D0 CF 11 E0 A1 B1 1A E1`). Six JPEG streams were located by `FF D8 FF` / `FF D9` markers and extracted byte-exactly to `_assets/originals/thumbsdb-images/`. All decode as 24x24 thumbnails (thumb-3 has a non-standard Huffman table but its SOF header reports 24x24).

| Thumbnail | Offset in Thumbs.db | Bytes | SHA-256 | Destination |
|---|---:|---:|---|---|
| 1 | 2060 | 979 | `59ea9f5281a834f4952f90567eef8b3afc4db3b2d99863fb148a75ee454567c6` | `_assets/originals/thumbsdb-images/thumb-1.jpg` |
| 2 | 3148 | 977 | `a9720758d7f54e4274e735cd3352baba17f596560743afd5d2c72d3700ffd356` | `_assets/originals/thumbsdb-images/thumb-2.jpg` |
| 3 | 4172 | 1508 | `aae2bf84de5ca9f465b9350623ef8cd6271c0e2472433c4caeb1d1b784356e0c` | `_assets/originals/thumbsdb-images/thumb-3.jpg` |
| 4 | 5708 | 1009 | `09d06ea91072f38c567e92711db6d8ac92fc035ef8ac2658fe904480a539fe0a` | `_assets/originals/thumbsdb-images/thumb-4.jpg` |
| 5 | 6860 | 1042 | `c1d0cb5a9065326e8e0b075f30efdaffc5074c76476f9da30403ca7b02f7ad2f` | `_assets/originals/thumbsdb-images/thumb-5.jpg` |
| 6 | 7948 | 1013 | `6e854309cb0ff5cf36aa922fe8e600d175d4cab53e8ace24e708f22ff319a794` | `_assets/originals/thumbsdb-images/thumb-6.jpg` |

## 6. Exact reproduction steps

1. **Verify the source.** `Get-FileHash -LiteralPath 'C:\Program Files (x86)\Ananda Computers\Bijoy_Bayanno\BijoyBayanno.exe' -Algorithm SHA256` must return `30fa4653077c24537ba499bd8cdbce07a6482d4441f1b74af54186bd26f58060`.
2. **Copy originals.** `Copy-Item -LiteralPath <source> -Destination <dest> -Force` for the six files in §1; hash before and after each copy.
3. **Extract PE icons.** Open the EXE as a binary file; for each of the 5 RT_ICON rows in §2 seek to `EXE offset`, read `Bytes` bytes, write to `_assets/pe-icons/<Destination>`. Verify against the listed SHA-256. The group-icon directory at 1133688 is a 76-byte metadata payload; the RT_VERSION payload at 996264 is not visual.
4. **Extract embedded `.resources`.** Map CLI resource RVA 8272 to file offset 1104 via the PE section table (`.text`: RVA 8192, raw 1024). For each row in §3, read `uint32` at `1104 + declared_offset` (must equal `Bytes`), then copy `Bytes` bytes starting at `1104 + declared_offset + 4` to `_assets/embedded/<Resource>`. Verify hash.
5. **Decode objects.** In Windows PowerShell 5.1: `Add-Type -AssemblyName System.Drawing`; open each blob with `New-Object System.Resources.ResourceReader($stream)`; enumerate entries, call `GetResourceData($key, [ref]$typeName, [ref]$data)`, write `$data` to `_assets/embedded/raw/...`; deserialize with `New-Object System.Runtime.Serialization.Formatters.Binary.BinaryFormatter` and `Deserialize($ms)`. Save `System.Drawing.Bitmap` as PNG and `System.Drawing.Icon` via `Icon.Save()`.
6. **Extract byte-exact embedded streams.** For bitmaps: length = `uint32` at raw offset 156, data = raw bytes `[161, 161+length)`; for icons: length = `uint32` at raw offset 250, ICO = raw bytes `[255, 255+length)`. Save under `_assets/embedded/exact/`. Hashes are in §4.
7. **ICO payloads.** Parse `ICONDIR` (6 bytes) + `count` x 16-byte entries; entry image data is at `imageOffset` with `bytesInRes` bytes. Save each to `_assets/ico-images/`; hashes are in §1.2.
8. **Thumbs.db.** Scan the OLE file for `FF D8 FF` starts and matching `FF D9` ends; extract to `_assets/originals/thumbsdb-images/`; hashes in §5.
9. **One-command replay.** Steps 1–4 are implemented in `_tools/extract-assets.ps1`; run `powershell.exe -NoProfile -ExecutionPolicy Bypass -File _tools\extract-assets.ps1` and expect `ALL EXTRACTIONS VERIFIED`.

## 7. Verification summary

- All 6 original files: SHA-256 unchanged after copy.
- All 5 PE RT_ICON payloads + RT_GROUP_ICON directory: SHA-256 matches REA evidence exactly.
- All 9 embedded `.resources` blobs: 4-byte length prefix and payload SHA-256 match REA evidence exactly.
- All 26 embedded visual objects decoded; 22 byte-exact original streams + 4 ICO streams recovered; 26 viewable PNG/ICO images written.
- 9 ICO-contained images (5 from `Bijoy52.ico`, 2 from `Classic.ico`, 2 from `Unicode.ico`) extracted with hashes; the 5 `Bijoy52.ico` images are byte-identical to the PE icon resources.
- 6 JPEG thumbnails extracted from `Thumbs.db`.
- No blockers: BinaryFormatter decoding succeeded using Windows PowerShell 5.1 / .NET Framework. (`System.Resources.ResourceReader` in .NET 8 cannot deserialize these objects, but the .NET Framework reader can.)
- The source EXE and installation directory were never modified.
