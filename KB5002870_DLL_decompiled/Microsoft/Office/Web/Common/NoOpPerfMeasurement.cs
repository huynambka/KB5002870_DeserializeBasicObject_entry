namespace Microsoft.Office.Web.Common;

public class NoOpPerfMeasurement : IPerfMeasurement
{
	public bool DontLogOnEnd => false;

	public long ElapsedMilliseconds => 0L;

	public bool IsRunning => false;

	public void Start()
	{
	}

	public void End()
	{
	}

	public void End(bool shouldLog)
	{
	}

	public void LogToUls()
	{
	}

	public void SetLogExtras(bool isSuccessful = true, long size = 0L, string extraInfo = null)
	{
	}
}
