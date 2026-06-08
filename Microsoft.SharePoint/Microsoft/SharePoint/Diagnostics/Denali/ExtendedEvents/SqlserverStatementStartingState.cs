using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002803 RID: 10243
	internal enum SqlserverStatementStartingState
	{
		// Token: 0x0401012C RID: 65836
		Normal,
		// Token: 0x0401012D RID: 65837
		Recompiled,
		// Token: 0x0401012E RID: 65838
		ExecutionPlanFlush
	}
}
