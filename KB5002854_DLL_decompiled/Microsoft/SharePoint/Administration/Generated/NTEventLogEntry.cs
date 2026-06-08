using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class NTEventLogEntry : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime EventLogTimestamp { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool LogType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Severity { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Source { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long Event { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Category { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Description { get; private set; }

	public NTEventLogEntry(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("EventLogTimestamp", out var value) && value is DateTime)
		{
			EventLogTimestamp = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("LogType", out value) && value is bool)
		{
			LogType = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("Severity", out value) && value is int)
		{
			Severity = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Source", out value))
		{
			Source = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Event", out value) && value is long)
		{
			Event = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("Category", out value))
		{
			Category = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Description", out value))
		{
			Description = value as string;
		}
	}
}
