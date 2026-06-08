namespace Microsoft.Office.Web.Common;

public interface IPerfMeasurement
{
	bool DontLogOnEnd { get; }

	long ElapsedMilliseconds { get; }

	bool IsRunning { get; }

	void Start();

	void End();

	void End(bool shouldLog);

	void LogToUls();

	void SetLogExtras(bool isSuccessful = true, long size = 0L, string extraInfo = null);
}
