using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BijoyBayanno;

[StandardModule]
internal sealed class myFunctions
{
	public enum Style
	{
		ES_UPPERCASE = 8,
		ES_NUMBER = 0x2000
	}

	public static bool TrayMode;

	public static string Password;

	private const int WM_NCLBUTTONDOWN = 161;

	private const int HTCAPTION = 2;

	private const int GWL_STYLE = -16;

	[DllImport("user32", CharSet = CharSet.Ansi, EntryPoint = "SendMessageA", ExactSpelling = true, SetLastError = true)]
	public static extern int SendMessage(int hWnd, int wMsg, int wParam, int lParam);

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int ReleaseCapture();

	[DllImport("user32", CharSet = CharSet.Ansi, EntryPoint = "FindWindowExA", ExactSpelling = true, SetLastError = true)]
	private static extern int FindWindowEx(int hWnd1, int hWnd2, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpsz1, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpsz2);

	[DllImport("user32", CharSet = CharSet.Ansi, EntryPoint = "GetWindowLongA", ExactSpelling = true, SetLastError = true)]
	public static extern int GetWindowLong(int hwnd, int nIndex);

	[DllImport("user32", CharSet = CharSet.Ansi, EntryPoint = "SetWindowLongA", ExactSpelling = true, SetLastError = true)]
	public static extern int SetWindowLong(int hwnd, int nIndex, int dwNewLong);

	public static bool Drag(Form Client)
	{
		RustBridge.Drag(Client.Handle); // PATCH: drag implemented in Rust
		Client.Top = 0;
		return false;
	}

	public static string VerifyPath(string Path)
	{
		if (!Path.EndsWith("\\"))
		{
			Path += "\\";
		}
		return Path;
	}

	public static string Encrypt(string Number)
	{
		return RustBridge.Encrypt(Number); // PATCH: implemented in Rust
	}

	public static void SetControlStyle(Control TargetControl, Style NewStyleType)
	{
		int hwnd = default(int);
		if (TargetControl is TextBox)
		{
			hwnd = (int)TargetControl.Handle;
		}
		else if (TargetControl is ComboBox)
		{
			int hWnd = (int)TargetControl.Handle;
			string lpsz = null;
			string lpsz2 = null;
			hwnd = FindWindowEx(hWnd, 0, ref lpsz, ref lpsz2);
		}
		int windowLong = GetWindowLong(hwnd, -16);
		windowLong |= (int)NewStyleType;
		int num = SetWindowLong(hwnd, -16, windowLong);
		TargetControl.Refresh();
	}

	public static int DefineKey(string Key)
	{
		return RustBridge.DefineKey(Key); // PATCH: implemented in Rust
	}
}
