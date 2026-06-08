using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003389 RID: 13193
	internal enum SyncStatus
	{
		// Token: 0x040196E1 RID: 104161
		NotSet,
		// Token: 0x040196E2 RID: 104162
		NoChanges,
		// Token: 0x040196E3 RID: 104163
		FullData,
		// Token: 0x040196E4 RID: 104164
		Incremental,
		// Token: 0x040196E5 RID: 104165
		ResyncNeeded
	}
}
