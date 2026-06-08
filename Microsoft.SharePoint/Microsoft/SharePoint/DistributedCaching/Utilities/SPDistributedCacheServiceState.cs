using System;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A20 RID: 6688
	internal enum SPDistributedCacheServiceState
	{
		// Token: 0x0400AC77 RID: 44151
		Invalid,
		// Token: 0x0400AC78 RID: 44152
		ReadyToConfigure,
		// Token: 0x0400AC79 RID: 44153
		ConfiguredForDifferentProvider,
		// Token: 0x0400AC7A RID: 44154
		ConfiguredForSPProvider
	}
}
