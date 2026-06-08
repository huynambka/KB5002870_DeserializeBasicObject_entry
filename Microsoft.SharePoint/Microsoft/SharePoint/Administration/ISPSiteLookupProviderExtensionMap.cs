using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000651 RID: 1617
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal interface ISPSiteLookupProviderExtensionMap
	{
		// Token: 0x06003FF1 RID: 16369
		Dictionary<Guid, int> GetExtensionMap(Guid siteSubscriptionId);

		// Token: 0x06003FF2 RID: 16370
		Dictionary<Guid, int> GetAllExtensionMap(int mapValueMask);

		// Token: 0x06003FF3 RID: 16371
		void SetExtensionMap(Guid siteSubscriptionId, Guid databaseId, int mapValue);

		// Token: 0x06003FF4 RID: 16372
		void RestoreExtensionMap(Dictionary<Guid, int> extensionMapEntries, Guid databaseId, int extensionMapValue, int countRootSiteCollection);

		// Token: 0x06003FF5 RID: 16373
		void ResetExtensionMap(Guid siteSubscriptionId, Guid databaseId, int mapValue);

		// Token: 0x06003FF6 RID: 16374
		Guid GetDefaultExtensionDataHost(Guid siteSubscriptionId);
	}
}
