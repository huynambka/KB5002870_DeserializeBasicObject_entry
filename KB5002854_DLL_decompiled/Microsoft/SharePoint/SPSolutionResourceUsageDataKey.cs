using System;

namespace Microsoft.SharePoint;

internal struct SPSolutionResourceUsageDataKey
{
	public Guid SolutionId;

	public Guid ResourceId;

	public SPSolutionResourceUsageDataKey(SPSolutionResourceUsageRecord record)
	{
		SolutionId = record.SolutionId;
		ResourceId = record.ResourceId;
	}
}
