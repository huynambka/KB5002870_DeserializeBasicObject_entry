using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200174F RID: 5967
	[Flags]
	public enum SPWorkItemStatus
	{
		// Token: 0x04009986 RID: 39302
		None = 0,
		// Token: 0x04009987 RID: 39303
		InProgress = 1,
		// Token: 0x04009988 RID: 39304
		Completed = 2,
		// Token: 0x04009989 RID: 39305
		AutodeletedOld = 4,
		// Token: 0x0400998A RID: 39306
		ExponentialBackoff = 8,
		// Token: 0x0400998B RID: 39307
		ThrottledFetch = 16,
		// Token: 0x0400998C RID: 39308
		All = 3
	}
}
