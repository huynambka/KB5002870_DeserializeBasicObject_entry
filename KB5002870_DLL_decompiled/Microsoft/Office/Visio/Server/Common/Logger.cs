namespace Microsoft.Office.Visio.Server.Common;

internal abstract class Logger
{
	public static Logger Current;

	public abstract void LogMessageTag(uint tag, LogCategory category, LogTraceLevel level, string output, params object[] data);

	public abstract void LogEvent(LogEventType type, params string[] data);

	public abstract void StartMethodTag(uint tag, LogCategory category, string methodName);

	public abstract void EndMethodTag(uint tag, LogCategory category, string methodName);
}
