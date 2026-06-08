using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002764 RID: 10084
	internal enum SqlserverDbccCheckScaleoutReplyType
	{
		// Token: 0x0400F84D RID: 63565
		xEReplyCrossRowsetFact = 4,
		// Token: 0x0400F84E RID: 63566
		xEReplyExtendedIndex,
		// Token: 0x0400F84F RID: 63567
		xEReplyRemotePhaseComplete = 2,
		// Token: 0x0400F850 RID: 63568
		xEReplyRemoteThreadInitialized = 1,
		// Token: 0x0400F851 RID: 63569
		xEReplyResultSetRow = 3,
		// Token: 0x0400F852 RID: 63570
		xEReplyShutdownRemote = 6,
		// Token: 0x0400F853 RID: 63571
		xEReplyUnknownType = 0
	}
}
