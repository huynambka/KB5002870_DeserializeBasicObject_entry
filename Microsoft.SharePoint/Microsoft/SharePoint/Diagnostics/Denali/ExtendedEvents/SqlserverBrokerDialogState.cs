using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200273B RID: 10043
	internal enum SqlserverBrokerDialogState
	{
		// Token: 0x0400F696 RID: 63126
		STARTEDINBOUND,
		// Token: 0x0400F697 RID: 63127
		STARTEDOUTBOUND,
		// Token: 0x0400F698 RID: 63128
		CONVERSING,
		// Token: 0x0400F699 RID: 63129
		DISCONNECTEDINBOUND,
		// Token: 0x0400F69A RID: 63130
		ERROR,
		// Token: 0x0400F69B RID: 63131
		DISCONNECTOUTBOUND,
		// Token: 0x0400F69C RID: 63132
		CLOSED
	}
}
