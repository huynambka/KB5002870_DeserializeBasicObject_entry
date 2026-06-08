using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISPSiteLookupProviderRecycleBin
{
	bool AddDeletedSite(SPDeletedSiteLookupInfo dsli);

	bool IsRecycleBinEnabled();

	bool RemoveSite(Guid siteId, Guid databaseId);

	bool RecycleSite(Guid siteId, Guid databaseId);

	bool RestoreSite(Guid siteId, Guid databaseId);

	ArrayList LookupDeletedSites(SPWebApplication application, string sitePath, int rowLimit);

	ArrayList LookupDeletedSitesByQuery(SPWebApplication application, Guid siteSubscriptionId, string strPathLike, DateTime deletionTimeFrom, DateTime deletionTimeTo, Guid siteId, int rowLimit);

	ArrayList LookupDeletedSitesBySiteId(SPWebApplication application, Guid siteId, int rowLimit);

	SPDeletedSiteLookupInfo LookupDeletedSite(SPWebApplication application, Guid databaseId, Guid siteId);
}
