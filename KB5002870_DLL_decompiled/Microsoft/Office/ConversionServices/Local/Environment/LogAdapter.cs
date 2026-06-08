using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Environment.Sharepoint;

namespace Microsoft.Office.ConversionServices.Local.Environment;

internal sealed class LogAdapter : ILogAdapter
{
	private static ULSTraceLevel[] s_ulsTraceLevelMapping = new ULSTraceLevel[5]
	{
		ULSTraceLevel.VerboseEx,
		ULSTraceLevel.Verbose,
		ULSTraceLevel.Medium,
		ULSTraceLevel.Monitorable,
		ULSTraceLevel.Unexpected
	};

	internal LogAdapter()
	{
	}

	void ILogAdapter.CorrelationAdd(string key, string value)
	{
		ULS.CorrelationAdd(key, value);
	}

	void ILogAdapter.CorrelationEnd()
	{
		ULS.CorrelationEnd();
	}

	Guid ILogAdapter.CorrelationGet()
	{
		return ULS.CorrelationGet();
	}

	void ILogAdapter.CorrelationStart(Guid guid)
	{
		ULS.CorrelationStart(guid);
	}

	MonitoredScope ILogAdapter.CreateMonitoredScope(string scopeName)
	{
		return new MonitoredScope(null);
	}

	void ILogAdapter.Flush()
	{
		ULS.FlushTrace();
	}

	private static ULSTraceLevel LogLevelToUlsTraceLevel(Microsoft.Office.Web.Common.Log.Level level)
	{
		if (level < Microsoft.Office.Web.Common.Log.Level.Spam || (int)level > s_ulsTraceLevelMapping.Length)
		{
			Log.Trace(Log.Category.Generic, Log.Level.Warning, "Unknown logging level {0} ({1})", level, (int)level);
			return ULSTraceLevel.Monitorable;
		}
		return s_ulsTraceLevelMapping[(int)level];
	}

	bool ILogAdapter.ShouldTrace(LogCategory category, Microsoft.Office.Web.Common.Log.Level level)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return ULS.ShouldTrace(UlsMapping.LogCategoryToUlsCategory(category), LogLevelToUlsTraceLevel(level));
	}

	void ILogAdapter.TraceTag(uint tag, LogCategory category, Microsoft.Office.Web.Common.Log.Level level, string format, params object[] data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(tag, UlsMapping.LogCategoryToUlsCategory(category), LogLevelToUlsTraceLevel(level), format, data);
	}

	void ILogAdapter.TraceTag(uint tag, LogCategory category, Microsoft.Office.Web.Common.Log.Level level, string message)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(tag, UlsMapping.LogCategoryToUlsCategory(category), LogLevelToUlsTraceLevel(level), message);
	}

	void ILogAdapter.ProxyTraceTag(uint tag, string exeName, DateTime timestamp, LogCategory category, Microsoft.Office.Web.Common.Log.Level level, string format, params object[] data)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendProxyTraceTag(tag, exeName, timestamp, UlsMapping.LogCategoryToUlsCategory(category), LogLevelToUlsTraceLevel(level), format, data);
	}

	string ILogAdapter.GetTraceLogLocation()
	{
		return null;
	}
}
