using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Navigation.REST
{
	// Token: 0x02001D3C RID: 7484
	[ClientCallableType(Name = "PublishingNavigationProviderType", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{B41843BF-7AC6-4DD8-96AA-D955ADD965BF}", IsBeta = true)]
	internal enum PublishingNavigationProviderType
	{
		// Token: 0x0400C35D RID: 50013
		InvalidSiteMapProvider,
		// Token: 0x0400C35E RID: 50014
		PortalSiteMapProvider,
		// Token: 0x0400C35F RID: 50015
		TaxonomySiteMapProvider
	}
}
