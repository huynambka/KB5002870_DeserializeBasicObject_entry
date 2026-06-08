using System;

namespace Microsoft.SharePoint;

internal class SiteResourceUsageInfo
{
	public Guid SiteId = Guid.Empty;

	public SPSolutionResourceUsageData ResourceUsageData;
}
