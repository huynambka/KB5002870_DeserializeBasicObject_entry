namespace Microsoft.Office.Graphics;

public abstract class SbLog
{
	public static SbLog sbLog = null;

	public static void Init(SbLog log)
	{
		sbLog = log;
	}

	public static SbLog Get()
	{
		return sbLog;
	}

	public abstract void SbTrace(string msg);

	public abstract void SbDebugAssert(string msg);

	public abstract void SbShipAssert(string msg);

	public abstract void SbUnhandledException(string msg);

	public SbLog()
	{
	}
}
