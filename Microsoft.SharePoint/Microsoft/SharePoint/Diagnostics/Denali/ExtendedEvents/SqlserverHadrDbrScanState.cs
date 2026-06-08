using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027A1 RID: 10145
	internal enum SqlserverHadrDbrScanState
	{
		// Token: 0x0400F9F3 RID: 63987
		AcceptingLog = 6,
		// Token: 0x0400F9F4 RID: 63988
		Count,
		// Token: 0x0400F9F5 RID: 63989
		SendingLog = 5,
		// Token: 0x0400F9F6 RID: 63990
		SendWatermark = 2,
		// Token: 0x0400F9F7 RID: 63991
		Uninitialized = 0,
		// Token: 0x0400F9F8 RID: 63992
		WaitForRedo = 4,
		// Token: 0x0400F9F9 RID: 63993
		WaitForUndo = 3,
		// Token: 0x0400F9FA RID: 63994
		WaitForWatermark = 1
	}
}
