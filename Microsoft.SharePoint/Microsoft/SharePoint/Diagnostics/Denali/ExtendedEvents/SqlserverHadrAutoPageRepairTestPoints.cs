using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002792 RID: 10130
	internal enum SqlserverHadrAutoPageRepairTestPoints
	{
		// Token: 0x0400F976 RID: 63862
		TestPointBeforeClearingSuspectEntry = 7,
		// Token: 0x0400F977 RID: 63863
		TestPointBeforeFixingPage = 3,
		// Token: 0x0400F978 RID: 63864
		TestPointBeforePageRecorded = 2,
		// Token: 0x0400F979 RID: 63865
		TestPointBeforeRequestSent = 1,
		// Token: 0x0400F97A RID: 63866
		TestPointBeforeRestartingDB = 5,
		// Token: 0x0400F97B RID: 63867
		TestPointBeforeRestorePendingReset = 8,
		// Token: 0x0400F97C RID: 63868
		TestPointBeforeSendingPageBack = 4,
		// Token: 0x0400F97D RID: 63869
		TestPointBeforeSuspendingDB = 6,
		// Token: 0x0400F97E RID: 63870
		TestPointInGettingCorruptedPage = 9,
		// Token: 0x0400F97F RID: 63871
		TestPointLast,
		// Token: 0x0400F980 RID: 63872
		TestPointNULL = 0
	}
}
