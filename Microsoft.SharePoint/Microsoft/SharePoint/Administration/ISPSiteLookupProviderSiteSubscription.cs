using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200064E RID: 1614
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal interface ISPSiteLookupProviderSiteSubscription
	{
		// Token: 0x06003FDF RID: 16351
		List<Guid> GetSiteSubscriptionsInContentDB(Guid databaseId, bool onlySubsWithFunSites);

		// Token: 0x06003FE0 RID: 16352
		List<Guid> GetSiteSubscriptionsInWebApplication(Guid applicationId);

		// Token: 0x06003FE1 RID: 16353
		List<Guid> GetSiteSubscriptionsInFarm();

		// Token: 0x06003FE2 RID: 16354
		List<Guid> GetSiteIdsBySiteSubscription(Guid subscriptionId);

		// Token: 0x06003FE3 RID: 16355
		List<Guid> GetContentDatabaseIdsBySiteSubscription(Guid subscriptionId);

		// Token: 0x06003FE4 RID: 16356
		List<Guid> GetContentDatabaseIds(Guid subscriptionId);

		// Token: 0x06003FE5 RID: 16357
		List<Guid> GetSiteSubscriptionSiteIdsInContentDatabase(Guid databaseId, Guid subscriptionId);

		// Token: 0x06003FE6 RID: 16358
		List<Guid> GetSiteSubscriptionSiteIdsInWebApplication(Guid applicationId, Guid subscriptionId);

		// Token: 0x06003FE7 RID: 16359
		void SetSubscriptionName(Guid subscriptionId, string subscriptionName);

		// Token: 0x06003FE8 RID: 16360
		bool SupportsSingletonSubscriptionLookups();

		// Token: 0x06003FE9 RID: 16361
		bool DoesSubscriptionExist(Guid subscriptionId, Guid farmId, Guid? webApplicationId, Guid? databaseId);

		// Token: 0x06003FEA RID: 16362
		long GetSiteCountBySiteSubscriptionAndPathPrefix(Guid subscriptionId, string pathPrefix);
	}
}
