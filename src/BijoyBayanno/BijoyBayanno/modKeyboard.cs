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

	// Op codes returned by rs_convert_call (see Rust bridge for the producer).
	private const char OpText = (char)0xE000;
	private const char OpVk = (char)0xE001;
	private const char OpUnicodeBackspace = (char)0xE002;
	private const char OpShortcut = (char)0xE003;
	private const char OpHandled = (char)0xE004;

	// Only the current layout is serialized for the Rust conversion engine.
	// This is glue over existing clsLayouts data; all decisions are made in Rust.
	private static string ConversionBlob(clsLayouts cur)
	{
		StringBuilder sb = new StringBuilder();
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

	// Replays the Rust op stream. Only SendKey / SendInput and the WinForms
	// combo update stay in C#; no conversion state is kept here.
	private static bool ExecuteOps(string ops)
	{
		bool handled = false;
		int i = 0;
		while (i < ops.Length)
		{
			char op = ops[i++];
			if (op == OpText)
			{
				int len = ops[i++];
				SendKey(ops.Substring(i, len));
				i += len;
				handled = true;
			}
			else if (op == OpVk)
			{
				short vk = (short)ops[i++];
				Pass = true;
				DoKeyBoardA((NativeMethods.KEYEVENTF)0, vk);
				DoKeyBoardA(NativeMethods.KEYEVENTF.KEYUP, vk);
				Pass = false;
			}
			else if (op == OpUnicodeBackspace)
			{
				int count = ops[i++];
				for (int k = 0; k < count; k++)
				{
					Pass = true;
					DoKeyBoardA(NativeMethods.KEYEVENTF.UNICODE, 8);
					DoKeyBoardA(NativeMethods.KEYEVENTF.KEYUP, 8);
					Pass = false;
				}
			}
			else if (op == OpHandled)
			{
				handled = true;
			}
			else if (op == OpShortcut)
			{
				int id = ops[i++];
				bool toggle = ops[i++] != 0;
				ApplyShortcut(id, toggle);
				handled = true;
			}
			else
			{
				break;
			}
		}
		return handled;
	}

	private static void ApplyShortcut(int id, bool toggle)
	{
		if (Layout == null || id < 0 || id >= Layout.Length) return;
		if (toggle)
		{
			defLayout = MyProject.Forms.frmMain.comLayouts.SelectedIndex;
			mHandleInfo.RemoveInfo(GetForegroundWindow());
			MyProject.Forms.frmMain.comLayouts.SelectedIndex = 0;
		}
		else
		{
			MyProject.Forms.frmMain.comLayouts.SelectedIndex = id + 1;
			mHandleInfo.AddInfo(GetForegroundWindow(), Layout[id]);
		}
	}

	public static bool IsHooked(ref KBDLLHOOKSTRUCT Hookstruct)
	{
		bool result = false;
		try
		{
			if (Layout == null) return false;
			clsLayouts cur = curLayout >= 0 && curLayout < Layout.Length ? Layout[curLayout] : null;
			// Shortcut evaluation must still run when no layout is active.
			string blob = cur != null && cur.Key != null && cur.Key.Count > 0 ? ConversionBlob(cur) : (ShortcutBlob ?? "");
			string newQue;
			string ops = RustBridge.ConvertCall(Hookstruct.vkCode,
				MyProject.Computer.Keyboard.ShiftKeyDown,
				MyProject.Computer.Keyboard.CtrlKeyDown,
				MyProject.Computer.Keyboard.AltKeyDown,
				blob, Que,
				MyProject.Forms.frmMain.comLayouts.SelectedIndex, out newQue);
			Que = newQue;
			if (string.IsNullOrEmpty(ops)) return false;
			result = ExecuteOps(ops);
			ConversionLogger.Log("vk=" + Hookstruct.vkCode + " ops=" + ops);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			ProjectData.ClearProjectError();
		}
		return result;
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
			if (IsHooked(ref lParam))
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
