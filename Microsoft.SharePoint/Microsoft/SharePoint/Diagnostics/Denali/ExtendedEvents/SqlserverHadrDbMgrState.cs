using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200279E RID: 10142
	internal enum SqlserverHadrDbMgrState
	{
		// Token: 0x0400F9CB RID: 63947
		Created,
		// Token: 0x0400F9CC RID: 63948
		Invalid = 6,
		// Token: 0x0400F9CD RID: 63949
		Started = 3,
		// Token: 0x0400F9CE RID: 63950
		Starting = 1,
		// Token: 0x0400F9CF RID: 63951
		Stopped = 5,
		// Token: 0x0400F9D0 RID: 63952
		Stopping = 4,
		// Token: 0x0400F9D1 RID: 63953
		Undo = 2
	}
}
