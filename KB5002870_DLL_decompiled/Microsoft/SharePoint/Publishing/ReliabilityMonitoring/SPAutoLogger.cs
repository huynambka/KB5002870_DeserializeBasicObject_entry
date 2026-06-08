using Cil.Loggers;

namespace Microsoft.SharePoint.Publishing.ReliabilityMonitoring;

internal class SPAutoLogger<T> : AutoLoggerBase<T> where T : new()
{
	public SPAutoLogger()
		: this(new T())
	{
	}

	public SPAutoLogger(T eventObj)
		: base(eventObj)
	{
	}

	public override void LogEvent(T eventObj)
	{
		SPLogger.LogEvent(eventObj, SPLogLevel.Information, "LogEvent", "d:\\dbs\\el\\zlt\\dev\\otools\\inc\\sts\\stsom\\utilities\\SPLogger.cs", 807);
	}
}
