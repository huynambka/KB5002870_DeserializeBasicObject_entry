using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDeletedSiteLookupInfo
{
	public Guid SiteId { get; set; }

	public Guid DatabaseId { get; set; }

	public Guid ApplicationId { get; set; }

	public Guid SiteSubscriptionId { get; set; }

	public string Path { get; set; }

	public DateTime DeletionTime { get; set; }

	public bool HostHeaderIsSiteName { get; set; }

	internal SPHostHeaderSiteUriScheme HostHeaderSiteUriScheme { get; set; }

	internal string AppSiteDomainId { get; set; }

	internal string SubscriptionName { get; set; }

	internal List<SPSiteUrl> SiteUrls { get; set; }

	internal string RedirectUrl { get; set; }
}
