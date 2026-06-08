using System;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers
{
	// Token: 0x020021BA RID: 8634
	internal enum SequenceNumberErrorValue
	{
		// Token: 0x0400DC50 RID: 56400
		Success,
		// Token: 0x0400DC51 RID: 56401
		SequenceUninitialized = -1,
		// Token: 0x0400DC52 RID: 56402
		PersistenceTimerStopped = -2,
		// Token: 0x0400DC53 RID: 56403
		DiskReadFailure = -3,
		// Token: 0x0400DC54 RID: 56404
		MutexRetrievalFailure = -4,
		// Token: 0x0400DC55 RID: 56405
		DiskNumberIncrementFailure = -5,
		// Token: 0x0400DC56 RID: 56406
		InvalidDateRequest = -6,
		// Token: 0x0400DC57 RID: 56407
		DisabledViaKillswitch = -7
	}
}
