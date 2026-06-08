using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AB2 RID: 10930
	internal enum SqlserverLatchMode
	{
		// Token: 0x04011436 RID: 70710
		NL,
		// Token: 0x04011437 RID: 70711
		KP,
		// Token: 0x04011438 RID: 70712
		SH,
		// Token: 0x04011439 RID: 70713
		UP,
		// Token: 0x0401143A RID: 70714
		EX,
		// Token: 0x0401143B RID: 70715
		DT,
		// Token: 0x0401143C RID: 70716
		LASTLATCH
	}
}
