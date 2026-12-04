using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace BijoyBayanno;

/// <summary>Implemented by flat, theme-aware dialogs so a theme change repaints them.</summary>
internal interface IThemeAwareForm
{
	void ApplyVisualTheme();
}

/// <summary>Shared flat/rounded chrome for the small onboarding dialogs.</summary>
internal static class UiTheme
{
	internal static readonly Font TitleFont = new Font("Segoe UI", 16f, FontStyle.Bold);
	internal static readonly Font HeadingFont = new Font("Segoe UI", 13f, FontStyle.Bold);
	internal static readonly Font BodyFont = new Font("Segoe UI", 9f);
	internal static readonly Font SmallFont = new Font("Segoe UI", 8.5f);
	internal static readonly Font CardFont = new Font("Segoe UI", 10.5f, FontStyle.Bold);
	internal static readonly Font ButtonFont = new Font("Segoe UI", 9f);

	internal static Color Back { get { return Theme.IsDark ? Theme.DarkBack : Color.FromArgb(247, 249, 252); } }
	internal static Color Surface { get { return Theme.IsDark ? Color.FromArgb(37, 41, 49) : Color.White; } }
	internal static Color SurfaceAlt { get { return Theme.IsDark ? Color.FromArgb(48, 53, 63) : Color.FromArgb(238, 242, 247); } }
	internal static Color Text { get { return Theme.IsDark ? Theme.DarkText : Color.FromArgb(31, 38, 49); } }
	internal static Color Muted { get { return Theme.IsDark ? Color.FromArgb(158, 169, 185) : Color.FromArgb(104, 116, 133); } }
	internal static Color Border { get { return Theme.IsDark ? Color.FromArgb(72, 80, 93) : Color.FromArgb(211, 218, 227); } }
	internal static Color Accent { get { return Theme.IsDark ? Color.FromArgb(74, 144, 224) : Color.FromArgb(32, 105, 184); } }

	internal static void Round(Control control, int radius)
	{
		try
		{
			using (GraphicsPath path = new GraphicsPath())
			{
				int d = radius * 2;
				Rectangle r = new Rectangle(0, 0, control.Width, control.Height);
				path.AddArc(r.Left, r.Top, d, d, 180, 90);
				path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
				path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
				path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
				path.CloseFigure();
				control.Region = new Region(path);
			}
		}
		catch (Exception)
		{
			// Rounded corners are cosmetic; never let them break a dialog.
		}
	}

	internal static void FlatButton(Button button, bool accent)
	{
		button.FlatStyle = FlatStyle.Flat;
		button.FlatAppearance.BorderSize = 1;
		button.Font = ButtonFont;
		button.Cursor = Cursors.Hand;
		if (accent)
		{
			button.BackColor = Accent;
			button.ForeColor = Color.White;
			button.FlatAppearance.BorderColor = Accent;
		}
		else
		{
			button.BackColor = SurfaceAlt;
			button.ForeColor = Text;
			button.FlatAppearance.BorderColor = Border;
		}
	}

	internal static void DrawBorder(object sender, PaintEventArgs e)
	{
		Control control = sender as Control;
		if (control == null || control.Width < 2 || control.Height < 2) return;
		using (Pen pen = new Pen(Border))
		{
			e.Graphics.DrawRectangle(pen, 0, 0, control.Width - 1, control.Height - 1);
		}
	}

	internal static void DrawFormBorder(object sender, PaintEventArgs e)
	{
		Control control = sender as Control;
		if (control == null || control.Width < 2 || control.Height < 2) return;
		using (Pen pen = new Pen(Border))
		{
			e.Graphics.DrawRectangle(pen, 0, 0, control.Width - 1, control.Height - 1);
		}
	}

	/// <summary>WinForms does not bubble clicks, so wire a card and all of its children.</summary>
	internal static void WireClick(Control root, EventHandler handler)
	{
		root.Click += handler;
		foreach (Control child in root.Controls) WireClick(child, handler);
	}

	[DllImport("user32.dll")]
	private static extern bool ReleaseCapture();

	[DllImport("user32.dll")]
	private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

	/// <summary>Allows dragging a borderless Form by its header/title controls.</summary>
	internal static void EnableDrag(Control handle, Form form)
	{
		handle.MouseDown += (s, e) =>
		{
			if (e.Button != MouseButtons.Left || form == null || form.IsDisposed) return;
			ReleaseCapture();
			SendMessage(form.Handle, 0xA1, 0x2, 0); // WM_NCLBUTTONDOWN, HTCAPTION
		};
	}

	internal static void DrawRoundedBorder(Graphics g, Rectangle rect, int radius, Color color, float width = 1f)
	{
		if (rect.Width < 4 || rect.Height < 4) return;
		g.SmoothingMode = SmoothingMode.AntiAlias;
		int d = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
		using (GraphicsPath path = new GraphicsPath())
		using (Pen pen = new Pen(color, width))
		{
			path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
			path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
			path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
			path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
			path.CloseFigure();
			g.DrawPath(pen, path);
		}
	}
}

/// <summary>
/// First-run / re-openable setup wizard: theme, layouts and layout hotkeys.
/// Every choice is written to HKCU\SOFTWARE\BijoyBayanno\Options; completion
/// sets the REG_SZ value Onboarded=True.
/// </summary>
internal sealed class Welcome : Form, IThemeAwareForm
{
	private static readonly string[] LayoutNames = { "Bijoy Classic", "Unicode", "Probhat" };
	private static readonly string[] LayoutDescriptions =
	{
		"The original Bijoy keyboard mapping.",
		"Modern Unicode Bengali input.",
		"Probhat layout for Bengali typing."
	};
	private static readonly int[] DefaultKeys = { 66, 86, 80 }; // B, V, P

	private sealed class HotkeyRow
	{
		internal Panel Row;
		internal Label Name;
		internal CheckBox Alt;
		internal CheckBox Ctrl;
		internal CheckBox Shift;
		internal ComboBox Key;
		internal Label Preview;

		internal void SetEnabled(bool enabled)
		{
			Alt.Enabled = enabled;
			Ctrl.Enabled = enabled;
			Shift.Enabled = enabled;
			Key.Enabled = enabled;
			Name.Enabled = enabled;
			if (Preview != null) Preview.Enabled = enabled;
		}

		internal void UpdatePreview()
		{
			if (Preview == null) return;
			List<string> parts = new List<string>();
			if (Ctrl.Checked) parts.Add("Ctrl");
			if (Alt.Checked) parts.Add("Alt");
			if (Shift.Checked) parts.Add("Shift");
			if (!string.IsNullOrEmpty(Key.Text)) parts.Add(Key.Text);
			Preview.Text = parts.Count > 0 ? string.Join(" + ", parts) : "None";
		}
	}

	private readonly List<Label> _mutedLabels = new List<Label>();
	private readonly List<Label> _textLabels = new List<Label>();
	private int _page;
	private ThemeMode _themeMode = ThemeMode.Light;
	private bool _completing;
	private Timer _fadeTimer;
	private Timer _slideTimer;
	private int _slideDir;
	private int _slideX;
	private int _hoverCard = -1;
	private int _hoverRow = -1;

	private Panel _header;
	private Panel _accent;
	private Panel _pages;
	private Panel _footer;
	private Label _title;
	private Label _subtitle;
	private Label _step;
	private Label _hint;
	private Panel[] _dots;

	private Panel[] _pagePanels;
	private readonly Panel[] _cards = new Panel[3];
	private readonly Panel[] _cardBars = new Panel[3];
	private readonly Label[] _cardNames = new Label[3];
	private readonly Label[] _cardDescriptions = new Label[3];
	private readonly CheckBox[] _layoutChecks = new CheckBox[3];
	private readonly Panel[] _layoutRows = new Panel[3];
	private readonly HotkeyRow[] _hotkeys = new HotkeyRow[3];
	private CheckBox _skipHotkeys;
	private Button _back;
	private Button _next;
	private Button _finish;

	public Welcome()
	{
		SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
		Text = "Welcome to Bijoy Bayanno";
		FormBorderStyle = FormBorderStyle.None;
		StartPosition = FormStartPosition.CenterScreen;
		ShowInTaskbar = false;
		ClientSize = new Size(640, 440);
		Opacity = 0;
		KeyPreview = true;
		Load += Welcome_Load;
		FormClosing += Welcome_FormClosing;
		KeyDown += Welcome_KeyDown;
		BuildUi();
		InitializeState();
	}

	private void Welcome_Load(object sender, EventArgs e)
	{
		UiTheme.Round(this, 12);
		Paint += UiTheme.DrawFormBorder;
		Theme.Apply(this);
		ApplyVisualTheme();
		_fadeTimer = new Timer { Interval = 15 };
		_fadeTimer.Tick += (s, args) =>
		{
			if (IsDisposed) { _fadeTimer.Stop(); return; }
			if (Opacity >= 0.98)
			{
				Opacity = 1;
				_fadeTimer.Stop();
				_fadeTimer.Dispose();
			}
			else
			{
				Opacity += 0.14;
			}
		};
		_fadeTimer.Start();
	}

	private Label NewLabel(string text, int x, int y, int width, int height, Font font, bool muted)
	{
		Label label = new Label
		{
			Text = text,
			Location = new Point(x, y),
			Size = new Size(width, height),
			Font = font,
			BackColor = Color.Transparent,
			ForeColor = muted ? UiTheme.Muted : UiTheme.Text
		};
		(muted ? _mutedLabels : _textLabels).Add(label);
		return label;
	}

	private void BuildUi()
	{
		_header = new Panel { Location = new Point(0, 0), Size = new Size(640, 70) };
		UiTheme.EnableDrag(_header, this);
		_title = NewLabel("Bijoy Bayanno", 30, 14, 380, 28, UiTheme.TitleFont, false);
		_subtitle = NewLabel("Quick setup - make yourself at home", 31, 44, 420, 18, UiTheme.BodyFont, true);
		_step = NewLabel("Step 1 of 3", 454, 26, 150, 20, UiTheme.SmallFont, true);
		_step.TextAlign = ContentAlignment.MiddleRight;
		_header.Controls.Add(_title);
		_header.Controls.Add(_subtitle);
		_header.Controls.Add(_step);
		UiTheme.EnableDrag(_title, this);
		UiTheme.EnableDrag(_subtitle, this);
		UiTheme.EnableDrag(_step, this);
		_accent = new Panel { Location = new Point(0, 70), Size = new Size(640, 3) };

		_pages = new Panel { Location = new Point(0, 73), Size = new Size(640, 283) };
		_pagePanels = new[] { BuildThemePage(), BuildLayoutPage(), BuildHotkeyPage() };
		foreach (Panel page in _pagePanels) _pages.Controls.Add(page);

		_footer = new Panel { Location = new Point(0, 356), Size = new Size(640, 84) };
		_hint = NewLabel("You can reopen this from Settings > General.", 32, 12, 380, 18, UiTheme.SmallFont, true);
		_footer.Controls.Add(_hint);
		_dots = new Panel[3];
		for (int i = 0; i < _dots.Length; i++)
		{
			int index = i;
			_dots[i] = new Panel { Location = new Point(32 + i * 18, 43), Size = new Size(10, 10), Cursor = Cursors.Hand };
			UiTheme.Round(_dots[i], 4);
			UiTheme.WireClick(_dots[i], (s, e) => ShowPage(index));
			_footer.Controls.Add(_dots[i]);
		}

		_back = new Button { Location = new Point(430, 28), Size = new Size(86, 32), Text = "Back" };
		_next = new Button { Location = new Point(526, 28), Size = new Size(86, 32), Text = "Next" };
		_finish = new Button { Location = new Point(526, 28), Size = new Size(86, 32), Text = "Finish" };
		_back.Click += (s, e) => ShowPage(Math.Max(0, _page - 1));
		_next.Click += (s, e) => ShowPage(Math.Min(2, _page + 1));
		_finish.Click += (s, e) => Complete();
		_footer.Controls.Add(_back);
		_footer.Controls.Add(_next);
		_footer.Controls.Add(_finish);

		Controls.Add(_header);
		Controls.Add(_accent);
		Controls.Add(_pages);
		Controls.Add(_footer);
		ShowPage(0);
	}

	private Panel BuildThemePage()
	{
		Panel page = new Panel { Dock = DockStyle.Fill };
		page.Controls.Add(NewLabel("Choose your appearance", 32, 18, 500, 24, UiTheme.HeadingFont, false));
		page.Controls.Add(NewLabel("Pick a look. You can change it any time in Settings.", 33, 48, 560, 18, UiTheme.BodyFont, true));

		string[] names = { "Light", "Dark", "System" };
		string[] descriptions = { "Bright and classic.", "Easy on the eyes.", "Follow Windows." };
		for (int i = 0; i < 3; i++)
		{
			int index = i;
			Panel card = new Panel { Location = new Point(32 + i * 200, 82), Size = new Size(176, 152), Cursor = Cursors.Hand };
			card.Paint += (s, e) =>
			{
				bool selected = index == (int)_themeMode;
				UiTheme.DrawRoundedBorder(e.Graphics, new Rectangle(0, 0, card.Width - 1, card.Height - 1), 8,
					selected ? UiTheme.Accent : UiTheme.Border, selected ? 2f : 1f);
			};
			Panel bar = new Panel { Location = new Point(1, 1), Size = new Size(174, 4) };
			Panel swatch = new Panel { Location = new Point(16, 20), Size = new Size(64, 44) };
			swatch.Paint += (s, e) =>
			{
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				Color lightBg = Color.FromArgb(247, 249, 252);
				Color darkBg = Color.FromArgb(25, 29, 37);
				if (index == 0)
				{
					using (SolidBrush b = new SolidBrush(lightBg)) e.Graphics.FillRectangle(b, 0, 0, swatch.Width, swatch.Height);
					using (SolidBrush b = new SolidBrush(Color.FromArgb(32, 105, 184))) e.Graphics.FillRectangle(b, 6, 8, 22, 5);
					using (SolidBrush b = new SolidBrush(Color.FromArgb(211, 218, 227))) e.Graphics.FillRectangle(b, 6, 18, 48, 4);
					using (SolidBrush b = new SolidBrush(Color.FromArgb(211, 218, 227))) e.Graphics.FillRectangle(b, 6, 26, 36, 4);
				}
				else if (index == 1)
				{
					using (SolidBrush b = new SolidBrush(darkBg)) e.Graphics.FillRectangle(b, 0, 0, swatch.Width, swatch.Height);
					using (SolidBrush b = new SolidBrush(Color.FromArgb(74, 144, 224))) e.Graphics.FillRectangle(b, 6, 8, 22, 5);
					using (SolidBrush b = new SolidBrush(Color.FromArgb(72, 80, 93))) e.Graphics.FillRectangle(b, 6, 18, 48, 4);
					using (SolidBrush b = new SolidBrush(Color.FromArgb(72, 80, 93))) e.Graphics.FillRectangle(b, 6, 26, 36, 4);
				}
				else
				{
					int half = swatch.Width / 2;
					using (SolidBrush b = new SolidBrush(lightBg)) e.Graphics.FillRectangle(b, 0, 0, half, swatch.Height);
					using (SolidBrush b = new SolidBrush(darkBg)) e.Graphics.FillRectangle(b, half, 0, swatch.Width - half, swatch.Height);
					using (SolidBrush b = new SolidBrush(Color.FromArgb(32, 105, 184))) e.Graphics.FillRectangle(b, 6, 8, half - 8, 5);
					using (SolidBrush b = new SolidBrush(Color.FromArgb(74, 144, 224))) e.Graphics.FillRectangle(b, half + 2, 8, half - 8, 5);
					using (SolidBrush b = new SolidBrush(Color.FromArgb(211, 218, 227))) e.Graphics.FillRectangle(b, 6, 18, half - 8, 4);
					using (SolidBrush b = new SolidBrush(Color.FromArgb(72, 80, 93))) e.Graphics.FillRectangle(b, half + 2, 18, half - 8, 4);
				}
				UiTheme.DrawRoundedBorder(e.Graphics, new Rectangle(0, 0, swatch.Width - 1, swatch.Height - 1), 4, UiTheme.Border, 1f);
			};
			Label name = NewLabel(names[i], 16, 74, 144, 22, UiTheme.CardFont, false);
			Label description = NewLabel(descriptions[i], 16, 100, 144, 40, UiTheme.SmallFont, true);
			card.Controls.Add(bar);
			card.Controls.Add(swatch);
			card.Controls.Add(name);
			card.Controls.Add(description);
			UiTheme.WireClick(card, (s, e) => SelectTheme((ThemeMode)index));
			WireHover(card, () => { _hoverCard = index; card.BackColor = UiTheme.SurfaceAlt; }, () => { if (_hoverCard == index) _hoverCard = -1; card.BackColor = UiTheme.Surface; });
			_cards[i] = card;
			_cardBars[i] = bar;
			_cardNames[i] = name;
			_cardDescriptions[i] = description;
			page.Controls.Add(card);
		}
		return page;
	}

	private Panel BuildLayoutPage()
	{
		Panel page = new Panel { Dock = DockStyle.Fill };
		page.Controls.Add(NewLabel("Choose your layouts", 32, 18, 500, 24, UiTheme.HeadingFont, false));
		page.Controls.Add(NewLabel("Enabled layouts appear in the top bar. You can change this later.", 33, 48, 580, 18, UiTheme.BodyFont, true));
		for (int i = 0; i < 3; i++)
		{
			int index = i;
			Panel row = new Panel { Location = new Point(32, 86 + i * 58), Size = new Size(576, 50), Cursor = Cursors.Hand };
			CheckBox check = new CheckBox { Location = new Point(14, 16), Size = new Size(18, 18), BackColor = Color.Transparent, Tag = index };
			check.CheckedChanged += (s, e) => row.Invalidate();
			row.Paint += (s, e) => UiTheme.DrawRoundedBorder(e.Graphics, new Rectangle(0, 0, row.Width - 1, row.Height - 1), 8,
				check.Checked ? UiTheme.Accent : UiTheme.Border, check.Checked ? 1.5f : 1f);
			Label name = NewLabel(LayoutNames[i], 42, 7, 200, 20, UiTheme.CardFont, false);
			Label description = NewLabel(LayoutDescriptions[i], 43, 28, 500, 18, UiTheme.SmallFont, true);
			row.Controls.Add(check);
			row.Controls.Add(name);
			row.Controls.Add(description);
			UiTheme.WireClick(row, (s, e) => { if (!ReferenceEquals(s, check)) check.Checked = !check.Checked; });
			WireHover(row, () => { _hoverRow = index; row.BackColor = UiTheme.SurfaceAlt; }, () => { if (_hoverRow == index) _hoverRow = -1; row.BackColor = UiTheme.Surface; });
			_layoutRows[i] = row;
			_layoutChecks[i] = check;
			page.Controls.Add(row);
		}
		return page;
	}

	private Panel BuildHotkeyPage()
	{
		Panel page = new Panel { Dock = DockStyle.Fill };
		page.Controls.Add(NewLabel("Set your shortcuts", 32, 18, 500, 24, UiTheme.HeadingFont, false));
		page.Controls.Add(NewLabel("Switch layouts with a key combination. Alt + Ctrl is the usual choice.", 33, 48, 580, 18, UiTheme.BodyFont, true));
		_skipHotkeys = new CheckBox
		{
			Location = new Point(33, 76),
			Size = new Size(320, 18),
			Text = "Skip - use the built-in shortcuts",
			BackColor = Color.Transparent
		};
		_skipHotkeys.CheckedChanged += (s, e) => UpdateHotkeyEnabled();
		page.Controls.Add(_skipHotkeys);

		for (int i = 0; i < 3; i++)
		{
			Panel row = new Panel { Location = new Point(32, 106 + i * 56), Size = new Size(576, 46) };
			row.Paint += (s, e) => UiTheme.DrawRoundedBorder(e.Graphics, new Rectangle(0, 0, row.Width - 1, row.Height - 1), 8, UiTheme.Border, 1f);
			HotkeyRow hotkey = new HotkeyRow();
			hotkey.Row = row;
			hotkey.Name = NewLabel(LayoutNames[i], 14, 13, 120, 20, UiTheme.BodyFont, false);
			hotkey.Alt = new CheckBox { Location = new Point(140, 13), Size = new Size(44, 18), Text = "Alt", BackColor = Color.Transparent };
			hotkey.Ctrl = new CheckBox { Location = new Point(188, 13), Size = new Size(46, 18), Text = "Ctrl", BackColor = Color.Transparent };
			hotkey.Shift = new CheckBox { Location = new Point(238, 13), Size = new Size(50, 18), Text = "Shift", BackColor = Color.Transparent };
			hotkey.Key = new ComboBox { Location = new Point(296, 10), Size = new Size(88, 23), DropDownStyle = ComboBoxStyle.DropDownList };
			hotkey.Preview = NewLabel("", 398, 13, 164, 20, UiTheme.SmallFont, true);
			hotkey.Preview.TextAlign = ContentAlignment.MiddleRight;
			for (char c = 'A'; c <= 'Z'; c++) hotkey.Key.Items.Add(c.ToString());
			for (int f = 1; f <= 12; f++) hotkey.Key.Items.Add("F" + f);
			for (int d = 0; d <= 9; d++) hotkey.Key.Items.Add(d.ToString());
			hotkey.Alt.CheckedChanged += (s, e) => hotkey.UpdatePreview();
			hotkey.Ctrl.CheckedChanged += (s, e) => hotkey.UpdatePreview();
			hotkey.Shift.CheckedChanged += (s, e) => hotkey.UpdatePreview();
			hotkey.Key.SelectedIndexChanged += (s, e) => hotkey.UpdatePreview();
			row.Controls.Add(hotkey.Name);
			row.Controls.Add(hotkey.Alt);
			row.Controls.Add(hotkey.Ctrl);
			row.Controls.Add(hotkey.Shift);
			row.Controls.Add(hotkey.Key);
			row.Controls.Add(hotkey.Preview);
			_hotkeys[i] = hotkey;
			page.Controls.Add(row);
		}
		return page;
	}

	private static string LayoutName(int id)
	{
		try
		{
			if (modKeyboard.Layout != null && id >= 0 && id < modKeyboard.Layout.Length &&
				!string.IsNullOrEmpty(modKeyboard.Layout[id].Name))
				return modKeyboard.Layout[id].Name;
		}
		catch (Exception) { }
		return LayoutNames[id];
	}

	private static bool RegistryBool(object raw, bool fallback)
	{
		if (raw == null) return fallback;
		if (raw is bool) return (bool)raw;
		bool parsed;
		if (bool.TryParse(raw.ToString(), out parsed)) return parsed;
		int number;
		if (int.TryParse(raw.ToString(), out number)) return number != 0;
		return fallback;
	}

	private void InitializeState()
	{
		_themeMode = Theme.Mode;

		bool[] enabled = AppSettings.ResolveEnabledLayouts(3);
		bool anyOverride = false;
		for (int i = 0; i < 3; i++)
		{
			_layoutChecks[i].Checked = enabled[i];

			bool alt = true, ctrl = true, shift = false;
			int keyCode = DefaultKeys[i];
			try
			{
				if (modKeyboard.Layout != null && i < modKeyboard.Layout.Length)
				{
					clsLayouts.LayoutShortcut sc = modKeyboard.Layout[i].Shortcut;
					alt = sc.Alt;
					ctrl = sc.Ctrl;
					shift = sc.Shift;
					if (sc.KeyCode > 0) keyCode = sc.KeyCode;
				}
			}
			catch (Exception) { }

			string subKey = AppSettings.OptionsKey + "\\" + LayoutName(i);
			try
			{
				object stored = Registry.GetValue(subKey, "KeyCode", null);
				int storedCode;
				if (stored != null && int.TryParse(stored.ToString(), out storedCode) && storedCode > 0)
				{
					alt = RegistryBool(Registry.GetValue(subKey, "Alt", null), alt);
					ctrl = RegistryBool(Registry.GetValue(subKey, "Ctrl", null), ctrl);
					shift = RegistryBool(Registry.GetValue(subKey, "Shift", null), shift);
					keyCode = storedCode;
					anyOverride = true;
				}
			}
			catch (Exception) { }

			HotkeyRow row = _hotkeys[i];
			row.Alt.Checked = alt;
			row.Ctrl.Checked = ctrl;
			row.Shift.Checked = shift;
			int selected = row.Key.Items.IndexOf(KeyText(keyCode));
			row.Key.SelectedIndex = selected >= 0 ? selected : 0;
			row.UpdatePreview();
		}
		_skipHotkeys.Checked = !anyOverride;
		UpdateHotkeyEnabled();
	}

	private void UpdateHotkeyEnabled()
	{
		for (int i = 0; i < _hotkeys.Length; i++) _hotkeys[i].SetEnabled(!_skipHotkeys.Checked);
	}

	private static string KeyText(int code)
	{
		if (code >= 65 && code <= 90) return ((char)code).ToString();
		if (code >= 112 && code <= 123) return "F" + (code - 111);
		if (code >= 48 && code <= 57) return (code - 48).ToString();
		return ((Keys)code).ToString();
	}

	private static int KeyCodeFromText(string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			if (text.Length == 1 && char.IsLetter(text[0])) return char.ToUpper(text[0]);
			int function;
			if (text.Length > 1 && text[0] == 'F' && int.TryParse(text.Substring(1), out function) && function >= 1 && function <= 12)
				return 111 + function;
			int digit;
			if (int.TryParse(text, out digit) && digit >= 0 && digit <= 9) return 48 + digit;
		}
		return 66;
	}

	private void SelectTheme(ThemeMode mode)
	{
		_themeMode = mode;
		Theme.Set(mode);
		foreach (Form open in Application.OpenForms)
		{
			Theme.Apply(open);
			IThemeAwareForm aware = open as IThemeAwareForm;
			if (aware != null) aware.ApplyVisualTheme();
		}
	}

	private static void WireHover(Control root, Action enter, Action leave)
	{
		root.MouseEnter += (s, e) => enter();
		root.MouseLeave += (s, e) =>
		{
			if (!root.ClientRectangle.Contains(root.PointToClient(Cursor.Position))) leave();
		};
		foreach (Control child in root.Controls)
		{
			WireHover(child, enter, leave);
		}
	}

	private void ShowPage(int page)
	{
		int next = Math.Max(0, Math.Min(2, page));
		if (next != _page && IsHandleCreated)
		{
			_slideDir = next > _page ? 1 : -1;
			_slideX = _slideDir * 48;
			if (_slideTimer == null)
			{
				_slideTimer = new Timer { Interval = 15 };
				_slideTimer.Tick += (s, e) =>
				{
					if (IsDisposed) { _slideTimer.Stop(); return; }
					_slideX = (int)(_slideX * 0.55);
					if (Math.Abs(_slideX) <= 1)
					{
						_slideX = 0;
						_pagePanels[_page].Location = new Point(0, 0);
						_slideTimer.Stop();
					}
					else
					{
						_pagePanels[_page].Location = new Point(_slideX, 0);
					}
				};
			}
			_pagePanels[next].Dock = DockStyle.None;
			_pagePanels[next].Size = _pages.Size;
			_pagePanels[next].Location = new Point(_slideX, 0);
			_slideTimer.Start();
		}
		_page = next;
		for (int i = 0; i < _pagePanels.Length; i++) _pagePanels[i].Visible = i == _page;
		_back.Enabled = _page > 0;
		_next.Visible = _page < 2;
		_finish.Visible = _page == 2;
		_step.Text = "Step " + (_page + 1) + " of 3";
		int dotX = 32;
		for (int i = 0; i < _dots.Length; i++)
		{
			bool active = i == _page;
			_dots[i].Location = new Point(dotX, 43);
			_dots[i].Size = new Size(active ? 22 : 10, 10);
			UiTheme.Round(_dots[i], 4);
			_dots[i].BackColor = active ? UiTheme.Accent : UiTheme.Border;
			dotX += _dots[i].Width + 8;
		}
	}

	private static void DeleteShortcut(string name)
	{
		try
		{
			using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\BijoyBayanno\Options\" + name, true))
			{
				if (key == null) return;
				key.DeleteValue("Alt", false);
				key.DeleteValue("Ctrl", false);
				key.DeleteValue("Shift", false);
				key.DeleteValue("KeyCode", false);
			}
		}
		catch (Exception)
		{
			// Registry is best effort; the built-in layout defaults still apply.
		}
	}

	private void Complete()
	{
		if (_completing) return;
		_completing = true;
		try
		{
			Theme.Set(_themeMode);
			List<int> ids = new List<int>();
			for (int i = 0; i < _layoutChecks.Length; i++)
			{
				if (_layoutChecks[i].Checked) ids.Add(i);
			}
			// Empty means "no restriction"; startup keeps every layout enabled.
			AppSettings.EnabledLayouts = string.Join(",", ids);

			for (int i = 0; i < _hotkeys.Length; i++)
			{
				string name = LayoutName(i);
				string subKey = AppSettings.OptionsKey + "\\" + name;
				if (_skipHotkeys.Checked)
				{
					DeleteShortcut(name);
					continue;
				}
				HotkeyRow row = _hotkeys[i];
				try
				{
					// REG_SZ booleans match the existing Options values; KeyCode is a
					// REG_DWORD because clsLayouts uses its truthiness as its guard.
					Registry.SetValue(subKey, "Alt", row.Alt.Checked ? "True" : "False", RegistryValueKind.String);
					Registry.SetValue(subKey, "Ctrl", row.Ctrl.Checked ? "True" : "False", RegistryValueKind.String);
					Registry.SetValue(subKey, "Shift", row.Shift.Checked ? "True" : "False", RegistryValueKind.String);
					int keyCode = KeyCodeFromText(row.Key.Text);
					Registry.SetValue(subKey, "KeyCode", keyCode, RegistryValueKind.DWord);
					if (modKeyboard.Layout != null && i < modKeyboard.Layout.Length)
					{
						modKeyboard.Layout[i].Shortcut.Alt = row.Alt.Checked;
						modKeyboard.Layout[i].Shortcut.Ctrl = row.Ctrl.Checked;
						modKeyboard.Layout[i].Shortcut.Shift = row.Shift.Checked;
						modKeyboard.Layout[i].Shortcut.KeyCode = keyCode;
					}
				}
				catch (Exception) { }
			}

			if (modKeyboard.Layout != null)
			{
				if (_skipHotkeys.Checked)
				{
					for (int i = 0; i < modKeyboard.Layout.Length; i++)
					{
						if (!string.IsNullOrEmpty(modKeyboard.Layout[i].Path))
							modKeyboard.Layout[i].Init(modKeyboard.Layout[i].Path);
					}
				}
				System.Text.StringBuilder sb = new System.Text.StringBuilder();
				for (int z = 0; z < modKeyboard.Layout.Length; z++)
				{
					clsLayouts.LayoutShortcut sc = modKeyboard.Layout[z].Shortcut;
					sb.Append("C\t").Append(modKeyboard.Layout[z].ID).Append('\t').Append(sc.Alt ? 1 : 0).Append('\t').Append(sc.Ctrl ? 1 : 0).Append('\t').Append(sc.Shift ? 1 : 0).Append('\t').Append(sc.KeyCode).Append('\n');
				}
				modKeyboard.ShortcutBlob = sb.ToString();
			}

			AppSettings.Onboarded = true;
		}
		finally
		{
			DialogResult = DialogResult.OK;
			Close();
		}
	}

	private void Welcome_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			e.SuppressKeyPress = true;
			Complete();
		}
	}

	private void Welcome_FormClosing(object sender, FormClosingEventArgs e)
	{
		// Closing with the X is treated as "finish with the current choices" so a
		// first run is never trapped in the wizard.
		if (DialogResult != DialogResult.OK) Complete();
	}

	public void ApplyVisualTheme()
	{
		BackColor = UiTheme.Back;
		ForeColor = UiTheme.Text;
		_header.BackColor = UiTheme.Surface;
		_accent.BackColor = UiTheme.Accent;
		_pages.BackColor = UiTheme.Back;
		_footer.BackColor = UiTheme.Surface;
		_title.ForeColor = UiTheme.Text;
		_subtitle.ForeColor = UiTheme.Muted;
		_step.ForeColor = UiTheme.Muted;
		_hint.ForeColor = UiTheme.Muted;

		foreach (Label label in _mutedLabels) label.ForeColor = UiTheme.Muted;
		foreach (Label label in _textLabels) label.ForeColor = UiTheme.Text;
		foreach (Panel page in _pagePanels) page.BackColor = UiTheme.Back;
		for (int i = 0; i < _cards.Length; i++)
		{
			bool selected = i == (int)_themeMode;
			_cards[i].BackColor = UiTheme.Surface;
			_cardBars[i].BackColor = selected ? UiTheme.Accent : UiTheme.Surface;
			_cardNames[i].ForeColor = selected ? UiTheme.Accent : UiTheme.Text;
			_cardDescriptions[i].ForeColor = UiTheme.Muted;
		}
		for (int i = 0; i < _layoutRows.Length; i++)
		{
			_layoutRows[i].BackColor = UiTheme.Surface;
			_layoutChecks[i].ForeColor = UiTheme.Text;
		}
		for (int i = 0; i < _hotkeys.Length; i++)
		{
			HotkeyRow row = _hotkeys[i];
			if (row.Row != null) row.Row.BackColor = UiTheme.Surface;
			row.Name.ForeColor = UiTheme.Text;
			row.Alt.ForeColor = UiTheme.Text;
			row.Ctrl.ForeColor = UiTheme.Text;
			row.Shift.ForeColor = UiTheme.Text;
			row.Key.BackColor = UiTheme.SurfaceAlt;
			row.Key.ForeColor = UiTheme.Text;
			if (row.Preview != null) row.Preview.ForeColor = UiTheme.Muted;
		}
		_skipHotkeys.ForeColor = UiTheme.Text;
		UiTheme.FlatButton(_back, false);
		UiTheme.FlatButton(_next, true);
		UiTheme.FlatButton(_finish, true);
		_back.Enabled = _page > 0;
		for (int i = 0; i < _dots.Length; i++) _dots[i].BackColor = i == _page ? UiTheme.Accent : UiTheme.Border;
		Invalidate(true);
	}
}