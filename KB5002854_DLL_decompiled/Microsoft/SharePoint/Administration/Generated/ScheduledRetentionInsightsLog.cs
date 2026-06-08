using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ScheduledRetentionInsightsLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid TenantId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long SizeCovered { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long SizeNotCovered { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Workload { get; private set; }

	public ScheduledRetentionInsightsLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("TenantId", out var value) && value is Guid)
		{
			TenantId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SizeCovered", out value) && value is long)
		{
			SizeCovered = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("SizeNotCovered", out value) && value is long)
		{
			SizeNotCovered = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("Workload", out value))
		{
			Workload = value as string;
		}
	}
}
