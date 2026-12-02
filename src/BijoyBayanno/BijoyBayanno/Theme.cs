using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Win32;

namespace BijoyBayanno;

public enum ThemeMode
{
	Light = 0,
	Dark = 1,
	System = 2
}

/// <summary>
/// Small light/dark theme helper. The choice is stored as the string "Theme" in
/// HKCU\SOFTWARE\BijoyBayanno\Options; when the value is absent we use Light so
/// the original appearance is preserved for existing installations.
/// </summary>
public static class Theme
{
	private const string OptionsKey = @"HKEY_CURRENT_USER\SOFTWARE\BijoyBayanno\Options";
	private const string PersonalizeKey = @"HKEY_CURRENT_USER\SOFTWARE\Microsoft\Windows\CurrentVersion\Themes\Personalize";

	private static ThemeMode _mode = ThemeMode.Light;
	private static bool _loaded;

	public static Color DarkBack => RustBridge.ThemeColor(0, true);
	public static Color DarkControl => RustBridge.ThemeColor(1, true);
	public static Color DarkText => RustBridge.ThemeColor(2, true);

	public static ThemeMode Mode
	{
		get
		{
			EnsureLoaded();
			return _mode;
		}
	}

	public static bool IsDark => RustBridge.ThemeResolve((int)Mode, SystemUsesLightTheme()) == 1;

	private static bool SystemUsesLightTheme()
	{
		try
		{
			object value = Registry.GetValue(PersonalizeKey, "AppsUseLightTheme", null);
			return value == null || Convert.ToInt32(value) != 0;
		}
		catch (Exception) { return true; }
	}

	private static void EnsureLoaded()
	{
		if (_loaded)
		{
			return;
		}
		_loaded = true;
		object stored = null;
		try
		{
			stored = Registry.GetValue(OptionsKey, "Theme", null);
		}
		catch (Exception)
		{
			stored = null;
		}
		_mode = Parse(stored);
	}

	private static ThemeMode Parse(object stored)
	{
		if (stored == null)
		{
			return ThemeMode.Light;
		}
		string text = stored.ToString();
		if (string.Equals(text, "Dark", StringComparison.OrdinalIgnoreCase))
		{
			return ThemeMode.Dark;
		}
		if (string.Equals(text, "System", StringComparison.OrdinalIgnoreCase))
		{
			return ThemeMode.System;
		}
		return ThemeMode.Light;
	}

	private static ThemeMode Resolve(ThemeMode mode)
	{
		if (mode != ThemeMode.System)
		{
			return mode;
		}
		try
		{
			object appsUseLight = Registry.GetValue(PersonalizeKey, "AppsUseLightTheme", null);
			if (appsUseLight != null && Convert.ToInt32(appsUseLight) == 0)
			{
				return ThemeMode.Dark;
			}
		}
		catch (Exception)
		{
			// If the system setting cannot be read, stay light.
		}
		return ThemeMode.Light;
	}

	/// <summary>Persists and activates a theme choice.</summary>
	public static void Set(ThemeMode mode)
	{
		_mode = mode;
		_loaded = true;
		try
		{
			Registry.SetValue(OptionsKey, "Theme", mode.ToString(), RegistryValueKind.String);
		}
		catch (Exception)
		{
			// Options are best effort; the app must still work when the key is locked.
		}
	}

	/// <summary>Applies the current theme to a form and all of its controls.</summary>
	public static void Apply(Form form)
	{
		if (form == null)
		{
			return;
		}
		bool dark = IsDark;
		if (form.BackgroundImage == null)
		{
			form.BackColor = GetBackColor(dark, form is frmMain);
		}
		form.ForeColor = dark ? DarkText : SystemColors.ControlText;
		ApplyToControls(form.Controls, dark);
	}

	private static Color GetBackColor(bool dark, bool isTopBar)
	{
		if (dark)
		{
			return DarkBack;
		}
		return isTopBar ? RustBridge.ThemeColor(3, false) : SystemColors.Control;
	}

	private static void ApplyToControls(Control.ControlCollection controls, bool dark)
	{
		foreach (Control control in controls)
		{
			if (control is PictureBox picture)
			{
				// Original artwork is light-on-transparent: keep a dark backdrop in
				// dark mode and the transparent designer backdrop in light mode.
				picture.BackColor = dark ? DarkBack : Color.Transparent;
			}
			else if (control is TextBoxBase || control is ComboBox)
			{
				control.BackColor = dark ? DarkControl : SystemColors.Window;
				control.ForeColor = dark ? DarkText : SystemColors.WindowText;
			}
			else if (control is Button button)
			{
				button.BackColor = dark ? DarkControl : SystemColors.Control;
				button.ForeColor = dark ? DarkText : SystemColors.ControlText;
				button.FlatStyle = dark ? FlatStyle.Flat : FlatStyle.Standard;
				if (dark)
				{
					button.FlatAppearance.BorderColor = DarkControl;
				}
			}
			else if (control is Label || control is CheckBox || control is RadioButton || control is GroupBox)
			{
				control.ForeColor = dark ? DarkText : SystemColors.ControlText;
			}
			else if (control is TabControl || control is TabPage || control is Panel || control is TableLayoutPanel)
			{
				control.BackColor = dark ? DarkBack : SystemColors.Control;
				control.ForeColor = dark ? DarkText : SystemColors.ControlText;
			}
			if (control.Controls.Count > 0)
			{
				ApplyToControls(control.Controls, dark);
			}
		}
	}

	/// <summary>
	/// Draws a small gear locally with GDI+ so no embedded resource is modified.
	/// </summary>
	public static Image CreateGearIcon(int size)
	{
		var image = new Bitmap(size, size, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
		using (Graphics g = Graphics.FromImage(image))
		{
			g.SmoothingMode = SmoothingMode.AntiAlias;
			g.Clear(Color.Transparent);
			float center = size / 2f;
			const int teeth = 8;
			var points = new PointF[teeth * 2];
			for (int i = 0; i < points.Length; i++)
			{
				double angle = Math.PI * 2 * i / points.Length - Math.PI / 2;
				double radius = i % 2 == 0 ? size * 0.47 : size * 0.34;
				points[i] = new PointF((float)(center + Math.Cos(angle) * radius), (float)(center + Math.Sin(angle) * radius));
			}
			using (var path = new GraphicsPath())
			{
				path.AddPolygon(points);
				path.AddEllipse(center - size * 0.15f, center - size * 0.15f, size * 0.3f, size * 0.3f);
				using (var brush = new SolidBrush(Color.FromArgb(225, 231, 238)))
				{
					g.FillPath(brush, path);
				}
			}
		}
		return image;
	}
}
