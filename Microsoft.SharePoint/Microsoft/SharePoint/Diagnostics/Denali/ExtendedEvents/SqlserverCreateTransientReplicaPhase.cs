using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200275A RID: 10074
	internal enum SqlserverCreateTransientReplicaPhase
	{
		// Token: 0x0400F7B6 RID: 63414
		RECOVERREPLICA = 2,
		// Token: 0x0400F7B7 RID: 63415
		SETUPREPLICA = 1,
		// Token: 0x0400F7B8 RID: 63416
		WAITFORPEERS = 3
	}
}
