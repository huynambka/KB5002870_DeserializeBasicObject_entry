using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003453 RID: 13395
	internal class SyncSubscriptionResult
	{
		// Token: 0x0601F3AF RID: 127919 RVA: 0x00ABEBC4 File Offset: 0x00ABCDC4
		public SyncSubscriptionResult(string SubscriptionId, string channelUri, string SubscriptionIdUri, SubscriptionScenarioType type, SubscriptionDestinationType DestinationType, DateTime submitted, DateTime expires, int SecondsToExpiry)
		{
			this.SubscriptionId = SubscriptionId;
			this.ChannelUri = channelUri;
			this.ScenarioType = type;
			this.DestinationType = DestinationType;
			this.Submitted = submitted;
			this.Expires = expires;
			this.SecondsToExpiry = SecondsToExpiry;
			this.SubscriptionIdUri = SubscriptionIdUri;
		}

		// Token: 0x1700A0F7 RID: 41207
		// (get) Token: 0x0601F3B0 RID: 127920 RVA: 0x00ABEC14 File Offset: 0x00ABCE14
		// (set) Token: 0x0601F3B1 RID: 127921 RVA: 0x00ABEC1C File Offset: 0x00ABCE1C
		public string SubscriptionId { get; private set; }

		// Token: 0x1700A0F8 RID: 41208
		// (get) Token: 0x0601F3B2 RID: 127922 RVA: 0x00ABEC25 File Offset: 0x00ABCE25
		// (set) Token: 0x0601F3B3 RID: 127923 RVA: 0x00ABEC2D File Offset: 0x00ABCE2D
		public string ChannelUri { get; private set; }

		// Token: 0x1700A0F9 RID: 41209
		// (get) Token: 0x0601F3B4 RID: 127924 RVA: 0x00ABEC36 File Offset: 0x00ABCE36
		// (set) Token: 0x0601F3B5 RID: 127925 RVA: 0x00ABEC3E File Offset: 0x00ABCE3E
		public string SubscriptionIdUri { get; private set; }

		// Token: 0x1700A0FA RID: 41210
		// (get) Token: 0x0601F3B6 RID: 127926 RVA: 0x00ABEC47 File Offset: 0x00ABCE47
		// (set) Token: 0x0601F3B7 RID: 127927 RVA: 0x00ABEC4F File Offset: 0x00ABCE4F
		public int SecondsToExpiry { get; private set; }

		// Token: 0x1700A0FB RID: 41211
		// (get) Token: 0x0601F3B8 RID: 127928 RVA: 0x00ABEC58 File Offset: 0x00ABCE58
		// (set) Token: 0x0601F3B9 RID: 127929 RVA: 0x00ABEC60 File Offset: 0x00ABCE60
		public SubscriptionScenarioType ScenarioType { get; private set; }

		// Token: 0x1700A0FC RID: 41212
		// (get) Token: 0x0601F3BA RID: 127930 RVA: 0x00ABEC69 File Offset: 0x00ABCE69
		// (set) Token: 0x0601F3BB RID: 127931 RVA: 0x00ABEC71 File Offset: 0x00ABCE71
		public SubscriptionDestinationType DestinationType { get; private set; }

		// Token: 0x1700A0FD RID: 41213
		// (get) Token: 0x0601F3BC RID: 127932 RVA: 0x00ABEC7A File Offset: 0x00ABCE7A
		// (set) Token: 0x0601F3BD RID: 127933 RVA: 0x00ABEC82 File Offset: 0x00ABCE82
		public DateTime Submitted { get; private set; }

		// Token: 0x1700A0FE RID: 41214
		// (get) Token: 0x0601F3BE RID: 127934 RVA: 0x00ABEC8B File Offset: 0x00ABCE8B
		// (set) Token: 0x0601F3BF RID: 127935 RVA: 0x00ABEC93 File Offset: 0x00ABCE93
		public DateTime Expires { get; private set; }
	}
}
