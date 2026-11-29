using System;
using System.Collections;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace BijoyBayanno;

[StandardModule]
internal sealed class mHandleInfo
{
	public static ArrayList layInfo = new ArrayList();

	[DllImport("user32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern int IsWindow(int hWnd);

	public static bool AddInfo(long Handle, clsLayouts Status)
	{
		try
		{
			foreach (clsHandleInfo item in layInfo)
			{
				if (item.Handle == Handle)
				{
					layInfo.Remove(item);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		clsHandleInfo clsHandleInfo3 = new clsHandleInfo();
		clsHandleInfo3.Handle = checked((int)Handle);
		clsHandleInfo3.Status = Status;
		layInfo.Add(clsHandleInfo3);
		foreach (clsHandleInfo item2 in layInfo)
		{
			if (IsWindow(item2.Handle) == 0)
			{
				layInfo.Remove(item2);
			}
		}
		bool result = default(bool);
		return result;
	}

	public static clsLayouts FindInfo(long Handle)
	{
		foreach (clsHandleInfo item in layInfo)
		{
			if (item.Handle == Handle)
			{
				return item.Status;
			}
		}
		return null;
	}

	public static bool RemoveInfo(long Handle)
	{
		IEnumerator enumerator = layInfo.GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				clsHandleInfo clsHandleInfo2 = (clsHandleInfo)enumerator.Current;
				if (clsHandleInfo2.Handle == Handle)
				{
					layInfo.Remove(clsHandleInfo2);
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		bool result = default(bool);
		return result;
	}
}
