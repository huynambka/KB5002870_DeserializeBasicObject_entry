using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ReliabilityLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Tag { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Level { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Message { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Misc { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserAgent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime ClientTime { get; private set; }

	public ReliabilityLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("Tag", out var value))
		{
			Tag = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Level", out value) && value is int)
		{
			Level = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Message", out value))
		{
			Message = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Misc", out value))
		{
			Misc = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserAgent", out value))
		{
			UserAgent = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ClientTime", out value) && value is DateTime)
		{
			ClientTime = (DateTime)value;
		}
	}
}
