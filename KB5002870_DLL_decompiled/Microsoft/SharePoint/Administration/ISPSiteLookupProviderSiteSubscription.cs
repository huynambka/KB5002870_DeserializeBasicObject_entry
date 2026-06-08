using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface ISPSiteLookupProviderSiteSubscription
{
	List<Guid> GetSiteSubscriptionsInContentDB(Guid databaseId, bool onlySubsWithFunSites);

	List<Guid> GetSiteSubscriptionsInWebApplication(Guid applicationId);

	List<Guid> GetSiteSubscriptionsInFarm();

	List<Guid> GetSiteIdsBySiteSubscription(Guid subscriptionId);

	List<Guid> GetContentDatabaseIdsBySiteSubscription(Guid subscriptionId);

	List<Guid> GetContentDatabaseIds(Guid subscriptionId);

	List<Guid> GetSiteSubscriptionSiteIdsInContentDatabase(Guid databaseId, Guid subscriptionId);

	List<Guid> GetSiteSubscriptionSiteIdsInWebApplication(Guid applicationId, Guid subscriptionId);

	void SetSubscriptionName(Guid subscriptionId, string subscriptionName);

	bool SupportsSingletonSubscriptionLookups();

	bool DoesSubscriptionExist(Guid subscriptionId, Guid farmId, Guid? webApplicationId, Guid? databaseId);

	long GetSiteCountBySiteSubscriptionAndPathPrefix(Guid subscriptionId, string pathPrefix);
}
