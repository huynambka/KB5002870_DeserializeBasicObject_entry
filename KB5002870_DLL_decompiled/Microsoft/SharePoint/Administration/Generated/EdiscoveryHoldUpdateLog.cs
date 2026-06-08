using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class EdiscoveryHoldUpdateLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid EDiscoverySiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid CaseId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid HoldId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ActionType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SourceType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string HoldStatus { get; private set; }

	public EdiscoveryHoldUpdateLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("EDiscoverySiteId", out var value) && value is Guid)
		{
			EDiscoverySiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("CaseId", out value) && value is Guid)
		{
			CaseId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("HoldId", out value) && value is Guid)
		{
			HoldId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("ActionType", out value))
		{
			ActionType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SourceType", out value))
		{
			SourceType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("HoldStatus", out value))
		{
			HoldStatus = value as string;
		}
	}
}
