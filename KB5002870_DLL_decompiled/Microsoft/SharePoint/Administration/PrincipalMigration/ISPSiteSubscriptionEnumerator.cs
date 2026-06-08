using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.PrincipalMigration;

internal interface ISPSiteSubscriptionEnumerator
{
	bool TryGetSiteSubscriptionIdsToMigrate(out IEnumerable<Guid> siteSubscriptionIds);
}
