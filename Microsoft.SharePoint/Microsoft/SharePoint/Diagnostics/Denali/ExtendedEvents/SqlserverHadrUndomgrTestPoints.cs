using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027B0 RID: 10160
	internal enum SqlserverHadrUndomgrTestPoints
	{
		// Token: 0x0400FA9A RID: 64154
		TestPointAfterLayingDownVLFHeader = 6,
		// Token: 0x0400FA9B RID: 64155
		TestPointAfterPhysicalFileCreate = 5,
		// Token: 0x0400FA9C RID: 64156
		TestPointAfterPhysicalFileGrow = 3,
		// Token: 0x0400FA9D RID: 64157
		TestPointAfterRecreatingLogFile = 9,
		// Token: 0x0400FA9E RID: 64158
		TestPointAfterSyncingLogs = 8,
		// Token: 0x0400FA9F RID: 64159
		TestPointAfterUndoLSNSet = 1,
		// Token: 0x0400FAA0 RID: 64160
		TestPointBeforeDBInfoUpdate,
		// Token: 0x0400FAA1 RID: 64161
		TestPointBeforePhysicalFileShrink = 4,
		// Token: 0x0400FAA2 RID: 64162
		TestPointLast = 10,
		// Token: 0x0400FAA3 RID: 64163
		TestPointNULL = 0,
		// Token: 0x0400FAA4 RID: 64164
		TestPointScanPassedFailoverLSN = 7
	}
}
