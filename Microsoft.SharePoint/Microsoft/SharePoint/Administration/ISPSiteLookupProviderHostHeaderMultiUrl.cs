using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200064D RID: 1613
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface ISPSiteLookupProviderHostHeaderMultiUrl
	{
		// Token: 0x06003FD7 RID: 16343
		SPSiteMultiUrlLookupInfo LookupHostHeaderSiteIdAndZone(string hostHeaderAndPath, SPHostHeaderSiteUriScheme scheme);

		// Token: 0x06003FD8 RID: 16344
		void AddUrlToHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone, string appSiteDomainId, out string newAppSiteDomainId);

		// Token: 0x06003FD9 RID: 16345
		void SetZoneForHostHeaderSiteUrl(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone);

		// Token: 0x06003FDA RID: 16346
		void RemoveUrlFromHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri);

		// Token: 0x06003FDB RID: 16347
		List<SPSiteUrl> GetUrlsForHostHeaderSite(Guid siteId);

		// Token: 0x06003FDC RID: 16348
		void AddUrlToDeletedHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone, string appSiteDomainId, Guid databaseId);

		// Token: 0x06003FDD RID: 16349
		void SetUrlZoneForDeletedSite(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone, Guid databaseId);

		// Token: 0x06003FDE RID: 16350
		List<SPSiteLookupInfo> LookupManagedPathSitesByRootHostHeader(string rootHostHeader, SPHostHeaderSiteUriScheme uriScheme);
	}
}
