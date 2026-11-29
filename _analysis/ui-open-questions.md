# 未解决问题与需要的技术手段

本文件列出 `_analysis/ui-spec.md` 中静态证据无法定论的部分。所有条目均基于未运行目标程序的分析；若后续获得明确授权，可在隔离环境中启动程序做运行时取证。

| # | 未解决问题 | 为什么静态证据不够 | 建议的具体技术手段 |
| --- | --- | --- | --- |
| 1 | 实际呈现的像素布局、颜色、字体是否与 IL 中的设计器值一致 | IL 只证明 `set_Location`/`set_Size`/`set_BackColor` 被调用，不证明 GDI+/主题/DPI 缩放后的实际绘制结果 | 在隔离的 Windows 虚拟机中启动副本，使用 `rea capture-native-ui-scenario` 或 UI Automation + 屏幕截图；对同一 DPI（96/120/144）分别捕获，并与 IL 数值逐项比对 |
| 2 | `AutoScaleMode=Font` 下的运行时坐标缩放 | 设计器写入的是 96 DPI、默认字体下的逻辑坐标；运行时按当前系统字体缩放 | 运行时 AX 查询每个控件的 `BoundingRectangle`；或在受控环境中设置 `SetProcessDpiAwareness` 并记录实际值 |
| 3 | `frmDlg` 的窗口标题（`Text`）设计器中未赋值，可能由调用方设置 | 静态 `InitializeComponent` 中没有 `set_Text`，`frmDlg_Load` 也未设置 | 查找 `frmDlg` 的所有实例化点（调用方 `new frmDlg` 后设置属性），或运行时查看窗口标题 |
| 4 | `frmMain` 托盘菜单在运行时动态插入的项在实际菜单中的顺序与勾选状态 | `frmMain_Load` 在索引 0 插入分隔符和 `English` 菜单项，并读取注册表；注册表初值未知 | 解析/设置 `HKCU\SOFTWARE\BijoyBayanno\Options` 后运行时捕获托盘菜单；或从 `Layouts\*.xml` 推导布局列表 |
| 5 | `Layouts\*.xml` 生成的 `comLayouts`/`comKey` 列表内容与顺序 | 设计器只留空 ComboBox，内容在 Load/Find 时由外部 XML 填充 | 解析 `Layouts/01 Bijoy Classic.xml` 与 `Layouts/03 Unicode.xml`，跟踪 `modFindLayouts::Find` 与 `My.Resources.Resources` 的属性 getter 调用 |
| 6 | 淡入淡出动画的实际时长与最终透明度 | 只观察到 `Interval=10`、步长 `0.01`、端点 `0/1` 和 `10000 ms` 常量，实际分支依赖 `FadeStatus` 与注册表 | 静态逐分支解释 `FadeTimer_Tick` 的控制流（可用 ILSpy 反编译核对），或运行时按 tick 采样 `Opacity` |
| 7 | 图标在多尺寸 ICO 中实际被选中的帧 | 已恢复 `iconData`、`bestImageOffset`、`bestBitDepth`、`bestBytesInRes`，但 Windows 选择哪一帧取决于请求尺寸与 DPI | 解析 ICO 目录并列出每帧尺寸/位深；运行时检查 `NotifyIcon.Icon`/`Form.Icon` 的 `Size` 与 `ToBitmap()` |
| 8 | 主题/视觉样式对 `FlatStyle=0`、`UseVisualStyleBackColor`、按钮边框的影响 | WinForms 控件外观由当前视觉样式渲染器决定，IL 只给出样式枚举值 | 在启用/禁用视觉样式的环境中对比截图；读取 `Application.UseVisualStyles` 与当前主题名 |
| 9 | `myButton` 的自定义绘制行为 | 元数据中未见 `OnPaint` 覆盖；其外观主要来自基类 `Button` + `Dock=Fill` + `FlatStyle=Flat` | 反编译 `myButton` 的全部 19 个方法确认无重写绘制；运行时点击/Shift 状态切换时截图对比 |
| 10 | `frmRegistration` 中隐藏或运行时显示的控件（如 4 个 `PasswordTextBox1..4`、`Label1`） | 设计器只设置 `Location/Size`，没有 `Visible=false`；运行时 `rHide` 字段控制显隐 | 静态跟踪 `frmRegistration` 方法中对 `Visible`/`Hide`/`Show` 的调用；运行时输入激活码前后截图 |
| 11 | Bengali 文本 `evsjv` 的字体回退与显示效果 | 已观察到字体 `SutonnyMJ`；若系统未安装该字体，实际渲染会回退 | 检查目标机器已安装字体；运行时 `TextBox.Font` 与 `Graphics.MeasureString` 对比 |
| 12 | z-order 列表的精确语义 | 已从 `Controls.Add` 调用顺序推断（已用 .NET Framework WinForms 验证：索引 0 为最上层，先加的控件在上层），但 TabControl/TabPage 内部以及父容器嵌套关系需逐层确认 | 用反编译器重建 `InitializeComponent` 的容器树；运行时通过 AX 的父子关系验证 |
| 13 | 窗口原生样式（WS_EX_LAYERED、无边框拖动、`ControlBox=false` 的标题栏行为） | IL 只覆盖 WinForms 属性，不含 P/Invoke 创建的原生窗口样式 | 对运行中的窗口调用 `GetWindowLong`/`GetWindowRect`，并用 REA `observe-native-ui` 读取 AX 属性 |
| 14 | 某些赋值目标在符号化 CIL 求值中因栈/重载歧义而落入 `?` 或数字占位 | 已通过逐条 IL 上下文核对主要控件；个别 `get_`/`Add` 重载仍可能误归属 | 用 ILSpy 反编译 `InitializeComponent` 为 C#/VB 源，与 `_assets/raw/ui/*.txt` 逐行交叉验证 |

## 限制声明

- 本任务**未执行** `BijoyBayanno.exe`；所有数字均来自 PE 字节、CLR 元数据 / IL 与 `.resources` 的反序列化数据。
- 上述"技术手段"多数需要启动程序；应在获得明确授权且隔离的环境中进行，不可在本次分析范围内实施。
- 静态证据可证明"代码设置了什么值"，不能单独证明"用户看到了什么"。
