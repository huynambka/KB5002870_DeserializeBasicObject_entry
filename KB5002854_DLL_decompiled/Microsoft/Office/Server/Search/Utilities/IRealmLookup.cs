using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Utilities;

public interface IRealmLookup
{
	bool TryGetRealm(Guid spSiteSubscriptionId, out Guid realm);

	bool TryGetRealm(SPContext context, out Guid realm);
}
