using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ScheduledInsightsQueryLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid TenantId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string QueryName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteGroup { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Count { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long Size { get; private set; }

	public ScheduledInsightsQueryLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("TenantId", out var value) && value is Guid)
		{
			TenantId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("QueryName", out value))
		{
			QueryName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SiteGroup", out value))
		{
			SiteGroup = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Count", out value) && value is int)
		{
			Count = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Size", out value) && value is long)
		{
			Size = (long)value;
		}
	}
}
