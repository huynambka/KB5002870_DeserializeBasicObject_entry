using System;

namespace Microsoft.SharePoint.Administration;

internal class SPPreviewSiteInfo
{
	public Guid SiteId { get; set; }

	public Guid SourceSiteId { get; set; }

	public DateTime ExpirationDate { get; set; }

	public Guid SiteSubscriptionId { get; set; }
}
