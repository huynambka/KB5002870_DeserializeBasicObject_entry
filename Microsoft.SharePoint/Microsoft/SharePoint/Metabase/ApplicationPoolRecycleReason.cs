using System;

namespace Microsoft.SharePoint.Metabase
{
	// Token: 0x02002C28 RID: 11304
	[Flags]
	internal enum ApplicationPoolRecycleReason
	{
		// Token: 0x04011F15 RID: 73493
		Any = 255,
		// Token: 0x04011F16 RID: 73494
		Time = 1,
		// Token: 0x04011F17 RID: 73495
		Requests = 2,
		// Token: 0x04011F18 RID: 73496
		Schedule = 4,
		// Token: 0x04011F19 RID: 73497
		Memory = 8,
		// Token: 0x04011F1A RID: 73498
		IsapiUnhealthy = 16,
		// Token: 0x04011F1B RID: 73499
		OnDemand = 32,
		// Token: 0x04011F1C RID: 73500
		ConfigChange = 64,
		// Token: 0x04011F1D RID: 73501
		PrivateMemory = 128
	}
}
