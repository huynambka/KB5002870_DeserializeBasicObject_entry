using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.Web.Environment.OfficeServer;

public class LogAdapter : LogAdapterBase
{
	public override void TraceTag(uint tag, LogCategory category, Log.Level level, string message)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(tag, UlsMapping.LogCategoryToUlsCategory(category), LogLevelToUlsLevel(level), message);
	}

	public override void TraceTag(uint tag, LogCategory category, Log.Level level, string formatString, params object[] data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(tag, UlsMapping.LogCategoryToUlsCategory(category), LogLevelToUlsLevel(level), formatString, data);
	}

	public override void ProxyTraceTag(uint tag, string exeName, DateTime timestamp, LogCategory category, Log.Level level, string format, params object[] data)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendProxyTraceTag(tag, exeName, timestamp, UlsMapping.LogCategoryToUlsCategory(category), LogLevelToUlsLevel(level), format, data);
	}

	public override bool ShouldTrace(LogCategory category, Log.Level level)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return ULS.ShouldTrace(UlsMapping.LogCategoryToUlsCategory(category), LogLevelToUlsLevel(level));
	}

	public override void CorrelationStart(Guid guid)
	{
		ULS.CorrelationStart(guid);
	}

	public override void CorrelationAdd(string key, string value)
	{
		ULS.CorrelationAdd(key, value);
	}

	public override void CorrelationEnd()
	{
		ULS.CorrelationEnd();
	}

	public override Guid CorrelationGet()
	{
		return ULS.CorrelationGet();
	}

	public override void Flush()
	{
		ULS.FlushTrace();
	}

	public override MonitoredScope CreateMonitoredScope(string scopeName)
	{
		return new MonitoredScope(null);
	}

	public override string GetTraceLogLocation()
	{
		return null;
	}

	private ULSTraceLevel LogLevelToUlsLevel(Log.Level level)
	{
		switch (level)
		{
		case Log.Level.Spam:
			return ULSTraceLevel.VerboseEx;
		case Log.Level.Verbose:
			return ULSTraceLevel.Verbose;
		case Log.Level.Info:
			return ULSTraceLevel.Medium;
		case Log.Level.Warning:
			return ULSTraceLevel.Monitorable;
		case Log.Level.Error:
			return ULSTraceLevel.Unexpected;
		default:
			TraceTag(0u, (LogCategory)385, Log.Level.Warning, "Log Level {0} is not a valid level!", level.ToString());
			return ULSTraceLevel.Monitorable;
		}
	}
}
