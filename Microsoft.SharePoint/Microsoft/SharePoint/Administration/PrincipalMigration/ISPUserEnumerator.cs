using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.PrincipalMigration
{
	// Token: 0x02001DDE RID: 7646
	internal interface ISPUserEnumerator
	{
		// Token: 0x06012E19 RID: 77337
		IEnumerable<SPUser> GetSiteUsers(SPSite site);
	}
}
