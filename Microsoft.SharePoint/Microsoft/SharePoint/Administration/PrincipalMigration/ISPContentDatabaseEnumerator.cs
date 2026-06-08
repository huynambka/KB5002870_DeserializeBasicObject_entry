using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.PrincipalMigration
{
	// Token: 0x02001DD6 RID: 7638
	internal interface ISPContentDatabaseEnumerator
	{
		// Token: 0x06012E05 RID: 77317
		IEnumerable<SPContentDatabase> GetContentDatabasesToMigrate();
	}
}
