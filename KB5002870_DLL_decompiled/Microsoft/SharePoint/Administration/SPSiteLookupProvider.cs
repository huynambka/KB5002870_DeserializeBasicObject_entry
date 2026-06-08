using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPSiteLookupProvider
{
	public abstract SPSiteLookupInfo LookupSite(SPWebApplication application, string sitePath);

	public abstract SPSiteLookupInfo LookupSite(Guid siteId);

	public abstract SPSiteMultiUrlLookupInfo LookupHostHeaderSiteInfo(string hostHeaderSiteName);

	internal abstract SPSiteMultiUrlLookupInfo LookupAppSiteDomainPrefixSiteIdAndZone(string appSiteDomainPrefix, SPHostHeaderSiteUriScheme scheme);

	public abstract int AddSite(SPSiteLookupInfo info);

	public abstract bool RemoveSite(Guid siteId);

	public abstract void RenameHostHeaderSite(Guid siteId, Uri newHostHeaderSiteUri);

	public abstract void RenamePathBasedSite(Guid siteId, Uri newUri);

	public abstract bool SiteExists(Guid id);

	public abstract void SetSiteSubscription(Guid siteId, Guid siteSubscriptionId);

	public abstract IList<string> GetSiteNames(SPWebApplication application);

	public abstract IList<string> GetSiteNames(SPContentDatabase database);
}
