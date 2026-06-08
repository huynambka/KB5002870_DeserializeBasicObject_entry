using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid CorrelationId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid FarmId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string MachineName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ParentType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ParentTypeGuid { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteSubscriptionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime Timestamp { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime TimestampUtc { get; private set; }

	public BaseSlapiEvent(SPLogEventUsageEntry entry)
	{
		CorrelationId = entry.CorrelationId;
		FarmId = entry.FarmId;
		MachineName = entry.MachineName;
		ParentType = entry.ParentType.ToString();
		ParentTypeGuid = entry.ParentTypeGuid;
		SiteSubscriptionId = entry.SiteSubscriptionId;
		Timestamp = entry.Timestamp;
		TimestampUtc = entry.TimestampUtc;
	}
}
