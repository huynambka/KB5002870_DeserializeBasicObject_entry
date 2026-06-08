using Microsoft.Office.Web.Security.SandboxLogging;

namespace Microsoft.Office.Web.Common.RequestPipe;

public class SandBoxLog : ILog
{
	private LogCategory _category;

	public LogCategory Category => _category;

	public SandBoxLog(LogCategory category)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_category = category;
	}

	public void HandleTraceTag(uint tag, UlsTraceLevel level, string message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Log.TraceTag(tag, Category, GetMsospLogLevel(level), "{0}", message);
	}

	public bool HandleDebugAssertTag(uint tag, string message)
	{
		return false;
	}

	public void HandleShipAssertSzTag(uint tag, string message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Log.ShipAssertTag(tag, Category, false, "{0}", message);
	}

	public void HandleShipAssertTag(uint tag)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Log.ShipAssertTag(tag, Category, condition: false, "Ship assert failed");
	}

	private static Log.Level GetMsospLogLevel(UlsTraceLevel level)
	{
		if (level >= UlsTraceLevel.ulstlVerbose)
		{
			return Log.Level.Verbose;
		}
		if (level >= UlsTraceLevel.ulstlMedium)
		{
			return Log.Level.Info;
		}
		if (level >= UlsTraceLevel.ulstlMonitorable)
		{
			return Log.Level.Warning;
		}
		return Log.Level.Error;
	}
}
