using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ActivitySiphonResponseLogNonAudit : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid EventId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime EventTimestampUtc { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool Succeeded { get; private set; }

	public ActivitySiphonResponseLogNonAudit(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("EventId", out var value) && value is Guid)
		{
			EventId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("EventTimestampUtc", out value) && value is DateTime)
		{
			EventTimestampUtc = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("Succeeded", out value) && value is bool)
		{
			Succeeded = (bool)value;
		}
	}
}
