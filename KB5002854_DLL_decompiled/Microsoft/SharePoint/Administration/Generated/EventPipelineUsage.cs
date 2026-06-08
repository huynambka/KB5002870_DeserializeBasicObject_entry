using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class EventPipelineUsage : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UsageReceiverName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NumberOfEntriesReceived { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NumberOfEntriesFilteredOut { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NumberOfEntriesToSend { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NumberOfAnonEntries { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ExceptionType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalMilliseconds { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int MaxEntryLatencySeconds { get; private set; }

	public EventPipelineUsage(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("UsageReceiverName", out var value))
		{
			UsageReceiverName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("NumberOfEntriesReceived", out value) && value is int)
		{
			NumberOfEntriesReceived = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("NumberOfEntriesFilteredOut", out value) && value is int)
		{
			NumberOfEntriesFilteredOut = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("NumberOfEntriesToSend", out value) && value is int)
		{
			NumberOfEntriesToSend = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("NumberOfAnonEntries", out value) && value is int)
		{
			NumberOfAnonEntries = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ExceptionType", out value))
		{
			ExceptionType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TotalMilliseconds", out value) && value is long)
		{
			TotalMilliseconds = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MaxEntryLatencySeconds", out value) && value is int)
		{
			MaxEntryLatencySeconds = (int)value;
		}
	}
}
