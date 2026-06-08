using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200280C RID: 10252
	internal enum SqlosTaskTransition
	{
		// Token: 0x04010167 RID: 65895
		Attach = 5,
		// Token: 0x04010168 RID: 65896
		Detach,
		// Token: 0x04010169 RID: 65897
		InstantResuming = 1,
		// Token: 0x0401016A RID: 65898
		Resuming = 0,
		// Token: 0x0401016B RID: 65899
		Suspending = 2,
		// Token: 0x0401016C RID: 65900
		SwitchToNonPreemptive = 4,
		// Token: 0x0401016D RID: 65901
		SwitchToPreemptive = 3
	}
}
