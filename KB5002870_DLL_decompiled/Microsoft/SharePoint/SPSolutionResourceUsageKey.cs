using System;

namespace Microsoft.SharePoint;

internal struct SPSolutionResourceUsageKey
{
	public Guid SiteId;

	public Guid SolutionId;

	public SPSolutionResourceUsageKey(SPSolutionResourceUsageRecord record)
	{
		SiteId = record.SiteId;
		SolutionId = record.SolutionId;
	}
}
