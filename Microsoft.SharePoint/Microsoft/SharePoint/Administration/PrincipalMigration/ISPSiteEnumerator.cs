using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.PrincipalMigration
{
	// Token: 0x02001DD7 RID: 7639
	internal interface ISPSiteEnumerator
	{
		// Token: 0x06012E06 RID: 77318
		IEnumerable<SPSite> GetSitesToMigrate(SPContentDatabase contentDatabase);
	}
}
