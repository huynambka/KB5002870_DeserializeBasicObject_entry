using System;

namespace Microsoft.SharePoint;

internal struct SPSiteResourceUsageWarningRecord
{
	public Guid SiteId;

	public int Flags;

	public double CurrentResourceUsage;

	public double AverageResourceUsage;

	public double ResourceUsageWarning;

	public double ResourceUsageMaximum;
}
