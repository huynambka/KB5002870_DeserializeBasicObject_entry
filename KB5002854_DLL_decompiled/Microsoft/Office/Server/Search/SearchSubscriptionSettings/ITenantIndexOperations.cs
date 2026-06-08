using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.lib.OM.SearchSubscriptionSettings;

namespace Microsoft.Office.Server.Search.SearchSubscriptionSettings;

public interface ITenantIndexOperations
{
	IDictionary<string, object> GetSettingsByRealmId(Guid realmId);

	IDictionary<string, object> GetSettingsBySiteSubscriptionId(Guid siteSubscriptionId);

	SearchTenantSettings GetSearchTenantSettings(Guid siteSubscriptionId);

	SearchTenantSettings GetSearchTenantSettingsByRealmId(Guid realmId);

	IList<SearchTenantSettings> GetAllSearchTenantSettings(bool includeInactive = false);
}
