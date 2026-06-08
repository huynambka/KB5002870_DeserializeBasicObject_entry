using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027D7 RID: 10199
	internal enum SqlserverOnlineIndexBuildStage
	{
		// Token: 0x0400FE2D RID: 65069
		Start = 1,
		// Token: 0x0400FE2E RID: 65070
		Stage1ExecutionBegin,
		// Token: 0x0400FE2F RID: 65071
		Stage1ExecutionEnd,
		// Token: 0x0400FE30 RID: 65072
		Stage2ExecutionBegin,
		// Token: 0x0400FE31 RID: 65073
		Stage2ExecutionEnd,
		// Token: 0x0400FE32 RID: 65074
		InsertedRowCount,
		// Token: 0x0400FE33 RID: 65075
		Done
	}
}
