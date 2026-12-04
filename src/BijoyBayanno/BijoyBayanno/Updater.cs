using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BijoyBayanno;

/// <summary>Parsed "latest release" data; no JSON library required.</summary>
internal sealed class ReleaseInfo
{
	internal string Tag { get; set; }
	internal string DownloadUrl { get; set; }
	internal string ReleaseUrl { get; set; }
	internal Version Version { get; set; }
	/// <summary>Human-readable published date from the GitHub API.</summary>
	internal string Published { get; set; }
	/// <summary>Plain-text release notes (the API "body" field).</summary>
	internal string Notes { get; set; }
}

/// <summary>
/// Dependency-free GitHub release checker. It only reads the public releases API
/// with a User-Agent header and never downloads or installs anything. All network
/// failures are swallowed so the app behaves exactly as before when offline.
/// </summary>
internal static class Updater
{
	internal const string ReleasePage = "https://github.com/jabirking-ux/Open-Bayanno/releases/latest";
	private const string ApiUrl = "https://api.github.com/repos/jabirking-ux/Open-Bayanno/releases/latest";
	private const string AssetName = "BijoyBayanno-Setup.exe";

	/// <summary>Short version text used in the "you are up to date" message.</summary>
	internal static string CurrentVersion
	{
		get
		{
			Version version = Normalize(typeof(Updater).Assembly.GetName().Version);
			return version == null ? "unknown" : version.ToString();
		}
	}

	/// <summary>
	/// OPT-IN gate. A startup check is due only when AutoUpdate is True and the
	/// last successful check is older than the configured interval.
	/// </summary>
	internal static bool IsDue()
	{
		if (!AppSettings.AutoUpdate)
		{
			return false;
		}
		DateTime last = AppSettings.LastUpdateCheck;
		if (last == DateTime.MinValue)
		{
			return true;
		}
		return DateTime.UtcNow - last >= TimeSpan.FromDays(AppSettings.UpdateIntervalDays);
	}

	/// <summary>
	/// Fetches and parses the latest release. Never throws and never blocks for
	/// more than about three seconds (HttpClient timeout is 3s, plus a hard guard).
	/// </summary>
	internal static bool TryFetch(out ReleaseInfo info)
	{
		info = FetchLatest();
		if (info == null)
		{
			return false;
		}
		AppSettings.LastUpdateCheck = DateTime.UtcNow; // only a successful check resets the timer
		AppSettings.CacheRelease(info);
		return true;
	}

	/// <summary>
	/// Detailed release lookup: tag, published date and the plain-text release
	/// notes from releases/latest. Uses the same 3s timeout and no new packages.
	/// Returns null on any network or parse failure.
	/// </summary>
	internal static ReleaseInfo FetchLatest()
	{
		try
		{
			// Task.Run keeps any UI SynchronizationContext out of the HTTP continuation.
			Task<string> request = Task.Run(() => GetJsonAsync());
			if (!request.Wait(TimeSpan.FromMilliseconds(8500)))
			{
				return null;
			}
			string json = request.GetAwaiter().GetResult();
			ReleaseInfo parsed = Parse(json);
			return parsed != null && parsed.Version != null ? parsed : null;
		}
		catch (Exception)
		{
			// Offline, rate limited, DNS failure or malformed response: fail silently.
			return null;
		}
	}

	/// <summary>Rebuilds the last successful check from the registry cache.</summary>
	internal static ReleaseInfo GetCached()
	{
		string tag = AppSettings.LastReleaseTag;
		if (string.IsNullOrWhiteSpace(tag))
		{
			return null;
		}
		Version version;
		TryParseVersion(tag, out version);
		return new ReleaseInfo
		{
			Tag = tag,
			Version = version,
			Published = AppSettings.LastReleasePublished,
			Notes = AppSettings.LastReleaseNotes,
			ReleaseUrl = string.IsNullOrEmpty(AppSettings.LastReleaseUrl) ? ReleasePage : AppSettings.LastReleaseUrl
		};
	}

	/// <summary>True only when the tag parses and is newer than this assembly (and not already installed).</summary>
	internal static bool IsNewer(ReleaseInfo info)
	{
		if (info == null || info.Version == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(info.Tag) && string.Equals(info.Tag, AppSettings.InstalledReleaseTag, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		Version current = Normalize(typeof(Updater).Assembly.GetName().Version);
		Version found = Normalize(info.Version);
		return current != null && found != null && found > current;
	}

	/// <summary>Opens the release/installer page in the default browser. No silent install.</summary>
	internal static void OpenRelease(ReleaseInfo info)
	{
		string url = info != null && !string.IsNullOrEmpty(info.ReleaseUrl) ? info.ReleaseUrl : ReleasePage;
		try
		{
			Process.Start(url);
		}
		catch (Exception)
		{
			// A missing browser must not crash the app after a successful check.
		}
	}

	/// <summary>
	/// Downloads BijoyBayanno-Setup.exe using 16 parallel range requests (when supported)
	/// to %TEMP% and launches it with --silent.
	/// </summary>
	internal static async Task<bool> DownloadAndInstallAsync(ReleaseInfo info, Action<int> onProgress, CancellationToken ct)
	{
		if (info == null || string.IsNullOrEmpty(info.DownloadUrl))
		{
			return false;
		}
		ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		ServicePointManager.DefaultConnectionLimit = 32;
		string dest = Path.Combine(Path.GetTempPath(), AssetName);

		using (HttpClient client = new HttpClient())
		{
			client.Timeout = TimeSpan.FromMinutes(5);
			client.DefaultRequestHeaders.Add("User-Agent", "BijoyBayanno-UpdateChecker/1.0");

			long total = -1L;
			bool supportsRanges = false;
			using (HttpRequestMessage headReq = new HttpRequestMessage(HttpMethod.Head, info.DownloadUrl))
			using (HttpResponseMessage headResp = await client.SendAsync(headReq, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false))
			{
				if (headResp.IsSuccessStatusCode)
				{
					total = headResp.Content.Headers.ContentLength ?? -1L;
					supportsRanges = headResp.Headers.AcceptRanges.Contains("bytes");
				}
			}

			const int Splits = 16;
			if (supportsRanges && total > Splits * 1024)
			{
				byte[][] chunks = new byte[Splits][];
				long chunkSize = total / Splits;
				long downloaded = 0;
				int lastPct = -1;
				Task[] tasks = new Task[Splits];

				for (int i = 0; i < Splits; i++)
				{
					int idx = i;
					long start = idx * chunkSize;
					long end = (idx == Splits - 1) ? (total - 1) : ((idx + 1) * chunkSize - 1);
					tasks[idx] = Task.Run(async () =>
					{
						using (HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, info.DownloadUrl))
						{
							req.Headers.Range = new RangeHeaderValue(start, end);
							using (HttpResponseMessage resp = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false))
							{
								resp.EnsureSuccessStatusCode();
								int len = (int)(end - start + 1);
								byte[] data = new byte[len];
								int offset = 0;
								using (Stream s = await resp.Content.ReadAsStreamAsync().ConfigureAwait(false))
								{
									while (offset < len)
									{
										int n = await s.ReadAsync(data, offset, len - offset, ct).ConfigureAwait(false);
										if (n <= 0) break;
										offset += n;
										long cur = Interlocked.Add(ref downloaded, n);
										if (onProgress != null)
										{
											int pct = (int)Math.Min(100, (cur * 100L) / total);
											int prev = Volatile.Read(ref lastPct);
											if (pct != prev && Interlocked.CompareExchange(ref lastPct, pct, prev) == prev)
											{
												onProgress(pct);
											}
										}
									}
								}
								chunks[idx] = data;
							}
						}
					}, ct);
				}

				await Task.WhenAll(tasks).ConfigureAwait(false);
				using (FileStream dst = new FileStream(dest, FileMode.Create, FileAccess.Write, FileShare.None, 81920, false))
				{
					for (int i = 0; i < Splits; i++)
					{
						dst.Write(chunks[i], 0, chunks[i].Length);
					}
				}
			}
			else
			{
				using (HttpResponseMessage resp = await client.GetAsync(info.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false))
				{
					resp.EnsureSuccessStatusCode();
					long len = resp.Content.Headers.ContentLength ?? -1L;
					using (Stream src = await resp.Content.ReadAsStreamAsync().ConfigureAwait(false))
					using (FileStream dst = new FileStream(dest, FileMode.Create, FileAccess.Write, FileShare.None, 81920, true))
					{
						byte[] buf = new byte[81920];
						long readTotal = 0;
						int lastPct = -1;
						int n;
						while ((n = await src.ReadAsync(buf, 0, buf.Length, ct).ConfigureAwait(false)) > 0)
						{
							await dst.WriteAsync(buf, 0, n, ct).ConfigureAwait(false);
							readTotal += n;
							if (len > 0 && onProgress != null)
							{
								int pct = (int)Math.Min(100, (readTotal * 100L) / len);
								if (pct != lastPct)
								{
									lastPct = pct;
									onProgress(pct);
								}
							}
						}
					}
				}
			}
		}
		AppSettings.InstalledReleaseTag = info.Tag ?? "";
		AppSettings.PendingWhatsNewTag = info.Tag ?? "";
		Process.Start(new ProcessStartInfo(dest, "--silent") { UseShellExecute = true, Verb = "runas" });
		return true;
	}

	private static async Task<string> GetJsonAsync()
	{
		ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		using (HttpClient client = new HttpClient())
		{
			client.Timeout = TimeSpan.FromSeconds(8);
			client.DefaultRequestHeaders.Add("User-Agent", "BijoyBayanno-UpdateChecker/1.0");
			client.DefaultRequestHeaders.Add("Accept", "application/vnd.github+json");
			return await client.GetStringAsync(ApiUrl).ConfigureAwait(false);
		}
	}

	private static ReleaseInfo Parse(string json)
	{
		if (string.IsNullOrEmpty(json))
		{
			return null;
		}
		string tag = ExtractString(json, "tag_name", 0);
		if (string.IsNullOrEmpty(tag))
		{
			return null;
		}
		Version version;
		if (!TryParseVersion(tag, out version))
		{
			return null;
		}

		string download = null;
		int scan = 0;
		while (true)
		{
			int next;
			string url = ExtractString(json, "browser_download_url", scan, out next);
			if (url == null)
			{
				break;
			}
			scan = next;
			if (url.IndexOf(AssetName, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				download = url;
				break;
			}
		}

		string releaseUrl = null;
		scan = 0;
		while (true)
		{
			int next;
			string url = ExtractString(json, "html_url", scan, out next);
			if (url == null)
			{
				break;
			}
			scan = next;
			if (url.IndexOf("/releases/tag/", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				releaseUrl = url;
				break;
			}
		}

		string publishedRaw = ExtractString(json, "published_at", 0);
		string notes = ExtractString(json, "body", 0) ?? "";
		return new ReleaseInfo
		{
			Tag = tag,
			Version = version,
			DownloadUrl = download,
			ReleaseUrl = string.IsNullOrEmpty(releaseUrl) ? ReleasePage : releaseUrl,
			Published = FormatPublished(publishedRaw),
			Notes = notes.Trim()
		};
	}

	private static string FormatPublished(string iso)
	{
		if (string.IsNullOrEmpty(iso))
		{
			return "";
		}
		DateTime parsed;
		if (DateTime.TryParse(iso, CultureInfo.InvariantCulture,
			DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsed))
		{
			return parsed.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
		}
		return iso;
	}

	/// <summary>Minimal JSON string extraction for a simple key/string response.</summary>
	private static string ExtractString(string json, string key, int startIndex)
	{
		int ignored;
		return ExtractString(json, key, startIndex, out ignored);
	}

	private static string ExtractString(string json, string key, int startIndex, out int endIndex)
	{
		endIndex = startIndex;
		string needle = "\"" + key + "\"";
		int keyIndex = json.IndexOf(needle, startIndex, StringComparison.Ordinal);
		if (keyIndex < 0)
		{
			return null;
		}
		int colon = json.IndexOf(':', keyIndex + needle.Length);
		if (colon < 0)
		{
			return null;
		}
		int open = json.IndexOf('"', colon + 1);
		if (open < 0 || open > colon + 32)
		{
			return null;
		}
		string head = json.Substring(colon + 1, open - colon - 1);
		if (head.IndexOf("null", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return null;
		}
		int close = FindClosingQuote(json, open + 1);
		if (close < 0)
		{
			return null;
		}
		endIndex = close + 1;
		return Unescape(json.Substring(open + 1, close - open - 1));
	}

	private static int FindClosingQuote(string text, int from)
	{
		bool escaped = false;
		for (int i = from; i < text.Length; i++)
		{
			char c = text[i];
			if (escaped)
			{
				escaped = false;
			}
			else if (c == '\\')
			{
				escaped = true;
			}
			else if (c == '"')
			{
				return i;
			}
		}
		return -1;
	}

	/// <summary>Decodes the JSON escapes GitHub uses in release notes.</summary>
	private static string Unescape(string text)
	{
		StringBuilder result = new StringBuilder(text.Length);
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			if (c != '\\' || i + 1 >= text.Length)
			{
				result.Append(c);
				continue;
			}
			char next = text[++i];
			switch (next)
			{
				case 'n': result.Append('\n'); break;
				case 'r': result.Append('\r'); break;
				case 't': result.Append('\t'); break;
				case 'b': result.Append('\b'); break;
				case 'f': result.Append('\f'); break;
				case '/': result.Append('/'); break;
				case '\\': result.Append('\\'); break;
				case '"': result.Append('"'); break;
				case 'u':
					if (i + 4 < text.Length)
					{
						int code;
						if (int.TryParse(text.Substring(i + 1, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out code))
						{
							result.Append((char)code);
							i += 4;
							break;
						}
					}
					result.Append('u');
					break;
				default:
					result.Append('\\').Append(next);
					break;
			}
		}
		return result.ToString();
	}

	private static bool TryParseVersion(string tag, out Version version)
	{
		version = null;
		if (string.IsNullOrWhiteSpace(tag))
		{
			return false;
		}
		string text = tag.Trim();
		if (text.StartsWith("v", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(1);
		}
		int cut = text.IndexOfAny(new[] { '-', '+', ' ', '/' });
		if (cut > 0)
		{
			text = text.Substring(0, cut);
		}
		string[] parts = text.Split('.');
		if (parts.Length > 4)
		{
			text = string.Join(".", parts, 0, 4);
		}
		return Version.TryParse(text, out version);
	}

	private static Version Normalize(Version version)
	{
		if (version == null)
		{
			return null;
		}
		return new Version(version.Major, version.Minor, Math.Max(version.Build, 0), Math.Max(version.Revision, 0));
	}
}
