using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003382 RID: 13186
	internal enum RequestType
	{
		// Token: 0x04019683 RID: 104067
		None,
		// Token: 0x04019684 RID: 104068
		SPFileSync,
		// Token: 0x04019685 RID: 104069
		SyncScope,
		// Token: 0x04019686 RID: 104070
		Policy,
		// Token: 0x04019687 RID: 104071
		RootFolderInfo,
		// Token: 0x04019688 RID: 104072
		Items,
		// Token: 0x04019689 RID: 104073
		ItemResource,
		// Token: 0x0401968A RID: 104074
		SubscriptionPost,
		// Token: 0x0401968B RID: 104075
		SubscriptionDelete,
		// Token: 0x0401968C RID: 104076
		SubscriptionGet,
		// Token: 0x0401968D RID: 104077
		Stats,
		// Token: 0x0401968E RID: 104078
		Telemetry,
		// Token: 0x0401968F RID: 104079
		BitsUpload,
		// Token: 0x04019690 RID: 104080
		ChangeBatch,
		// Token: 0x04019691 RID: 104081
		FullSync,
		// Token: 0x04019692 RID: 104082
		IncSync,
		// Token: 0x04019693 RID: 104083
		UnknownSync,
		// Token: 0x04019694 RID: 104084
		FileManifest,
		// Token: 0x04019695 RID: 104085
		CollabVectorClock
	}
}
