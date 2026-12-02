#define DEBUG
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using BijoyBayanno.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BijoyBayanno;

[StandardModule]
internal sealed class modKeyboard
{
	public struct KBDLLHOOKSTRUCT
	{
		public int vkCode;

		public int scanCode;

		public int flags;

		public int time;

		public int dwExtraInfo;
	}

	public delegate int KeyboardHookDelegate(int Code, int wParam, ref KBDLLHOOKSTRUCT lParam);

	public static clsLayouts[] Layout;

	public static int LayoutNumber;

	public static string Que;

	// Serialized layout shortcuts for the Rust matcher.
	public static string ShortcutBlob;

	public static int curLayout;

	public static int defLayout;
	// Combo index explicitly chosen by the user. The foreground watcher uses
	// this as its fallback so an explicit selection is never replayed away.
	public static int ManualLayout = -1;
	public static bool ApplyingForeground;

	public static int AM;

	public const int KEYEVENTF_EXTENDEDKEY = 1;

	public const int KEYEVENTF_KEYUP = 2;

	public const int KEYEVENTF_UNICODE = 4;

	public const int KEYEVENTF_SCANCODE = 8;

	public const int WM_SETTEXT = 12;

	public static bool Pass;

	private const int HC_ACTION = 0;

	private const int LLKHF_EXTENDED = 1;

	private const int LLKHF_INJECTED = 16;

	private const int LLKHF_ALTDOWN = 32;

	private const int LLKHF_UP = 128;

	private const int WM_KEYUP = 257;

	private const int WM_KEYDOWN = 256;

	public const int VK_TAB = 9;

	public const int VK_CONTROL = 17;

	public const int VK_ESCAPE = 27;

	public const int VK_DELETE = 46;

	private const int WH_KEYBOARD_LL = 13;

	public static IntPtr KeyboardHandle;

	[MarshalAs(UnmanagedType.FunctionPtr)]
	private static KeyboardHookDelegate callback;

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int UnhookWindowsHookEx(IntPtr hHook);

	[DllImport("user32", CharSet = CharSet.Ansi, EntryPoint = "SetWindowsHookExA", ExactSpelling = true, SetLastError = true)]
	public static extern IntPtr SetWindowsHookEx(int idHook, KeyboardHookDelegate lpfn, IntPtr hmod, int dwThreadId);

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int GetAsyncKeyState(int vKey);

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int CallNextHookEx(IntPtr hHook, int nCode, int wParam, KBDLLHOOKSTRUCT lParam);

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int GetForegroundWindow();

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern void keybd_event(byte bVk, byte bScan, int dwFlags, int dwExtraInfo);

	[DllImport("user32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern IntPtr SendMessage(IntPtr hWnd, int Msg, UIntPtr wParam, IntPtr lParam);

	private static void DoKeyBoard(NativeMethods.KEYEVENTF flags, int key)
	{
		NativeMethods.INPUT pInputs = default(NativeMethods.INPUT);
		NativeMethods.KEYBDINPUT ki = default(NativeMethods.KEYBDINPUT);
		pInputs.dwType = NativeMethods.InputType.Keyboard;
		pInputs.ki = ki;
		pInputs.ki.wVk = 0;
		pInputs.ki.wScan = checked((short)key);
		pInputs.ki.time = 0;
		pInputs.ki.dwFlags = flags;
		pInputs.ki.dwExtraInfo = IntPtr.Zero;
		int cbSize = Marshal.SizeOf(typeof(NativeMethods.INPUT));
		if (NativeMethods.SendInput(1, ref pInputs, cbSize) == 0)
		{
			Debug.WriteLine(Marshal.GetLastWin32Error());
		}
	}

	private static void DoKeyBoardA(NativeMethods.KEYEVENTF flags, short key)
	{
		NativeMethods.INPUT pInputs = default(NativeMethods.INPUT);
		NativeMethods.KEYBDINPUT ki = default(NativeMethods.KEYBDINPUT);
		pInputs.dwType = NativeMethods.InputType.Keyboard;
		pInputs.ki = ki;
		pInputs.ki.wVk = Convert.ToInt16(key);
		pInputs.ki.wScan = 0;
		pInputs.ki.time = 0;
		pInputs.ki.dwFlags = flags;
		pInputs.ki.dwExtraInfo = IntPtr.Zero;
		int cbSize = Marshal.SizeOf(typeof(NativeMethods.INPUT));
		if (NativeMethods.SendInput(1, ref pInputs, cbSize) == 0)
		{
			Debug.WriteLine(Marshal.GetLastWin32Error());
		}
	}

	// Only the current layout is serialized for the Rust conversion engine.
	// This is glue over existing clsLayouts data; all decisions are made in Rust.
	private static string ConversionBlob(clsLayouts cur)
	{
		StringBuilder sb = new StringBuilder();
		if ((cur.Name != null && cur.Name.EndsWith("Phonetic", StringComparison.OrdinalIgnoreCase))) sb.Append("P\t1\n");
		sb.Append(ShortcutBlob ?? "");
		if (cur.Key != null)
		{
			foreach (KeyValuePair<int, ArrayList> entry in cur.Key)
			{
				ArrayList slots = entry.Value;
				sb.Append("K\t").Append(entry.Key).Append('\t');
				for (int i = 0; i < 4; i++)
				{
					string slot = i < slots.Count && slots[i] != null ? Conversions.ToString(slots[i]) : "";
					sb.Append(RustBridge.Hex(slot));
					sb.Append(i < 3 ? '\t' : '\n');
				}
			}
		}
		sb.Append(cur.JukBlob ?? "");
		return sb.ToString();
	}

	// Single Rust call per key stroke. The bridge converts, updates the queue
	// and all delay state, and injects text / VK / backspaces itself. The only
	// payload coming back is UI work: S<id><toggle> for a layout shortcut.
	private static bool ProcessKey(int vk)
	{
		bool handled = false;
		try
		{
			if (Layout == null) return false;
			clsLayouts cur = curLayout >= 0 && curLayout < Layout.Length ? Layout[curLayout] : null;
			// Shortcut evaluation must still run when no layout is active.
			string blob = cur != null && cur.Key != null && cur.Key.Count > 0 ? ConversionBlob(cur) : (ShortcutBlob ?? "");
			string newQue;
			string uiOps;
			int selectedIndex = MyProject.Forms.frmMain.SelectedLayoutId() + 1;
			Pass = true;
			try
			{
				handled = RustBridge.ProcessKey(vk,
					MyProject.Computer.Keyboard.ShiftKeyDown,
					MyProject.Computer.Keyboard.CtrlKeyDown,
					MyProject.Computer.Keyboard.AltKeyDown,
					blob, Que, selectedIndex, out newQue, out uiOps);
			}
			finally
			{
				Pass = false;
			}
			Que = newQue;
			if (!string.IsNullOrEmpty(uiOps) && uiOps[0] == 'S')
			{
				int i = 1;
				int id = 0;
				while (i < uiOps.Length && uiOps[i] >= '0' && uiOps[i] <= '9')
				{
					id = id * 10 + (uiOps[i] - '0');
					i++;
				}
				bool toggle = i < uiOps.Length && uiOps[i] == '1';
				if (id >= 0 && id < Layout.Length)
				{
					MyProject.Forms.frmMain.SelectLayoutById(toggle ? -1 : id);
				}
			}
			ConversionLogger.Log("vk=" + vk + " ui=" + (uiOps ?? "") + " handled=" + handled);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			ProjectData.ClearProjectError();
		}
		return handled;
	}

	public static bool IsHooked(ref KBDLLHOOKSTRUCT Hookstruct)
	{
		return ProcessKey(Hookstruct.vkCode);
	}

	private static void SendKey(string Text)
	{
		RustBridge.SendText(Text); // character loop implemented in Rust
	}

	private static void SendKeyByte(short KeyCode)
	{
		Pass = true;
		RustBridge.SendUnicode(KeyCode, false);
		RustBridge.SendUnicode(KeyCode, true);
		Pass = false;
	}

	// Foreground watcher. The bridge installs SetWinEventHook and stores the
	// new HWND atomically; callers poll TakeForegroundHwnd() from a short
	// WinForms timer and then use ForegroundLayoutId() to select the layout.
	public static void InstallForegroundWatcher()
	{
		RustBridge.InstallForegroundWatcher();
	}

	public static void RemoveForegroundWatcher()
	{
		RustBridge.RemoveForegroundWatcher();
	}

	public static IntPtr TakeForegroundHwnd()
	{
		return RustBridge.TakeForegroundHwnd();
	}

	public static int ForegroundLayoutId(IntPtr hwnd)
	{
		if (hwnd == IntPtr.Zero) return -1;
		clsLayouts remembered = mHandleInfo.FindInfo(hwnd.ToInt64());
		return remembered == null ? -1 : remembered.ID;
	}

	public static int KeyboardCallback(int Code, int wParam, ref KBDLLHOOKSTRUCT lParam)
	{
		if ((Code == 0 && wParam == 256) & !Pass)
		{
			Debug.WriteLine("Calling IsHooked");
			// One Rust call owns conversion, state and all key injection. Only a
			// layout-shortcut UI op is applied here.
			if (ProcessKey(lParam.vkCode))
			{
				return 1;
			}
		}
		return CallNextHookEx(KeyboardHandle, Code, wParam, lParam);
	}

	public static void HookKeyboard()
	{
		callback = KeyboardCallback;
		KeyboardHandle = SetWindowsHookEx(13, callback, Marshal.GetHINSTANCE(Assembly.GetExecutingAssembly().GetModules()[0]), 0);
		CheckHooked();
	}

	public static void CheckHooked()
	{
		if (Hooked())
		{
			Debug.WriteLine("Keyboard hooked");
		}
		else
		{
			Debug.WriteLine("Keyboard hook failed: " + Conversions.ToString(Information.Err().LastDllError));
		}
	}

	public static bool Hooked()
	{
		return KeyboardHandle != IntPtr.Zero;
	}

	public static void UnhookKeyboard()
	{
		if (Hooked())
		{
			UnhookWindowsHookEx(KeyboardHandle);
		KeyboardHandle = IntPtr.Zero;
		}
	}

	// Public safety hook: call from UnhandledException / form close so a
	// crashing process never leaves a low-level keyboard hook installed.
	public static void SafetyUnhook()
	{
		try
		{
			UnhookKeyboard();
		}
		catch (Exception ex)
		{
			Debug.WriteLine(ex);
		}
	}
}
