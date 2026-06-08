using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002754 RID: 10068
	internal enum UcsConnectionState
	{
		// Token: 0x0400F77C RID: 63356
		Error = 13,
		// Token: 0x0400F77D RID: 63357
		MaxState,
		// Token: 0x0400F77E RID: 63358
		None = 0,
		// Token: 0x0400F77F RID: 63359
		OneASC = 3,
		// Token: 0x0400F780 RID: 63360
		OneISC = 2,
		// Token: 0x0400F781 RID: 63361
		Online = 12,
		// Token: 0x0400F782 RID: 63362
		TwoASC = 5,
		// Token: 0x0400F783 RID: 63363
		TwoISC = 4,
		// Token: 0x0400F784 RID: 63364
		WaitArb = 11,
		// Token: 0x0400F785 RID: 63365
		WaitASCConf = 7,
		// Token: 0x0400F786 RID: 63366
		WaitISCConf = 6,
		// Token: 0x0400F787 RID: 63367
		WaitLN = 1,
		// Token: 0x0400F788 RID: 63368
		WaitPMS = 9,
		// Token: 0x0400F789 RID: 63369
		WaitReject = 8,
		// Token: 0x0400F78A RID: 63370
		WaitValidation = 10
	}
}
