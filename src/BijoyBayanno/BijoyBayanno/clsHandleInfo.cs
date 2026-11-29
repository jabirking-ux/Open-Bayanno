namespace BijoyBayanno;

public class clsHandleInfo
{
	private int lnghWnd;

	private clsLayouts layStatus;

	public int Handle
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
