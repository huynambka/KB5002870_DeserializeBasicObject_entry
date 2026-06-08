using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027AD RID: 10157
	internal enum SqlserverHadrSyncState
	{
		// Token: 0x0400FA74 RID: 64116
		INVALID = 128,
		// Token: 0x0400FA75 RID: 64117
		LAST = 12,
		// Token: 0x0400FA76 RID: 64118
		LOG = 4,
		// Token: 0x0400FA77 RID: 64119
		NOT = 1,
		// Token: 0x0400FA78 RID: 64120
		NOTJOINED = 0,
		// Token: 0x0400FA79 RID: 64121
		REDO = 8,
		// Token: 0x0400FA7A RID: 64122
		SUSPENDED = 2
	}
}
