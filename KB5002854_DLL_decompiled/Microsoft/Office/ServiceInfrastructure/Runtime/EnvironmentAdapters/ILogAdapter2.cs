using System;
using Microsoft.Office.ServiceInfrastructure.Definitions;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface ILogAdapter2 : ILogAdapter
{
	event EventHandler Disposing;

	void TraceTag(uint tag, OsiUlsCategory category, Log.Level level, string message);

	void TraceTag(uint tag, OsiUlsCategory category, Log.Level level, string format, params object[] data);

	void ProxyTraceTag(uint tag, string exeName, DateTime timestamp, OsiUlsCategory category, Log.Level level, string message);

	void ProxyTraceTag(uint tag, string exeName, DateTime timestamp, OsiUlsCategory category, Log.Level level, string format, params object[] data);

	void ProxyTraceTag(uint tag, string correlationId, string exeName, DateTime timestamp, OsiUlsCategory category, Log.Level level, string format, params object[] data);

	void ProxyTraceTag(uint tag, string correlationId, string exeName, DateTime timestamp, LogCategory category, Log.Level level, string format, params object[] data);

	void ProxyTraceTag(string timestampUtc, string eventID, string level, string process, string thread, string area, string category, string message, string correlation);

	bool ShouldTrace(LogCategory category, Log.Level level, uint tag);

	bool ShouldTrace(OsiUlsCategory category, Log.Level level);

	bool ShouldTrace(OsiUlsCategory category, Log.Level level, uint tag);

	string GetCategoryName(LogCategory category);

	void ResetRequestCorrelationStack(Guid initialCorrelationId);

	void EnsureValidRequestCorrelationStack();

	void RegisterSanitizeTraceHandler(SanitizeTraceDelegate handler);
}
