using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027AC RID: 10156
	internal enum SqlserverHadrSuspendResumeSource
	{
		// Token: 0x0400FA68 RID: 64104
		APPLY = 4,
		// Token: 0x0400FA69 RID: 64105
		CAPTURE = 3,
		// Token: 0x0400FA6A RID: 64106
		Count = 9,
		// Token: 0x0400FA6B RID: 64107
		NULL = -1,
		// Token: 0x0400FA6C RID: 64108
		PARTNER = 1,
		// Token: 0x0400FA6D RID: 64109
		REDO,
		// Token: 0x0400FA6E RID: 64110
		RESTART = 5,
		// Token: 0x0400FA6F RID: 64111
		REVALIDATION = 7,
		// Token: 0x0400FA70 RID: 64112
		UNDO = 6,
		// Token: 0x0400FA71 RID: 64113
		USER = 0,
		// Token: 0x0400FA72 RID: 64114
		XRFUPDATE = 8
	}
}
