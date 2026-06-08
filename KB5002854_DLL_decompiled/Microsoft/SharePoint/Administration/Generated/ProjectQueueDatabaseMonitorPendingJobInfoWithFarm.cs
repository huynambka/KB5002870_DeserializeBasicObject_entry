using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ProjectQueueDatabaseMonitorPendingJobInfoWithFarm : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FarmLabel { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int PendingCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime QueryDateTime { get; private set; }

	public ProjectQueueDatabaseMonitorPendingJobInfoWithFarm(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("FarmLabel", out var value))
		{
			FarmLabel = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SiteId", out value) && value is Guid)
		{
			SiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteUrl", out value))
		{
			SiteUrl = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PendingCount", out value) && value is int)
		{
			PendingCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("QueryDateTime", out value) && value is DateTime)
		{
			QueryDateTime = (DateTime)value;
		}
	}
}
