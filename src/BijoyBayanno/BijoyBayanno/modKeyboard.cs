#define DEBUG
using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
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

	public static int AM;

	private static bool delayKey;

	private static int delayTimer;

	private static string delayOut;

	private static string lastDelayOut = "";

	// Timestamp (Environment.TickCount) of the last juk replacement.
	private static int lastJukTick;

	private static bool flagLeft;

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

	public static int KeyboardHandle;

	[MarshalAs(UnmanagedType.FunctionPtr)]
	private static KeyboardHookDelegate callback;

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int UnhookWindowsHookEx(int hHook);

	[DllImport("user32", CharSet = CharSet.Ansi, EntryPoint = "SetWindowsHookExA", ExactSpelling = true, SetLastError = true)]
	public static extern int SetWindowsHookEx(int idHook, KeyboardHookDelegate lpfn, int hmod, int dwThreadId);

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int GetAsyncKeyState(int vKey);

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int CallNextHookEx(int hHook, int nCode, int wParam, KBDLLHOOKSTRUCT lParam);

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

	private static bool ReQue(string Text)
	{
		Que = RustBridge.ReQue(Que, Text);
		return false;
	}

	// Guards against a stale/out-of-range curLayout after the layout list changes.
	private static clsLayouts CurrentLayout()
	{
		if (Layout == null || curLayout < 0 || curLayout >= Layout.Length) return null;
		clsLayouts l = Layout[curLayout];
		if (l == null || l.Key == null || l.Key.Count == 0) return null;
		return l;
	}

	public static bool IsHooked(ref KBDLLHOOKSTRUCT Hookstruct)
	{
		checked
		{
			bool result = false;
			try
			{
				int rustId;
				bool rustHit = RustBridge.ShortcutMatch(ShortcutBlob, Hookstruct.vkCode, MyProject.Computer.Keyboard.CtrlKeyDown, MyProject.Computer.Keyboard.AltKeyDown, MyProject.Computer.Keyboard.ShiftKeyDown, out rustId);
				int num = LayoutNumber - 2;
				if (Layout != null && num > Layout.Length - 1) num = Layout.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
						if (rustHit && Layout != null && num2 < Layout.Length && Layout[num2] != null && Layout[num2].ID == rustId)
					{
						if (MyProject.Forms.frmMain.comLayouts.SelectedIndex == Layout[num2].ID + 1)
						{
							defLayout = MyProject.Forms.frmMain.comLayouts.SelectedIndex;
							mHandleInfo.RemoveInfo(GetForegroundWindow());
							MyProject.Forms.frmMain.comLayouts.SelectedIndex = 0;
						}
						else
						{
							MyProject.Forms.frmMain.comLayouts.SelectedIndex = Layout[num2].ID + 1;
							mHandleInfo.AddInfo(GetForegroundWindow(), Layout[num2]);
							Que = new string('♠', 20);
						}
						result = true;
						return result;
					}
					num2++;
				}
				clsLayouts cur = CurrentLayout();
				if (cur == null) return false;
				if (string.IsNullOrEmpty(Que)) Que = new string('♠', 20);
				if (Que.Length > 20) Que = Strings.Right(Que, 20);
				if (!MyProject.Computer.Keyboard.CtrlKeyDown & !MyProject.Computer.Keyboard.AltKeyDown & (curLayout != -1))
				{
					if (Hookstruct.vkCode == 8)
					{
						ReQue("♠");
					}
					if (Hookstruct.vkCode == 13)
					{
						ReQue("\r\n");
					}
					if (!cur.Key.ContainsKey(32) & (Hookstruct.vkCode == 32))
					{
						ReQue(" ");
					}
					bool flag = false;
					if (MyProject.Computer.Keyboard.ShiftKeyDown)
					{
						if (cur.Key.ContainsKey(Hookstruct.vkCode))
						{
							string text = Conversions.ToString(cur.Key[Hookstruct.vkCode][3]);
							if (Operators.CompareString(Strings.Left(text, 5), "DeInc", TextCompare: false) == 0)
							{
								if (!delayKey & (delayTimer == 4))
								{
									delayKey = true;
									delayTimer = Conversions.ToInteger(Operators.AddObject(4, Conversion.Int(Strings.Right(text, 1))));
									Pass = true;
									DoKeyBoardA((NativeMethods.KEYEVENTF)0, 8);
									DoKeyBoardA(NativeMethods.KEYEVENTF.KEYUP, 8);
									Pass = false;
								}
							}
							else if (Operators.CompareString(text, "MoveL", TextCompare: false) == 0)
							{
								Pass = true;
								DoKeyBoardA((NativeMethods.KEYEVENTF)0, 37);
								DoKeyBoardA(NativeMethods.KEYEVENTF.KEYUP, 37);
								Pass = false;
								flagLeft = true;
							}
							if (Operators.CompareString(text, "Delay", TextCompare: false) == 0)
							{
								if (delayTimer == 5)
								{
									lastDelayOut = delayOut;
								}
								delayKey = true;
								delayTimer = 5;
								delayOut = Conversions.ToString(cur.Key[Hookstruct.vkCode][1]);
								ReQue(delayOut);
								flag = true;
							}
							else
							{
								string text2 = Conversions.ToString(cur.Key[Hookstruct.vkCode][1]);
								if (flagLeft)
								{
									try
									{
										Que = Strings.Left(Que, Que.Length - 2) + text2 + Strings.Right(Que, 2);
										Que = Strings.Right(Que, 20);
									}
									catch (Exception ex)
									{
										ProjectData.SetProjectError(ex);
										ProjectData.ClearProjectError();
									}
								}
								else
								{
									ReQue(text2);
								}
								SendKey(text2);
								if (delayTimer > 0)
								{
									delayTimer--;
								}
								flag = true;
							}
							if (Operators.CompareString(text, "MoveL", TextCompare: false) == 0)
							{
								Pass = true;
								DoKeyBoardA((NativeMethods.KEYEVENTF)0, 39);
								DoKeyBoardA(NativeMethods.KEYEVENTF.KEYUP, 39);
								Pass = false;
								flagLeft = false;
							}
							if (Operators.CompareString(text, "Xtra", TextCompare: false) == 0)
							{
								ReQue("\u200c");
							}
						}
					}
					else if (cur.Key.ContainsKey(Hookstruct.vkCode))
					{
						string text3 = Conversions.ToString(cur.Key[Hookstruct.vkCode][2]);
						if (Operators.CompareString(Strings.Left(text3, 5), "DeInc", TextCompare: false) == 0)
						{
							if (!delayKey & (delayTimer == 4))
							{
								delayKey = true;
								delayTimer = Conversions.ToInteger(Operators.AddObject(4, Conversion.Int(Strings.Right(text3, 1))));
								Pass = true;
								DoKeyBoardA((NativeMethods.KEYEVENTF)0, 8);
								DoKeyBoardA(NativeMethods.KEYEVENTF.KEYUP, 8);
								Pass = false;
							}
						}
						else if (Operators.CompareString(text3, "MoveL", TextCompare: false) == 0)
						{
							Pass = true;
							DoKeyBoardA((NativeMethods.KEYEVENTF)0, 37);
							DoKeyBoardA(NativeMethods.KEYEVENTF.KEYUP, 37);
							Pass = false;
						}
						if (Operators.CompareString(text3, "Delay", TextCompare: false) == 0)
						{
							if (delayTimer == 5)
							{
								lastDelayOut = delayOut;
							}
							delayKey = true;
							delayTimer = 5;
							delayOut = Conversions.ToString(cur.Key[Hookstruct.vkCode][0]);
							if (Operators.CompareString(text3, "MoveL", TextCompare: false) == 0)
							{
								Que = Strings.Left(Que, Que.Length - 1) + delayOut + Strings.Right(Que, 1);
								Que = Strings.Right(Que, 20);
							}
							else
							{
								ReQue(delayOut);
							}
							flag = true;
						}
						else
						{
							string text2 = Conversions.ToString(cur.Key[Hookstruct.vkCode][0]);
							if (Operators.CompareString(text3, "MoveL", TextCompare: false) == 0)
							{
								Que = Strings.Left(Que, Que.Length - 1) + text2 + Strings.Right(Que, 1);
								Que = Strings.Right(Que, 20);
							}
							else
							{
								ReQue(text2);
							}
							SendKey(text2);
							if (delayTimer > 0)
							{
								delayTimer--;
							}
							flag = true;
						}
						if (Operators.CompareString(text3, "MoveL", TextCompare: false) == 0)
						{
							Pass = true;
							DoKeyBoardA((NativeMethods.KEYEVENTF)0, 39);
							DoKeyBoardA(NativeMethods.KEYEVENTF.KEYUP, 39);
							Pass = false;
						}
						if (Operators.CompareString(text3, "Xtra", TextCompare: false) == 0)
						{
							ReQue("\u200c");
						}
					}
					if (cur.Juk.Count > 0)
					{
						int num5 = 5;
						int num9;
						int num4;
						do
						{
							string text2 = Strings.Right(Que, num5);
							string jukValue;
							if (RustBridge.JukGet(cur.JukBlob, text2, out jukValue))
							{
								if (delayTimer == 5)
								{
									num5--;
								}
								if (delayTimer == 3)
								{
									lastDelayOut = "";
									delayOut = "";
								}
								if (text2.Contains("\u200c"))
								{
									num5--;
								}
								// PATCH: non-blocking replacement for Thread.Sleep(10).
								// SendInput queues backspaces and replacement text in order, so the
								// old sleep only throttled our own injected keys; output is identical.
								int jukTick = Environment.TickCount;
								int jukGap = jukTick - lastJukTick;
								if (jukGap < 0) jukGap = 0; // Environment.TickCount wrap guard
								Debug.WriteLine("Juk replace gap=" + jukGap + "ms");
								lastJukTick = jukTick;
								int num6 = num5;
								int num7 = 1;
								while (true)
								{
									int num8 = num7;
									num4 = num6;
									if (num8 > num4)
									{
										break;
									}
									Pass = true;
									DoKeyBoardA(NativeMethods.KEYEVENTF.UNICODE, 8);
									DoKeyBoardA(NativeMethods.KEYEVENTF.KEYUP, 8);
									Pass = false;
									num7++;
								}
								text2 = jukValue;
								if (!text2.EndsWith(lastDelayOut))
								{
									if (delayKey & (lastDelayOut.Length > 0) & (delayTimer == 5))
									{
										delayKey = false;
										SendKey(lastDelayOut);
										lastDelayOut = "";
									}
									else if (delayKey & (delayTimer == 4))
									{
										delayKey = false;
										SendKey(delayOut);
										delayOut = "";
									}
								}
								else
								{
									lastDelayOut = "";
									if (delayTimer == 4)
									{
										SendKey(delayOut);
										delayOut = "";
									}
								}
								if ((delayTimer == 5) & delayKey)
								{
									delayKey = false;
								}
								SendKey(text2);
								ReQue(text2);
								delayKey = false;
								delayTimer = 0;
							}
							num5 += -1;
							num9 = num5;
							num4 = 2;
						}
						while (num9 >= num4);
					}
					if (delayKey && delayTimer == 4)
					{
						ReQue(delayOut);
						SendKey(delayOut);
						delayKey = false;
					}
					if (flag)
					{
						result = true;
						return result;
					}
				}
				result = false;
				return result;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private static void SendKey(string Text)
	{
		RustBridge.SendText(Text); // PATCH: character loop implemented in Rust
	}

	private static void SendKeyByte(short KeyCode)
	{
		Pass = true;
		RustBridge.SendUnicode(KeyCode, false);
		RustBridge.SendUnicode(KeyCode, true);
		Pass = false;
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
		KeyboardHandle = SetWindowsHookEx(13, callback, Marshal.GetHINSTANCE(Assembly.GetExecutingAssembly().GetModules()[0]).ToInt32(), 0);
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

	private static bool Hooked()
	{
		return KeyboardHandle != 0;
	}

	public static void UnhookKeyboard()
	{
		if (Hooked())
		{
			UnhookWindowsHookEx(KeyboardHandle);
			KeyboardHandle = 0;
		}
	}

	// Public safety hook: the coordinator should call this from
	// AppDomain.CurrentDomain.UnhandledException (and from form close) so a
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
