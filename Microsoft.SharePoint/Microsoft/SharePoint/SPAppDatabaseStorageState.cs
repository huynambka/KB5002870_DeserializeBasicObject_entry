using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001705 RID: 5893
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public enum SPAppDatabaseStorageState
	{
		// Token: 0x04009670 RID: 38512
		Undefined,
		// Token: 0x04009671 RID: 38513
		ExcludedFromArchiving,
		// Token: 0x04009672 RID: 38514
		Active,
		// Token: 0x04009673 RID: 38515
		Cold,
		// Token: 0x04009674 RID: 38516
		Archiving,
		// Token: 0x04009675 RID: 38517
		Deleting,
		// Token: 0x04009676 RID: 38518
		Archived,
		// Token: 0x04009677 RID: 38519
		Restoring,
		// Token: 0x04009678 RID: 38520
		Restored,
		// Token: 0x04009679 RID: 38521
		NonArchivableAppType,
		// Token: 0x0400967A RID: 38522
		ExternalConnectivityEnabled,
		// Token: 0x0400967B RID: 38523
		ArchivalSizeLimitExceeded
	}
}
