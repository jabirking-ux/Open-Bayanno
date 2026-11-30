using System;
using System.Globalization;
using System.IO;
using Microsoft.Win32;

namespace BijoyBayanno;

/// <summary>
/// Access to the opt-in settings added by this build. Everything is stored in
/// HKCU\SOFTWARE\BijoyBayanno\Options so it survives upgrades. Reads are cheap
/// and best effort: a locked/legacy registry key must never stop the app.
/// </summary>
internal static class AppSettings
{
	internal const string OptionsKey = @"HKEY_CURRENT_USER\SOFTWARE\BijoyBayanno\Options";

	internal static readonly int[] AllowedIntervals = { 1, 3, 7, 14 };

	/// <summary>OPT-IN (default OFF): no network request is made unless this is True.</summary>
	public static bool AutoUpdate
	{
		get { return ReadBool("AutoUpdate", false); }
		set { WriteBool("AutoUpdate", value); }
	}

	/// <summary>Days between silent update checks (REG_DWORD, default 7).</summary>
	public static int UpdateIntervalDays
	{
		get { return NormalizeInterval(ReadInt("UpdateIntervalDays", 7)); }
		set { WriteDword("UpdateIntervalDays", NormalizeInterval(value)); }
	}

	/// <summary>OPT-IN (default True): controls whether the global keyboard hook is installed.</summary>
	public static bool HookEnabled
	{
		get { return ReadBool("HookEnabled", true); }
		set { WriteBool("HookEnabled", value); }
	}

	/// <summary>OPT-IN (default False): one line per converted keystroke is logged to %TEMP%.</summary>
	public static bool DebugLog
	{
		get { return ReadBool("DebugLog", false); }
		set { WriteBool("DebugLog", value); }
	}

	/// <summary>Last successful release check, stored as an ISO (yyyy-MM-dd) date.</summary>
	public static DateTime LastUpdateCheck
	{
		get
		{
			object raw = Get("LastUpdateCheck");
			DateTime parsed;
			if (raw != null && DateTime.TryParseExact(raw.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
				DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsed))
			{
				return parsed;
			}
			if (raw != null && DateTime.TryParse(raw.ToString(), CultureInfo.InvariantCulture,
				DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsed))
			{
				return parsed;
			}
			return DateTime.MinValue;
		}
		set { Set("LastUpdateCheck", value.ToUniversalTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), RegistryValueKind.String); }
	}

	internal static int NormalizeInterval(int value)
	{
		foreach (int allowed in AllowedIntervals)
		{
			if (value == allowed)
			{
				return value;
			}
		}
		return 7;
	}

	/// <summary>Restores every setting owned by this file plus the theme to its default.</summary>
	internal static void Reset()
	{
		AutoUpdate = false;
		UpdateIntervalDays = 7;
		HookEnabled = true;
		DebugLog = false;
		Theme.Set(ThemeMode.Light);
		ConversionLogger.Refresh();
	}

	private static object Get(string name)
	{
		try
		{
			return Registry.GetValue(OptionsKey, name, null);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static void Set(string name, object value, RegistryValueKind kind)
	{
		try
		{
			Registry.SetValue(OptionsKey, name, value, kind);
		}
		catch (Exception)
		{
			// Settings are best effort; the app must still run when the key is locked.
		}
	}

	private static bool ReadBool(string name, bool fallback)
	{
		object raw = Get(name);
		bool parsed;
		if (raw != null && bool.TryParse(raw.ToString(), out parsed))
		{
			return parsed;
		}
		return fallback;
	}

	private static void WriteBool(string name, bool value)
	{
		// REG_SZ to match the existing Options values written by Visual Basic.
		Set(name, value ? "True" : "False", RegistryValueKind.String);
	}

	private static int ReadInt(string name, int fallback)
	{
		object raw = Get(name);
		int parsed;
		if (raw != null && int.TryParse(raw.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed))
		{
			return parsed;
		}
		return fallback;
	}

	private static void WriteDword(string name, int value)
	{
		Set(name, value, RegistryValueKind.DWord);
	}
}

/// <summary>
/// Very small diagnostic logger. The enabled flag is cached so the hot path is
/// a single bool test (no registry read, no string building) while logging is off.
/// Refresh() is called when settings change or when the main form loads.
/// </summary>
internal static class ConversionLogger
{
	private static readonly object Sync = new object();
	private static bool _enabled;
	private static bool _initialized;

	internal static void Refresh()
	{
		_enabled = AppSettings.DebugLog;
		_initialized = true;
	}

	internal static bool Enabled
	{
		get
		{
			if (!_initialized)
			{
				Refresh();
			}
			return _enabled;
		}
	}

	/// <summary>OPT-IN: writes one short line; a no-op unless DebugLog is enabled.</summary>
	internal static void Log(string detail)
	{
		if (!Enabled)
		{
			return;
		}
		try
		{
			string path = Path.Combine(Path.GetTempPath(), "openbayanno-log.txt");
			string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " " + detail;
			lock (Sync)
			{
				File.AppendAllText(path, line + Environment.NewLine);
			}
		}
		catch (Exception)
		{
			// Diagnostics must never interfere with typing.
		}
	}
}
