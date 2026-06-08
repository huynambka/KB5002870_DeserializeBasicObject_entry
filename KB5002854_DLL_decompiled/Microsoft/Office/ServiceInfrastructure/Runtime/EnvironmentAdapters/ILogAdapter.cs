using System;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface ILogAdapter
{
	void TraceTag(uint tag, LogCategory category, Log.Level level, string message);

	void TraceTag(uint tag, LogCategory category, Log.Level level, string format, params object[] data);

	void ProxyTraceTag(uint tag, string exeName, DateTime timestamp, LogCategory category, Log.Level level, string format, params object[] data);

	bool ShouldTrace(LogCategory category, Log.Level level);

	void CorrelationStart(Guid guid);

	void CorrelationAdd(string key, string value);

	void CorrelationEnd();

	Guid CorrelationGet();

	void Flush();

	MonitoredScope CreateMonitoredScope(string scopeName);

	string GetTraceLogLocation();
}
