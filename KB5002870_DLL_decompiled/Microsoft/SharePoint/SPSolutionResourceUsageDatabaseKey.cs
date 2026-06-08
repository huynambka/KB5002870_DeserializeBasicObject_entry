using System;

namespace Microsoft.SharePoint;

internal struct SPSolutionResourceUsageDatabaseKey
{
	public Guid SiteId;

	public Guid SolutionId;

	public Guid ResourceId;

	public SPSolutionResourceUsageDatabaseKey(SPSolutionResourceUsageRecord record)
	{
		SiteId = record.SiteId;
		SolutionId = record.SolutionId;
		ResourceId = record.ResourceId;
	}
}
