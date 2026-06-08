using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003381 RID: 13185
	internal enum EndpointType
	{
		// Token: 0x04019674 RID: 104052
		None,
		// Token: 0x04019675 RID: 104053
		NotSupported,
		// Token: 0x04019676 RID: 104054
		SPFileSync,
		// Token: 0x04019677 RID: 104055
		Sync,
		// Token: 0x04019678 RID: 104056
		Policy,
		// Token: 0x04019679 RID: 104057
		RootFolder,
		// Token: 0x0401967A RID: 104058
		Items,
		// Token: 0x0401967B RID: 104059
		ItemResource,
		// Token: 0x0401967C RID: 104060
		Subscription,
		// Token: 0x0401967D RID: 104061
		SubscriptionId,
		// Token: 0x0401967E RID: 104062
		Stats,
		// Token: 0x0401967F RID: 104063
		Telemetry,
		// Token: 0x04019680 RID: 104064
		FileManifest,
		// Token: 0x04019681 RID: 104065
		CollabVectorClock
	}
}
