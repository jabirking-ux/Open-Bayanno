using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace BijoyBayanno;

public class NativeMethods
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 28)]
	internal struct INPUT
	{
		[FieldOffset(0)]
		public InputType dwType;

		[FieldOffset(4)]
		public MOUSEINPUT mi;

		[FieldOffset(4)]
		public KEYBDINPUT ki;

		[FieldOffset(4)]
		public HARDWAREINPUT hi;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct MOUSEINPUT
	{
		public int dx;

		public int dy;

		public int mouseData;

		public MOUSEEVENTF dwFlags;

		public int time;

		public IntPtr dwExtraInfo;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct KEYBDINPUT
	{
		public short wVk;

		public short wScan;

		public KEYEVENTF dwFlags;

		public int time;

		public IntPtr dwExtraInfo;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct HARDWAREINPUT
	{
		public int uMsg;

		public short wParamL;

		public short wParamH;
	}

	internal enum InputType
	{
		Mouse,
		Keyboard,
		Hardware
	}

	[Flags]
	internal enum MOUSEEVENTF
	{
		MOVE = 1,
		LEFTDOWN = 2,
		LEFTUP = 4,
		RIGHTDOWN = 8,
		RIGHTUP = 0x10,
		MIDDLEDOWN = 0x20,
		MIDDLEUP = 0x40,
		XDOWN = 0x80,
		XUP = 0x100,
		VIRTUALDESK = 0x400,
		WHEEL = 0x800,
		ABSOLUTE = 0x8000
	}

	[Flags]
	internal enum KEYEVENTF
	{
		EXTENDEDKEY = 1,
		KEYUP = 2,
		UNICODE = 4,
		SCANCODE = 8
	}

	[DebuggerNonUserCode]
	public NativeMethods()
	{
	}

	[DllImport("user32.dll", SetLastError = true)]
	internal static extern int SendInput(int cInputs, ref INPUT pInputs, int cbSize);
}
