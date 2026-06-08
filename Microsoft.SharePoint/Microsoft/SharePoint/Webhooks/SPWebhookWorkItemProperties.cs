using System;

namespace Microsoft.SharePoint.Webhooks
{
	// Token: 0x0200244F RID: 9295
	[Serializable]
	internal class SPWebhookWorkItemProperties
	{
		// Token: 0x17006DAE RID: 28078
		// (get) Token: 0x06016DE9 RID: 93673 RVA: 0x008BBFBD File Offset: 0x008BA1BD
		// (set) Token: 0x06016DEA RID: 93674 RVA: 0x008BBFC5 File Offset: 0x008BA1C5
		public Guid SubscriptionId { get; set; }

		// Token: 0x17006DAF RID: 28079
		// (get) Token: 0x06016DEB RID: 93675 RVA: 0x008BBFCE File Offset: 0x008BA1CE
		// (set) Token: 0x06016DEC RID: 93676 RVA: 0x008BBFD6 File Offset: 0x008BA1D6
		public string User { get; set; }

		// Token: 0x17006DB0 RID: 28080
		// (get) Token: 0x06016DED RID: 93677 RVA: 0x008BBFDF File Offset: 0x008BA1DF
		// (set) Token: 0x06016DEE RID: 93678 RVA: 0x008BBFE7 File Offset: 0x008BA1E7
		public string Resource { get; set; }

		// Token: 0x17006DB1 RID: 28081
		// (get) Token: 0x06016DEF RID: 93679 RVA: 0x008BBFF0 File Offset: 0x008BA1F0
		// (set) Token: 0x06016DF0 RID: 93680 RVA: 0x008BBFF8 File Offset: 0x008BA1F8
		public int NumberOfRetries { get; set; }

		// Token: 0x17006DB2 RID: 28082
		// (get) Token: 0x06016DF1 RID: 93681 RVA: 0x008BC001 File Offset: 0x008BA201
		// (set) Token: 0x06016DF2 RID: 93682 RVA: 0x008BC009 File Offset: 0x008BA209
		public Guid TenantId { get; set; }

		// Token: 0x17006DB3 RID: 28083
		// (get) Token: 0x06016DF3 RID: 93683 RVA: 0x008BC012 File Offset: 0x008BA212
		// (set) Token: 0x06016DF4 RID: 93684 RVA: 0x008BC01A File Offset: 0x008BA21A
		public string SiteUrl { get; set; }

		// Token: 0x17006DB4 RID: 28084
		// (get) Token: 0x06016DF5 RID: 93685 RVA: 0x008BC023 File Offset: 0x008BA223
		// (set) Token: 0x06016DF6 RID: 93686 RVA: 0x008BC02B File Offset: 0x008BA22B
		public Uri CallbackUri { get; set; }

		// Token: 0x17006DB5 RID: 28085
		// (get) Token: 0x06016DF7 RID: 93687 RVA: 0x008BC034 File Offset: 0x008BA234
		// (set) Token: 0x06016DF8 RID: 93688 RVA: 0x008BC03C File Offset: 0x008BA23C
		public string Context { get; set; }

		// Token: 0x17006DB6 RID: 28086
		// (get) Token: 0x06016DF9 RID: 93689 RVA: 0x008BC045 File Offset: 0x008BA245
		// (set) Token: 0x06016DFA RID: 93690 RVA: 0x008BC04D File Offset: 0x008BA24D
		public DateTime ExpirationDateTime { get; set; }
	}
}
