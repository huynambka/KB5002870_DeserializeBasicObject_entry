using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002795 RID: 10133
	internal enum SqlserverHadrCommitPolicy
	{
		// Token: 0x0400F996 RID: 63894
		ArrayLast = 4,
		// Token: 0x0400F997 RID: 63895
		Delay = 1,
		// Token: 0x0400F998 RID: 63896
		DoNothing = 0,
		// Token: 0x0400F999 RID: 63897
		KillAll = 3,
		// Token: 0x0400F99A RID: 63898
		WaitForHarden = 2
	}
}
