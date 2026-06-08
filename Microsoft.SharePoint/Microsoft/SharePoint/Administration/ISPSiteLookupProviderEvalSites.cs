using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000649 RID: 1609
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISPSiteLookupProviderEvalSites
	{
		// Token: 0x06003FCF RID: 16335
		void SetSourceSiteId(Guid siteId, Guid souceSiteId);

		// Token: 0x06003FD0 RID: 16336
		ArrayList LookupEvalSites(SPWebApplication application, Guid siteSubscriptionId);
	}
}
