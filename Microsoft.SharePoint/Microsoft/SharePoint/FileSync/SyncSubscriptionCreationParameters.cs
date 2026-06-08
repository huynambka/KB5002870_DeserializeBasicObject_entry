using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003454 RID: 13396
	internal class SyncSubscriptionCreationParameters
	{
		// Token: 0x1700A0FF RID: 41215
		// (get) Token: 0x0601F3C0 RID: 127936 RVA: 0x00ABEC9C File Offset: 0x00ABCE9C
		// (set) Token: 0x0601F3C1 RID: 127937 RVA: 0x00ABECA4 File Offset: 0x00ABCEA4
		public string ChannelUri { get; set; }

		// Token: 0x1700A100 RID: 41216
		// (get) Token: 0x0601F3C2 RID: 127938 RVA: 0x00ABECAD File Offset: 0x00ABCEAD
		// (set) Token: 0x0601F3C3 RID: 127939 RVA: 0x00ABECB5 File Offset: 0x00ABCEB5
		public SubscriptionScenarioType ScenarioType { get; set; }

		// Token: 0x1700A101 RID: 41217
		// (get) Token: 0x0601F3C4 RID: 127940 RVA: 0x00ABECBE File Offset: 0x00ABCEBE
		// (set) Token: 0x0601F3C5 RID: 127941 RVA: 0x00ABECC6 File Offset: 0x00ABCEC6
		public SubscriptionDestinationType DestinationType { get; set; }

		// Token: 0x1700A102 RID: 41218
		// (get) Token: 0x0601F3C6 RID: 127942 RVA: 0x00ABECCF File Offset: 0x00ABCECF
		// (set) Token: 0x0601F3C7 RID: 127943 RVA: 0x00ABECD7 File Offset: 0x00ABCED7
		public int ExpirySecs { get; set; }

		// Token: 0x1700A103 RID: 41219
		// (get) Token: 0x0601F3C8 RID: 127944 RVA: 0x00ABECE0 File Offset: 0x00ABCEE0
		// (set) Token: 0x0601F3C9 RID: 127945 RVA: 0x00ABECE8 File Offset: 0x00ABCEE8
		public string SubscriptionId { get; set; }

		// Token: 0x1700A104 RID: 41220
		// (get) Token: 0x0601F3CA RID: 127946 RVA: 0x00ABECF1 File Offset: 0x00ABCEF1
		// (set) Token: 0x0601F3CB RID: 127947 RVA: 0x00ABECF9 File Offset: 0x00ABCEF9
		public string WebPushAppServerPublicKey { get; set; }
	}
}
