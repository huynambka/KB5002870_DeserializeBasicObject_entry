using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002A89 RID: 10889
	internal enum SqlserverBrokerDialogState
	{
		// Token: 0x04011229 RID: 70185
		STARTEDINBOUND,
		// Token: 0x0401122A RID: 70186
		STARTEDOUTBOUND,
		// Token: 0x0401122B RID: 70187
		CONVERSING,
		// Token: 0x0401122C RID: 70188
		DISCONNECTEDINBOUND,
		// Token: 0x0401122D RID: 70189
		ERROR,
		// Token: 0x0401122E RID: 70190
		DISCONNECTOUTBOUND,
		// Token: 0x0401122F RID: 70191
		CLOSED
	}
}
