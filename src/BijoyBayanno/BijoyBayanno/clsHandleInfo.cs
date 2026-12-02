namespace BijoyBayanno;

public class clsHandleInfo
{
	private long lnghWnd;

	private clsLayouts layStatus;

	public long Handle
	{
		get
		{
			return lnghWnd;
		}
		set
		{
			lnghWnd = value;
		}
	}

	public clsLayouts Status
	{
		get
		{
			return layStatus;
		}
		set
		{
			layStatus = value;
		}
	}

	public clsHandleInfo()
	{
		lnghWnd = -1;
	}
}
