using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027E2 RID: 10210
	internal enum SqlserverQnBackgroundThreadActivity
	{
		// Token: 0x0400FE7A RID: 65146
		ClockRunStarted = 1,
		// Token: 0x0400FE7B RID: 65147
		ClockRunFinished,
		// Token: 0x0400FE7C RID: 65148
		MasterCleanupTaskStarted,
		// Token: 0x0400FE7D RID: 65149
		MasterCleanupTaskFinished,
		// Token: 0x0400FE7E RID: 65150
		MasterCleanupTaskSkipped
	}
}
