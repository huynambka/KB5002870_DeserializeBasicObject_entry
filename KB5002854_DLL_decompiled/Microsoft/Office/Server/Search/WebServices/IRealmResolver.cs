using System;

namespace Microsoft.Office.Server.Search.WebServices;

public interface IRealmResolver
{
	Guid GetSiteSubscriptionIdFromSubStore(Guid realm);

	Guid GetSystemTenantRealm();
}
