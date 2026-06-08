using System;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Http;
using Microsoft.Office.Server.Search.SearchSubscriptionSettings;

namespace Microsoft.Office.Server.Search.WebServices;

public class RealmResolver : IRealmResolver
{
	private readonly SearchSubscriptionSettingsStore SubStore;

	private readonly Guid SystemTenant;

	public RealmResolver(Guid ssaId)
	{
		SubStore = new SearchSubscriptionSettingsStore(ssaId);
		SystemTenant = new Guid(SharePointAdminUtils.GetSystemTenant());
	}

	public Guid GetSiteSubscriptionIdFromSubStore(Guid realm)
	{
		Guid siteSubscriptionIdByRealmId = SubStore.GetSiteSubscriptionIdByRealmId(realm);
		if (siteSubscriptionIdByRealmId == Guid.Empty && realm != SystemTenant)
		{
			string message = $"Tenant with RealmId: {realm} is absent in SubscriptionSettings.";
			throw BadRequestException.WrapNewInvalidOperationException(message);
		}
		return siteSubscriptionIdByRealmId;
	}

	public Guid GetSystemTenantRealm()
	{
		return SystemTenant;
	}
}
