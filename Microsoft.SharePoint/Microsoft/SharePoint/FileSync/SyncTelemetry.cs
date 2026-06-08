using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033D9 RID: 13273
	internal static class SyncTelemetry
	{
		// Token: 0x0601F07C RID: 127100 RVA: 0x00AAF901 File Offset: 0x00AADB01
		internal static SyncApiTelemetry SyncApi()
		{
			return new SyncApiTelemetry();
		}

		// Token: 0x0601F07D RID: 127101 RVA: 0x00AAF908 File Offset: 0x00AADB08
		internal static QuotaDataPoint Quota()
		{
			return new QuotaDataPoint();
		}

		// Token: 0x0601F07E RID: 127102 RVA: 0x00AAF90F File Offset: 0x00AADB0F
		internal static NotificationDataPoint Notification()
		{
			return new NotificationDataPoint();
		}
	}
}
