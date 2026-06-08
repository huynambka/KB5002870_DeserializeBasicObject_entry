using System;
using System.Globalization;

namespace Microsoft.SharePoint.Webhooks
{
	// Token: 0x02002442 RID: 9282
	[Serializable]
	internal class SPWebhookNotificationEvent
	{
		// Token: 0x06016D69 RID: 93545 RVA: 0x008B82B7 File Offset: 0x008B64B7
		public SPWebhookNotificationEvent()
		{
		}

		// Token: 0x06016D6A RID: 93546 RVA: 0x008B82C0 File Offset: 0x008B64C0
		public SPWebhookNotificationEvent(SPWebhookWorkItemProperties workItemProperties, Guid webId)
		{
			this.subscriptionId = workItemProperties.SubscriptionId;
			this.clientState = workItemProperties.Context;
			this.expirationDateTime = workItemProperties.ExpirationDateTime.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture);
			this.resource = workItemProperties.Resource;
			this.tenantId = workItemProperties.TenantId;
			this.siteUrl = workItemProperties.SiteUrl;
			this.webId = webId;
		}

		// Token: 0x17006D8A RID: 28042
		// (get) Token: 0x06016D6B RID: 93547 RVA: 0x008B833C File Offset: 0x008B653C
		// (set) Token: 0x06016D6C RID: 93548 RVA: 0x008B8344 File Offset: 0x008B6544
		public Guid subscriptionId { get; private set; }

		// Token: 0x17006D8B RID: 28043
		// (get) Token: 0x06016D6D RID: 93549 RVA: 0x008B834D File Offset: 0x008B654D
		// (set) Token: 0x06016D6E RID: 93550 RVA: 0x008B8355 File Offset: 0x008B6555
		public string clientState { get; private set; }

		// Token: 0x17006D8C RID: 28044
		// (get) Token: 0x06016D6F RID: 93551 RVA: 0x008B835E File Offset: 0x008B655E
		// (set) Token: 0x06016D70 RID: 93552 RVA: 0x008B8366 File Offset: 0x008B6566
		public string expirationDateTime { get; private set; }

		// Token: 0x17006D8D RID: 28045
		// (get) Token: 0x06016D71 RID: 93553 RVA: 0x008B836F File Offset: 0x008B656F
		// (set) Token: 0x06016D72 RID: 93554 RVA: 0x008B8377 File Offset: 0x008B6577
		public string resource { get; private set; }

		// Token: 0x17006D8E RID: 28046
		// (get) Token: 0x06016D73 RID: 93555 RVA: 0x008B8380 File Offset: 0x008B6580
		// (set) Token: 0x06016D74 RID: 93556 RVA: 0x008B8388 File Offset: 0x008B6588
		public Guid tenantId { get; private set; }

		// Token: 0x17006D8F RID: 28047
		// (get) Token: 0x06016D75 RID: 93557 RVA: 0x008B8391 File Offset: 0x008B6591
		// (set) Token: 0x06016D76 RID: 93558 RVA: 0x008B8399 File Offset: 0x008B6599
		public string siteUrl { get; private set; }

		// Token: 0x17006D90 RID: 28048
		// (get) Token: 0x06016D77 RID: 93559 RVA: 0x008B83A2 File Offset: 0x008B65A2
		// (set) Token: 0x06016D78 RID: 93560 RVA: 0x008B83AA File Offset: 0x008B65AA
		public Guid webId { get; private set; }
	}
}
