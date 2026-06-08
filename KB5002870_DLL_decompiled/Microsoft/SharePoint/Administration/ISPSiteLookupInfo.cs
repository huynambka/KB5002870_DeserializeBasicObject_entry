using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal interface ISPSiteLookupInfo
{
	string Path { get; set; }

	Guid SiteId { get; set; }

	Guid DatabaseId { get; set; }

	Guid ApplicationId { get; set; }

	Guid SiteSubscriptionId { get; set; }

	bool HostHeaderIsSiteName { get; set; }

	SPHostHeaderSiteUriScheme HostHeaderSiteUriScheme { get; set; }

	SPSiteCollectionPropertyCache Cache { get; }

	string AppSiteDomainId { get; set; }

	string SubscriptionName { get; set; }

	string AppSiteDomainPrefix { get; set; }

	List<SPSiteUrl> SiteUrls { get; set; }

	string RedirectUrl { get; set; }
}
