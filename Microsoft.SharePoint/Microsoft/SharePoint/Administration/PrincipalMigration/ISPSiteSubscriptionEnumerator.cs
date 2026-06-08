using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.PrincipalMigration
{
	// Token: 0x02001DD8 RID: 7640
	internal interface ISPSiteSubscriptionEnumerator
	{
		// Token: 0x06012E07 RID: 77319
		bool TryGetSiteSubscriptionIdsToMigrate(out IEnumerable<Guid> siteSubscriptionIds);
	}
}
