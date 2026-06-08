using System;

namespace Microsoft.SharePoint.Administration;

internal class SPUpgradeSiteRequest
{
	public Guid SiteId { get; set; }

	public SPSiteUpgradeType UpgradeType { get; set; }

	public bool SendEmail { get; set; }
}
