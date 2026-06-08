using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class IPSubstrateRetentionLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime StartTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime EndTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ActionType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int TotalItems { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SuccessItems { get; private set; }

	public IPSubstrateRetentionLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("StartTime", out var value) && value is DateTime)
		{
			StartTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("EndTime", out value) && value is DateTime)
		{
			EndTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("ActionType", out value))
		{
			ActionType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TotalItems", out value) && value is int)
		{
			TotalItems = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SuccessItems", out value) && value is int)
		{
			SuccessItems = (int)value;
		}
	}
}
