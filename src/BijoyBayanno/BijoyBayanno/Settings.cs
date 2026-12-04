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
		get { return ReadBool("AutoUpdate", true); }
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

	/// <summary>REG_SZ "True" once the first-run wizard has been completed.</summary>
	public static bool Onboarded
	{
		get { return ReadBool("Onboarded", false); }
		set { WriteBool("Onboarded", value); }
	}

	/// <summary>
	/// REG_SZ comma-separated layout IDs enabled in the top bar (e.g. "0,1,2").
	/// A missing or empty value means "no restriction" so existing installs keep
	/// every layout exactly as before.
	/// </summary>
	public static string EnabledLayouts
	{
		get
		{
			object raw = Get("EnabledLayouts");
			return raw == null ? "" : raw.ToString();
		}
		set { Set("EnabledLayouts", value ?? "", RegistryValueKind.String); }
	}

	/// <summary>
	/// Resolves EnabledLayouts into a per-layout flag array. Missing, malformed or
	/// empty values enable everything: a typo must never hide every layout.
	/// </summary>
	internal static bool[] ResolveEnabledLayouts(int count)
	{
		bool[] enabled = new bool[Math.Max(count, 0)];
		if (enabled.Length == 0) return enabled;
		string value = EnabledLayouts;
		if (string.IsNullOrWhiteSpace(value))
		{
			for (int i = 0; i < enabled.Length; i++) enabled[i] = true;
			return enabled;
		}
		bool any = false;
		foreach (string part in value.Split(','))
		{
			int id;
			if (!int.TryParse(part.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out id)) continue;
			if (id < 0 || id >= enabled.Length) continue;
			enabled[id] = true;
			any = true;
		}
		// A value that names no valid layout is treated as unset (safety).
		if (!any) for (int i = 0; i < enabled.Length; i++) enabled[i] = true;
		return enabled;
	}

	/// <summary>Lightweight cache used by the "What's new" dialog when GitHub is offline.</summary>
	public static string LastReleaseTag
	{
		get { return Get("LastReleaseTag")?.ToString() ?? ""; }
		set { Set("LastReleaseTag", value ?? "", RegistryValueKind.String); }
	}

	public static string InstalledReleaseTag
	{
		get { return Get("InstalledReleaseTag")?.ToString() ?? ""; }
		set { Set("InstalledReleaseTag", value ?? "", RegistryValueKind.String); }
	}

	public static string PendingWhatsNewTag
	{
		get { return Get("PendingWhatsNewTag")?.ToString() ?? ""; }
		set { Set("PendingWhatsNewTag", value ?? "", RegistryValueKind.String); }
	}

	public static string LastReleasePublished
	{
		get { return Get("LastReleasePublished")?.ToString() ?? ""; }
		set { Set("LastReleasePublished", value ?? "", RegistryValueKind.String); }
	}

	public static string LastReleaseUrl
	{
		get { return Get("LastReleaseUrl")?.ToString() ?? ""; }
		set { Set("LastReleaseUrl", value ?? "", RegistryValueKind.String); }
	}

	public static string LastReleaseNotes
	{
		get { return Get("LastReleaseNotes")?.ToString() ?? ""; }
		set
		{
			string notes = value ?? "";
			if (notes.Length > 12000) notes = notes.Substring(0, 12000);
			Set("LastReleaseNotes", notes, RegistryValueKind.String);
		}
	}

	/// <summary>Stores the details of a successful release check for offline viewing.</summary>
	internal static void CacheRelease(ReleaseInfo info)
	{
		if (info == null) return;
		LastReleaseTag = info.Tag ?? "";
		LastReleasePublished = info.Published ?? "";
		LastReleaseUrl = info.ReleaseUrl ?? Updater.ReleasePage;
		LastReleaseNotes = info.Notes ?? "";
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
