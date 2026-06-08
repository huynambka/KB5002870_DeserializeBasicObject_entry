using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000648 RID: 1608
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISPSiteLookupProviderRecycleBin
	{
		// Token: 0x06003FC6 RID: 16326
		bool AddDeletedSite(SPDeletedSiteLookupInfo dsli);

		// Token: 0x06003FC7 RID: 16327
		bool IsRecycleBinEnabled();

		// Token: 0x06003FC8 RID: 16328
		bool RemoveSite(Guid siteId, Guid databaseId);

		// Token: 0x06003FC9 RID: 16329
		bool RecycleSite(Guid siteId, Guid databaseId);

		// Token: 0x06003FCA RID: 16330
		bool RestoreSite(Guid siteId, Guid databaseId);

		// Token: 0x06003FCB RID: 16331
		ArrayList LookupDeletedSites(SPWebApplication application, string sitePath, int rowLimit);

		// Token: 0x06003FCC RID: 16332
		ArrayList LookupDeletedSitesByQuery(SPWebApplication application, Guid siteSubscriptionId, string strPathLike, DateTime deletionTimeFrom, DateTime deletionTimeTo, Guid siteId, int rowLimit);

		// Token: 0x06003FCD RID: 16333
		ArrayList LookupDeletedSitesBySiteId(SPWebApplication application, Guid siteId, int rowLimit);

		// Token: 0x06003FCE RID: 16334
		SPDeletedSiteLookupInfo LookupDeletedSite(SPWebApplication application, Guid databaseId, Guid siteId);
	}
}
