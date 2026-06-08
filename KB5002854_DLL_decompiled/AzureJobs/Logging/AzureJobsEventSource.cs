using System;
using System.Diagnostics.Tracing;

namespace AzureJobs.Logging;

[EventSource(Name = "AzureJobsEventSource")]
public class AzureJobsEventSource : EventSource, IAzureJobsLog
{
	[Event(1, Message = "{0}", Level = EventLevel.Informational)]
	public void LogInformational(string message)
	{
		WriteEvent(1, message);
	}

	[Event(2, Message = "{0}", Level = EventLevel.Warning)]
	public void LogWarning(string message)
	{
		WriteEvent(2, message);
	}

	[Event(3, Message = "{0}", Level = EventLevel.Critical)]
	public void LogCritical(string message)
	{
		WriteEvent(3, message);
	}

	[Event(4, Message = "{0}", Level = EventLevel.Error)]
	public void LogException(Exception exception)
	{
		WriteEvent(4, exception.ToString());
	}
}
