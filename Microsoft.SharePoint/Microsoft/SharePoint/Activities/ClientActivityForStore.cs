using System;
using Microsoft.SharePoint.Diagnostics;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x020001FD RID: 509
	internal sealed class ClientActivityForStore : ActivityForStore
	{
		// Token: 0x06001C2A RID: 7210 RVA: 0x001C4E16 File Offset: 0x001C3016
		internal ClientActivityForStore(Guid? deliveryId, string serializedProperties, DateTime activityTime)
		{
			base.DeliveryId = deliveryId;
			base.SerializedProperties = serializedProperties;
			this.InternalTime = activityTime;
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06001C2B RID: 7211 RVA: 0x001C4E33 File Offset: 0x001C3033
		// (set) Token: 0x06001C2C RID: 7212 RVA: 0x001C4E3B File Offset: 0x001C303B
		internal DateTime InternalTime { get; set; }

		// Token: 0x06001C2D RID: 7213 RVA: 0x001C4E44 File Offset: 0x001C3044
		internal void UpdateProperties(DateTime activityTime)
		{
			JObject jobject = JObject.Parse(base.SerializedProperties);
			if (jobject["HostTimestamp"] != null)
			{
				jobject["HostTimestamp"] = activityTime.ToString("o");
				base.SerializedProperties = jobject.ToString();
				return;
			}
			ULS.SendTraceTag(35726986U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ClientActivityForStore:UpdateProperties Missing field: {0}", new object[] { "HostTimestamp" });
		}
	}
}
