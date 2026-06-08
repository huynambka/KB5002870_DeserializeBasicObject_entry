using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200064F RID: 1615
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal interface ISPSiteLookupProviderAppSiteDomain
	{
		// Token: 0x06003FEB RID: 16363
		List<SPSiteUrl> SetAppSiteDomainPrefix(Guid siteId, string subscriptionName, bool overwrite, string appSiteDomainIdToUse, out string newAppSiteDomainId);

		// Token: 0x06003FEC RID: 16364
		string CreateNewAppSiteDomainIds(int count, string subscriptionName);
	}
}
