using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027E0 RID: 10208
	internal enum SqlserverPageSplitOperationState
	{
		// Token: 0x0400FE6F RID: 65135
		SPLITEMPTYBTREE = 6,
		// Token: 0x0400FE70 RID: 65136
		SPLITFORDELETE = 2,
		// Token: 0x0400FE71 RID: 65137
		SPLITFORGHOST = 1,
		// Token: 0x0400FE72 RID: 65138
		SPLITFORINSERT = 0,
		// Token: 0x0400FE73 RID: 65139
		SPLITFORINTERNALNODE = 4,
		// Token: 0x0400FE74 RID: 65140
		SPLITFORROOTNODE,
		// Token: 0x0400FE75 RID: 65141
		SPLITFORUPDATE = 3
	}
}
